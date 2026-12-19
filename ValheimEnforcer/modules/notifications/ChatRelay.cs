using HarmonyLib;
using Splatform;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using ValheimEnforcer.modules.character;

namespace ValheimEnforcer.modules.notifications {

    /// <summary>
    /// Posts in-game chat to a Discord webhook of its own: what players say (RelayChatToDiscord) and what other
    /// mods pass to <see cref="API.ChatRelayApi"/> (RelayModChat).
    ///
    /// The speaker's client sends the server its own copy of each line. The server cannot read vanilla's chat
    /// messages for this: the game sends one to every other player, so the server would see a line several times
    /// over, and never from a player who is alone.
    /// </summary>
    internal static class ChatRelay {

        internal const string Off = "Off";
        internal const string Shout = "Shout";
        internal const string ShoutAndSay = "ShoutAndSay";

        private const int MaxText = 500;
        private const int MaxName = 64;
        private const int MaxChannel = 32;
        // A character takes at most three bytes.
        private const int MaxPackageBytes = MaxText * 3 + 64;

        private const int LinesPerWindow = 10;
        private const float WindowSeconds = 10f;
        private const double ShutdownSeconds = 3;

        private static readonly Dictionary<string, Queue<float>> recent = new Dictionary<string, Queue<float>>();
        private static readonly Stopwatch clock = Stopwatch.StartNew();
        private static ChatRelayQueue queue = NewQueue();
        private static string lastUrl;
        private static string lastProblem;

        [HarmonyPatch(typeof(Chat), nameof(Chat.SendText))]
        private static class Chat_SendText_Patch {
            // Another mod can stop a line here and send it again later, as Clans does for linked items. A postfix
            // runs both times.
            [HarmonyPostfix]
            private static void Postfix(Talker.Type type, string text, bool __runOriginal) {
                if (__runOriginal) { FromLocalPlayer(type, text); }
            }
        }

        private static void FromLocalPlayer(Talker.Type type, string text) {
            if (!IsRelayed(type) || string.IsNullOrWhiteSpace(text)) { return; }
            if (Player.m_localPlayer == null || ZNet.instance == null) { return; }
            // The game shouts this by itself when a player first spawns.
            if (type == Talker.Type.Shout && text == Localization.instance.Localize("$text_player_arrived")) { return; }
            // Vanilla sends nothing for an account that is not allowed to use text chat.
            if (!PlatformManager.DistributionPlatform.PrivilegeProvider.CheckPrivilege(Privilege.TextCommunication).IsGranted()) { return; }

            if (ZNet.instance.IsServer()) {
                Add(ChannelName(type), Player.m_localPlayer.GetPlayerName(), text);
                return;
            }
            ZNetPeer server = ZNet.instance.GetServerPeer();
            if (server == null) { return; }
            ZPackage package = new ZPackage();
            package.Write((int)type);
            package.Write(Clip(text, MaxText));
            ValConfig.ChatRelayRPC.SendPackage(server.m_uid, package);
        }

        private static bool IsRelayed(Talker.Type type) {
            string mode = ValConfig.RelayChatToDiscord.Value;
            return (type == Talker.Type.Shout && mode != Off) || (type == Talker.Type.Normal && mode == ShoutAndSay);
        }

        private static string ChannelName(Talker.Type type) {
            return type == Talker.Type.Shout ? "Shout" : "Say";
        }

        internal static void Initialize() {
            if (ValConfig.RelayChatToDiscord.Value != Off || ValConfig.RelayModChat.Value) { IsReady(); }
        }

        internal static IEnumerator OnServerReceive(long sender, ZPackage package) {
            if (ZNet.instance == null || !ZNet.instance.IsServer()) { yield break; }
            if (!ValConfig.WithinLimit(package, MaxPackageBytes, sender, "chat line")) { yield break; }
            if (!PeerIdentity.TryResolve(sender, out string account, out string name)) { yield break; }

            Talker.Type type;
            string text;
            try {
                type = (Talker.Type)package.ReadInt();
                text = package.ReadString();
            } catch (Exception e) {
                Logger.LogDebug($"Unreadable chat line from {sender}: {e.Message}");
                yield break;
            }
            if (IsRelayed(type) && WithinRate(account)) { Add(ChannelName(type), name, text); }
        }

