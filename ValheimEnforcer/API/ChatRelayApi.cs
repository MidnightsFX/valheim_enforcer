using ValheimEnforcer.modules.notifications;

namespace ValheimEnforcer.API {

    /// <summary>
    /// Posts another mod's chat to the server's Discord chat channel, beside the game's own chat. Off unless the
    /// admin turns on RelayModChat and sets WebhookUrlChat.
    ///
    /// docs/api/EnforcerChat.cs in this mod's repository calls this without needing a reference to Enforcer.
    ///
    /// Server only (or the player hosting the world), and main thread only.
    /// </summary>
    public static class ChatRelayApi {

        /// <summary>
        /// Raised only when a member of this API changes or goes away, not when one is added. A property rather
        /// than a const, so a mod reads the value of the Enforcer it runs with, not the one it was built against.
        /// </summary>
        public static int Version { get { return 1; } }

        /// <summary>True while lines passed to <see cref="Send"/> are posted. Always false on a client.</summary>
        public static bool IsActive { get { return ChatRelay.IsModChatActive; } }

        /// <summary>
        /// Posts one line, shown in Discord as "[channel] playerName: text". Only send what the whole server may
        /// read. Everything is shown as plain text: Discord formatting is escaped, nobody is pinged, and a long
        /// text is cut.
        /// </summary>
        /// <param name="channel">The chat channel, or empty for none.</param>
        /// <param name="playerName">Who said it, or empty for an announcement.</param>
        /// <param name="text">What was said, without rich text tags.</param>
        /// <returns>False when the line will not be posted.</returns>
        public static bool Send(string channel, string playerName, string text) {
            return ChatRelay.AddFromMod(channel, playerName, text);
        }
    }
}
