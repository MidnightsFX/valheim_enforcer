using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ValheimEnforcer.modules.compat;
using static ValheimEnforcer.common.DataObjects;

namespace ValheimEnforcer.modules.character {
    /// <summary>
    /// Pairs a joining player's items with the server's saved list one for one, and decides for each live item
    /// whether it is kept, put back to its saved values in place (repaired), or confiscated. Works on PackedItems
    /// only, so it runs without a game.
    ///
    /// One for one is the point: when every live item could validate against the same saved entry, two copies
    /// of an item made offline both passed against the one the server knew about.
    /// </summary>
    internal static class JoinItemMatcher {
        internal enum Verdict { Keep, Repair, Confiscate }

        internal sealed class Rules {
            internal bool ValidateCustomData = true;
            // Off on a dirty reconnect: a workbench repair raises durability without changing the inventory, so
            // it only reaches the server with a full save, and after a crash the server may not have it.
            internal bool ValidateDurability = true;
            internal float DurabilityVariance = 10f;
            // RepairChangedItemsInPlace, and handing items back allowed this join. Off, an item is kept under the
            // rule earlier versions used (prefab, stack, quality and the custom-data keys both copies have) and
            // anything else is confiscated, so turning repair off is never harsher than before.
            internal bool RepairAvailable = true;
            // The join restore's pairing, which only asks which saved entries have no live item: nothing is
            // confiscated, durability does not count, and a live item that matches nothing better still accounts
            // for a saved entry with its prefab and stack, so a changed copy is never handed back a twin.
            internal bool ForRestore;
        }

        internal sealed class Outcome {
            internal PackedItem Live;
            internal Verdict Verdict;
            internal PackedItem Saved;
            internal bool RevertCustomData;
            internal bool RevertDurability;
            // Confiscate: what failed. Repair: what is put back.
            internal string Reason;
        }

        internal sealed class Result {
            // In the order of the live list.
            internal readonly List<Outcome> Outcomes = new List<Outcome>();
            internal readonly List<PackedItem> UnpairedSaved = new List<PackedItem>();
        }

        internal static Result Match(IList<PackedItem> live, IList<PackedItem> saved, Rules rules) {
            Result result = new Result();
            List<PackedItem> savedItems = (saved ?? new List<PackedItem>()).Where(s => s != null).ToList();
            List<PackedItem> pool = new List<PackedItem>(savedItems);
            foreach (PackedItem item in live) {
                result.Outcomes.Add(new Outcome { Live = item });
            }

            bool strict = rules.RepairAvailable || rules.ForRestore;
            // Only where a repair can put it back: earlier versions never enforced durability, so turning repair
            // off must not start confiscating gear for it.
            bool checkDurability = rules.ValidateDurability && rules.RepairAvailable && !rules.ForRestore;

            // Best fit for durability: the lowest saved value the live item does not exceed, so a worn sword does
            // not take the entry its fresher twin needs.
            Pair(result.Outcomes, pool, (l, s) => Keeps(l, s, rules, strict, checkDurability), Verdict.Keep,
                 checkDurability ? (Func<PackedItem, float>)(s => -s.m_durability) : null);

            if (strict) {
                // Most saved durability first: reverting to it costs the player the least.
                Pair(result.Outcomes, pool, SameIdentity, Verdict.Repair, s => s.m_durability);
            }

            if (rules.ForRestore) {
                Pair(result.Outcomes, pool, (l, s) => l.prefabName == s.prefabName && l.m_stack == s.m_stack, Verdict.Keep, null);
            }

            foreach (Outcome outcome in result.Outcomes) {
                if (outcome.Saved == null) {
                    if (rules.ForRestore) {
                        outcome.Verdict = Verdict.Keep;
                    } else {
                        outcome.Verdict = Verdict.Confiscate;
                        outcome.Reason = ConfiscationReason(outcome.Live, savedItems, pool, rules, strict, checkDurability);
                    }
                    continue;
                }
                if (outcome.Verdict != Verdict.Repair || rules.ForRestore) { continue; }
                outcome.RevertCustomData = rules.ValidateCustomData && !PackedItem.CustomDataEquals(outcome.Live.m_customdata, outcome.Saved.m_customdata);
                outcome.RevertDurability = checkDurability && DurabilityOver(outcome.Live, outcome.Saved, rules);
                if (!outcome.RevertCustomData && !outcome.RevertDurability) {
                    outcome.Verdict = Verdict.Keep;
                    continue;
                }
                outcome.Reason = RepairReason(outcome);
            }

            result.UnpairedSaved.AddRange(pool);
            return result;
        }