        internal static bool IsModChatActive {
            get { return ValConfig.RelayModChat.Value && ZNet.instance != null && ZNet.instance.IsServer() && IsReady(); }
        }

        internal static bool AddFromMod(string channel, string name, string text) {
            return IsModChatActive && Add(channel, name, text);
        }

        private static bool Add(string channel, string name, string text) {
            if (!IsReady()) { return false; }
            string line = Format(channel, name, text);
            if (line == null) { return false; }
            queue.Add(line);
            if (ZNet.instance.GetComponent<ChatRelayBehaviour>() == null) { ZNet.instance.gameObject.AddComponent<ChatRelayBehaviour>(); }
            return true;
        }

        /// <summary>Whether there is a webhook to post to. Logs the answer whenever it changes.</summary>
        private static bool IsReady() {
            string url = ValConfig.DiscordWebhookUrlChat.Value;
            string problem = DiscordNotifier.ChatWebhookProblem();
            if (url != lastUrl || problem != lastProblem) {
                if (url != lastUrl) { queue.Reopen(); }
                lastUrl = url;
                lastProblem = problem;
                if (problem == null) {
                    Logger.LogInfo("Chat relay: posting chat to Discord.");
                } else {
                    Logger.LogWarning($"Chat relay: no chat is posted to Discord, because {problem}.");
                }
            }
            return problem == null && !queue.WebhookGone;
        }

        internal static void Shutdown() {
            queue.Flush(ShutdownSeconds);
            queue = NewQueue();
            recent.Clear();
            lastUrl = null;
            lastProblem = null;
        }

        private static ChatRelayQueue NewQueue() {
            return new ChatRelayQueue(DiscordNotifier.PostChat, () => clock.Elapsed.TotalSeconds);
        }

        private static bool WithinRate(string account) {
            float now = Time.realtimeSinceStartup;
            if (!recent.TryGetValue(account, out Queue<float> times)) { recent[account] = times = new Queue<float>(); }
            while (times.Count > 0 && now - times.Peek() > WindowSeconds) { times.Dequeue(); }
            if (times.Count >= LinesPerWindow) { return false; }
            times.Enqueue(now);
            return true;
        }

        private class ChatRelayBehaviour : MonoBehaviour {
            private void Update() { queue.Update(); }
        }

        // Whole links are matched first and kept: a backslash inside one would become part of the address.
        private static readonly Regex Markup = new Regex(@"(?<!\S)https?://[A-Za-z0-9\-._~:/?#&=%+,;$!*']+(?!\S)|[\\*_~`|>#\[<@]");
        // Between the @ and the name it stops Discord reading a mention, even under a template without
        // "allowed_mentions".
        private static readonly string BrokenAt = "@" + (char)0x200B;

        /// <summary>One line of a Discord message, with the player's text shown as typed. Null without any text.</summary>
        internal static string Format(string channel, string name, string text) {
            text = Plain(text, MaxText);
            if (text.Length == 0) { return null; }
            channel = Plain(channel, MaxChannel);
            name = Plain(name, MaxName);
            return (channel.Length > 0 ? $"[{channel}] " : "") + (name.Length > 0 ? $"**{name}**: " : "") + text;
        }

        private static string Plain(string text, int max) {
            if (text == null) { return ""; }
            // Line breaks would let a player write a line in somebody else's name.
            text = new string(text.Select(c => char.IsControl(c) || char.IsSeparator(c) ? ' ' : c).ToArray());
            return Markup.Replace(Clip(text.Trim(), max), m => m.Length > 1 ? m.Value : m.Value == "@" ? BrokenAt : "\\" + m.Value);
        }

        private static string Clip(string text, int max) {
            if (text.Length <= max) { return text; }
            return text.Substring(0, char.IsHighSurrogate(text[max - 1]) ? max - 1 : max);
        }
    }
}
