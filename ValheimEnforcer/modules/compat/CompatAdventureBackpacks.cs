using BepInEx;
using BepInEx.Bootstrap;
using HarmonyLib;
using System;
using System.Reflection;

namespace ValheimEnforcer.modules.compat {
    /// <summary>
    /// Adventure Backpacks guards a bag that holds something: its Inventory.RemoveItem prefix tips the contents
    /// onto the ground (its "yard sale"), or refuses the removal when it cannot. Join validation moves bags
    /// itself - confiscating one, handing one back - and a bag has to travel whole, or its contents end up on the
    /// ground and in the confiscation record at once. AB's own public bypass, the one its armor and item stand
    /// patches use, turns those guards (and its store-to-backpack redirect) off for as long as it is held.
    /// </summary>
    internal static class CompatAdventureBackpacks {
        private const string PluginGUID = "vapok.mods.adventurebackpacks";

        private static bool resolved;
        private static MethodInfo push;
        private static MethodInfo pop;

        private static void Resolve() {
            if (resolved) { return; }
            resolved = true;
            if (!Chainloader.PluginInfos.TryGetValue(PluginGUID, out PluginInfo info) || info?.Instance == null) { return; }
            try {
                Type plugin = info.Instance.GetType().Assembly.GetType("AdventureBackpacks.AdventureBackpacks");
                push = AccessTools.Method(plugin, "PushBypassMoveProtection");
                pop = AccessTools.Method(plugin, "PopBypassMoveProtection");
            } catch (Exception e) {
                Logger.LogWarning($"Adventure Backpacks could not be inspected: {e.Message}");
            }
            if (push == null || pop == null) {
                push = null;
                pop = null;
                Logger.LogWarning("Adventure Backpacks is installed but has no move-protection bypass, so a bag confiscated or handed back at join may drop its contents on the ground.");
            }
        }

        /// <summary>Holds AB's bypass until disposed. A no-op scope when AB is not installed.</summary>
        internal static IDisposable BypassMoveProtection() {
            Resolve();
            if (push == null) { return NoScope.Instance; }
            push.Invoke(null, null);
            return new Scope();
        }

        private sealed class Scope : IDisposable {
            private bool disposed;

            public void Dispose() {
                if (disposed) { return; }
                disposed = true;
                pop.Invoke(null, null);
            }
        }

        private sealed class NoScope : IDisposable {
            internal static readonly NoScope Instance = new NoScope();

            public void Dispose() { }
        }
    }
}
