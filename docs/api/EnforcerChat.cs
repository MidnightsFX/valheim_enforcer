using System;

// Valheim Enforcer chat relay wrapper (API 1), copied from valheim_enforcer/docs/api/EnforcerChat.cs.

namespace ValheimEnforcerAPI
{
    /// <summary>
    /// Posts your mod's chat to the Discord channel a server admin set up in Valheim Enforcer 0.41.0 or later.
    /// Copy this file into your project and declare a soft dependency, so Enforcer loads first:
    /// <c>[BepInDependency("MidnightsFX.ValheimEnforcer", BepInDependency.DependencyFlags.SoftDependency)]</c>
    ///
    /// Call it on the server (or the player hosting the world), from the main thread. Without Enforcer, or with
    /// the relay turned off, everything answers false.
    /// </summary>
    internal static class EnforcerChat
    {
        private static readonly Func<bool> isActive;
        private static readonly Func<string, string, string, bool> send;

        static EnforcerChat()
        {
            Type api = Type.GetType("ValheimEnforcer.API.ChatRelayApi, ValheimEnforcer");
            if (api == null) { return; }
            isActive = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), api, "get_IsActive", false, false);
            send = (Func<string, string, string, bool>)Delegate.CreateDelegate(typeof(Func<string, string, string, bool>), api, "Send", false, false);
        }

        /// <summary>True while lines are being posted. Ask first if a line takes work to build.</summary>
        public static bool IsActive => isActive != null && isActive();

        /// <summary>
        /// Posts one line, shown as "[channel] playerName: text". Only send what the whole server may read, and
        /// leave out rich text tags. An empty channel or name is left out of the line.
        /// </summary>
        public static bool Send(string channel, string playerName, string text) => send != null && send(channel, playerName, text);
    }
}
