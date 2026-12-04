using System;
using System.Collections.Generic;
using System.Linq;

namespace ValheimEnforcer.modules.compat {
    /// <summary>
    /// A comma-separated list of key prefixes from a config value, matched ordinally. Refreshed on the main
    /// thread and read from the CharacterStore worker: the array is replaced whole rather than mutated, so a
    /// reader that took it a moment ago keeps a consistent snapshot.
    /// </summary>
    internal sealed class PrefixList {
        private volatile string[] prefixes;

        // The raw string the current array came from, so a config reload that changes nothing does not
        // allocate. Main thread only.
        private string parsedFrom;

        internal PrefixList(string initial) {
            parsedFrom = initial ?? "";
            prefixes = Parse(parsedFrom);
        }

        internal bool IsEmpty => prefixes.Length == 0;

        /// <summary>Main thread only.</summary>
        internal void Refresh(string raw) {
            raw = raw ?? "";
            if (raw == parsedFrom) { return; }
            prefixes = Parse(raw);
            parsedFrom = raw;
        }

        internal static string[] Parse(string raw) {
            if (string.IsNullOrEmpty(raw)) { return new string[0]; }
            return raw.Split(',').Select(entry => entry.Trim()).Where(entry => entry.Length > 0).ToArray();
        }

        internal bool Matches(string key) {
            if (string.IsNullOrEmpty(key)) { return false; }
            string[] current = prefixes;
            for (int i = 0; i < current.Length; i++) {
                if (key.StartsWith(current[i], StringComparison.Ordinal)) { return true; }
            }
            return false;
        }

        /// <summary>Removes every matching key, in place. Null-safe.</summary>
        internal void StripMatching(IDictionary<string, string> dict) {
            if (dict == null || dict.Count == 0 || IsEmpty) { return; }
            List<string> doomed = null;
            foreach (string key in dict.Keys) {
                if (!Matches(key)) { continue; }
                if (doomed == null) { doomed = new List<string>(); }
                doomed.Add(key);
            }
            if (doomed == null) { return; }
            foreach (string key in doomed) {
                dict.Remove(key);
            }
        }
    }
}