        // Same cell first, so an item that never moved pairs with its own entry; then the rest, most durable live
        // item first, each taking the candidate that scores highest.
        private static void Pair(List<Outcome> outcomes, List<PackedItem> pool, Func<PackedItem, PackedItem, bool> fits, Verdict verdict, Func<PackedItem, float> score) {
            foreach (Outcome outcome in outcomes) {
                if (outcome.Saved != null) { continue; }
                int index = pool.FindIndex(s => SameCell(outcome.Live, s) && fits(outcome.Live, s));
                if (index < 0) { continue; }
                Take(outcome, pool, index, verdict);
            }

            foreach (Outcome outcome in outcomes.Where(o => o.Saved == null).OrderByDescending(o => o.Live.m_durability).ToList()) {
                int best = -1;
                for (int i = 0; i < pool.Count; i++) {
                    if (!fits(outcome.Live, pool[i])) { continue; }
                    if (best < 0) { best = i; if (score == null) { break; } continue; }
                    if (score(pool[i]) > score(pool[best])) { best = i; }
                }
                if (best >= 0) { Take(outcome, pool, best, verdict); }
            }
        }

        private static void Take(Outcome outcome, List<PackedItem> pool, int index, Verdict verdict) {
            outcome.Saved = pool[index];
            outcome.Verdict = verdict;
            pool.RemoveAt(index);
        }

        private static bool Keeps(PackedItem live, PackedItem saved, Rules rules, bool strict, bool checkDurability) {
            if (strict) {
                if (!SameIdentity(live, saved)) { return false; }
                if ((rules.ValidateCustomData || rules.ForRestore) && !PackedItem.CustomDataEquals(live.m_customdata, saved.m_customdata)) { return false; }
            } else {
                if (live.prefabName != saved.prefabName || live.m_stack != saved.m_stack
                    || PackedItem.NormalizedQuality(live.m_quality) != PackedItem.NormalizedQuality(saved.m_quality)) { return false; }
                if (rules.ValidateCustomData && CustomDataDifference(live, saved, strict: false) != null) { return false; }
            }
            return !(checkDurability && DurabilityOver(live, saved, rules));
        }

        // Everything that makes an item that item; custom data and durability are what a repair may put back.
        internal static bool SameIdentity(PackedItem a, PackedItem b) {
            return a.prefabName == b.prefabName
                && a.m_stack == b.m_stack
                && PackedItem.NormalizedQuality(a.m_quality) == PackedItem.NormalizedQuality(b.m_quality)
                && a.m_variant == b.m_variant
                && a.m_worldlevel == b.m_worldlevel
                && a.m_crafterID == b.m_crafterID
                && PackedItem.NormalizedCrafterName(a.m_crafterName) == PackedItem.NormalizedCrafterName(b.m_crafterName);
        }

        // Only upward: wear is normal, and only a repair the server never saw, or an edit, raises durability.
        private static bool DurabilityOver(PackedItem live, PackedItem saved, Rules rules) {
            return live.m_durability > saved.m_durability + rules.DurabilityVariance;
        }

        private static bool SameCell(PackedItem a, PackedItem b) {
            return a.m_gridpos.x == b.m_gridpos.x && a.m_gridpos.y == b.m_gridpos.y;
        }

        private static string ConfiscationReason(PackedItem live, List<PackedItem> saved, List<PackedItem> pool, Rules rules, bool strict, bool checkDurability) {
            List<PackedItem> samePrefab = saved.Where(s => s.prefabName == live.prefabName).ToList();
            if (samePrefab.Count == 0) { return "no saved item with this prefab"; }
            List<PackedItem> sameStack = samePrefab.Where(s => s.m_stack == live.m_stack).ToList();
            if (sameStack.Count == 0) { return $"no saved item with this prefab and a stack of {live.m_stack}"; }
            List<PackedItem> open = sameStack.Where(s => pool.Any(p => ReferenceEquals(p, s))).ToList();
            if (open.Count == 0) { return "every saved item with this prefab and stack is already matched to another item"; }
            PackedItem closest = open.FirstOrDefault(s => SameCell(live, s)) ?? open[0];

            int quality = PackedItem.NormalizedQuality(live.m_quality);
            int savedQuality = PackedItem.NormalizedQuality(closest.m_quality);
            if (quality != savedQuality) { return $"quality {quality}, saved {savedQuality}"; }
            if (strict && live.m_variant != closest.m_variant) { return $"variant {live.m_variant}, saved {closest.m_variant}"; }
            if (strict && live.m_worldlevel != closest.m_worldlevel) { return $"world level {live.m_worldlevel}, saved {closest.m_worldlevel}"; }
            if (strict && (live.m_crafterID != closest.m_crafterID
                || PackedItem.NormalizedCrafterName(live.m_crafterName) != PackedItem.NormalizedCrafterName(closest.m_crafterName))) {
                return $"crafter '{Clip(live.m_crafterName)}', saved '{Clip(closest.m_crafterName)}'";
            }
            if (rules.ValidateCustomData) {
                string difference = CustomDataDifference(live, closest, strict);
                if (difference != null) { return difference; }
            }
            if (checkDurability && DurabilityOver(live, closest, rules)) {
                return $"durability {Number(live.m_durability)}, saved {Number(closest.m_durability)}";
            }
            return "does not match the saved item";
        }

        // Strict compares every key; otherwise only keys both copies have, the rule earlier versions used.
        private static string CustomDataDifference(PackedItem live, PackedItem saved, bool strict) {
            Dictionary<string, string> a = live.m_customdata;
            Dictionary<string, string> b = saved.m_customdata;
            if (a != null) {
                foreach (KeyValuePair<string, string> kvp in a) {
                    if (CompatCustomData.IsIgnoredItemKey(kvp.Key)) { continue; }
                    if (b != null && b.TryGetValue(kvp.Key, out string savedValue)) {
                        if (savedValue != kvp.Value) {
                            return $"custom data key '{kvp.Key}' differs (saved '{Clip(savedValue)}', live '{Clip(kvp.Value)}')";
                        }
                    } else if (strict) {
                        return $"custom data key '{kvp.Key}' is not in the save";
                    }
                }
            }
            if (strict && b != null) {
                foreach (KeyValuePair<string, string> kvp in b) {
                    if (CompatCustomData.IsIgnoredItemKey(kvp.Key)) { continue; }
                    if (a == null || !a.ContainsKey(kvp.Key)) {
                        return $"custom data key '{kvp.Key}' is missing (saved '{Clip(kvp.Value)}')";
                    }
                }
            }
            return null;
        }

        private static string RepairReason(Outcome outcome) {
            List<string> parts = new List<string>();
            if (outcome.RevertCustomData) {
                Dictionary<string, string> a = outcome.Live.m_customdata ?? new Dictionary<string, string>();
                Dictionary<string, string> b = outcome.Saved.m_customdata ?? new Dictionary<string, string>();
                List<string> keys = a.Keys.Union(b.Keys)
                    .Where(k => !CompatCustomData.IsIgnoredItemKey(k))
                    .Where(k => !a.TryGetValue(k, out string x) || !b.TryGetValue(k, out string y) || x != y)
                    .ToList();
                string shown = string.Join(", ", keys.Take(5).Select(k => $"'{k}'").ToArray());
                if (keys.Count > 5) { shown += $" and {keys.Count - 5} more"; }
                parts.Add($"custom data {shown}");
            }
            if (outcome.RevertDurability) {
                parts.Add($"durability {Number(outcome.Live.m_durability)} to {Number(outcome.Saved.m_durability)}");
            }
            return string.Join("; ", parts.ToArray());
        }

        private static string Clip(string value) {
            if (value == null) { return ""; }
            return value.Length <= 40 ? value : value.Substring(0, 37) + "...";
        }

        private static string Number(float value) {
            return value.ToString("0.#", CultureInfo.InvariantCulture);
        }
    }
}
