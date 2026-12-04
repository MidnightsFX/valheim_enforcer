using HarmonyLib;
using Jotunn;
using Mono.Security.Interface;
using Splatform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using ValheimEnforcer.common;
using ValheimEnforcer.modules.compat;
using static ValheimEnforcer.common.DataObjects;
using static Version;

namespace ValheimEnforcer.modules.character {
    internal static class CharacterManager {
        internal static DataObjects.Character PlayerCharacter = null;
        // Set while a saving Game.Shutdown is in progress (menu logout and quit-to-desktop both funnel through
        // it — see SaveSyncForShutdown) so the end-of-session save records the character as cleanly
        // disconnected. Every other save (delta stream, the periodic full-save pull, a full-sync response)
        // happens during an active session and must record DirtyDisconnect. See SavePlayerCharacter.
        internal static bool LogoutInProgress = false;
        // Join validation (confiscation + item restore) is a once-per-session event. Vanilla re-instantiates the
        // Player prefab on every respawn, so Game.SpawnPlayer fires again after every death and after SkipIntro -
        // none of which are joins. Reset only when the session ends (ClearPlayerCharacterOnLogout), so the player
        // has to actually log out and back in before their inventory is validated against the save again.
        internal static bool JoinValidationComplete = false;
        // Set while a deferred join validation is waiting for the server's answer, so a second Game.SpawnPlayer
        // during the wait does not start a second one. See CharacterPatches.LoadAndValidatePlayerPatch.
        internal static bool JoinValidationPending = false;

        /// <summary>What the server has told us about this character, which is not the same question as
        /// "do we have a character".</summary>
        internal enum ServerCharacterState {
            /// <summary>Nothing has arrived yet. On a remote server this is a race we have lost, not a fact.</summary>
            Unknown,
            /// <summary>The server looked and holds no save for this account and character name.</summary>
            ServerHasNone,
            /// <summary>The server sent us its stored character.</summary>
            Received,
            /// <summary>The server said it HAS a character for us and we could not read what it sent. Very
            /// different from ServerHasNone: the player is a returning one whose save we cannot see, so
            /// validating against nothing would confiscate everything they own.</summary>
            Unreadable,
        }
        internal static ServerCharacterState ServerCharacter = ServerCharacterState.Unknown;

        /// <summary>
        /// The server sent its stored character tagged CATCHUP (CatchupOverwriteOnJoin): it knows that copy is
        /// stale, so this join adopts the live player instead of reconciling to it. See CatchUpFromLivePlayer.
        /// </summary>
        internal static bool CatchUpThisSession = false;

        /// <summary>
        /// A starter loadout the server granted while there was no player to hand it to, waiting for the respawn
        /// that follows. See ApplyServerSanitizedCharacter and RebaselineFromLiveInventory.
        /// </summary>
        private static DataObjects.Loadout pendingLoadout = null;

        internal static void SetPlayerCharacter(DataObjects.Character character, bool catchUp = false) {
            if (character == null) { return; }
            Logger.LogDebug("Set character from Saved server data");
            PlayerCharacter = character;
            ServerCharacter = ServerCharacterState.Received;
            // Only the connect-time answer decides this. VENFORCE_CHAR also carries mid-session pushes (an admin
            // returning confiscated items), which are plain CHAR and must not turn a catch-up session back off.
            if (catchUp) { CatchUpThisSession = true; }
        }

        /// <summary>Back to knowing nothing. Called at both ends of a session so a previous connection's
        /// answer can never be mistaken for this one's.</summary>
        internal static void ResetServerCharacterState() {
            ServerCharacter = ServerCharacterState.Unknown;
            CatchUpThisSession = false;
            JoinValidationPending = false;
            pendingLoadout = null;
            MapExploration.CancelPending();
            MapSync.CancelPending();
            MapSync.ResetSession();
            // What the last server said it could be sent does not carry over to the next one.
            DeltaWire.ForgetServer();
            // Invalidates any JoinGate coroutine still running from the session being torn down. Coroutines
            // live on a DontDestroyOnLoad object, so nothing else stops one - and a leftover coroutine would
            // otherwise clear the NEXT session's pending flag, or run a duplicate validation against a
            // character that session had already validated.
            SessionGeneration++;
        }

        /// <summary>Bumped whenever a session begins or ends. Anything that spans frames captures it and
        /// checks it is still current before acting.</summary>
        internal static int SessionGeneration { get; private set; }

        /// <summary>
        /// Whether this join should hold off until the server's answer arrives. Only ever true on a remote
        /// server with no answer yet: a listen host answers itself, and an answer already received is final.
        /// </summary>
        internal static bool ShouldWaitForServerCharacter() {
            return !ThisMachineIsAuthority()
                && ServerCharacter == ServerCharacterState.Unknown
                && ValConfig.InitialCharacterSyncWaitSeconds != null
                && ValConfig.InitialCharacterSyncWaitSeconds.Value > 0;
        }

        /// <summary>
        /// The server sent a character it does hold and we could not parse it (a corrupt save, a truncated
        /// payload). Recorded distinctly so the join can fail OPEN. The player is not new - the server said so
        /// - and treating an unreadable answer as "no character" would strip a returning player's inventory
        /// down to starting gear over a damaged file.
        /// </summary>
        internal static void SetServerCharacterUnreadable() {
            // Only the connect-time answer can put a session into this state. VENFORCE_CHAR also carries
            // mid-session pushes (an admin returning confiscated items, a sanitized first save), and one
            // corrupt push must not tear down a session that already has a good character: Unreadable stops
            // saving for the rest of the session, so it would silently discard everything since login.
            if (ServerCharacter == ServerCharacterState.Received) {
                Logger.LogWarning("Ignoring an unreadable character push from the server; this session already has a character and keeps using it.");
                return;
            }
            Logger.LogError("The server sent a stored character that could not be read. Skipping join validation entirely this session rather than risk confiscating a returning player's inventory. The server-side save for this character likely needs an admin's attention.");
            PlayerCharacter = null;
            ServerCharacter = ServerCharacterState.Unreadable;
        }

        /// <summary>The server answered, and the answer was that it has never seen this character.</summary>
        internal static void SetServerHasNoCharacter() {
            Logger.LogInfo("Server holds no stored character for this account and character name; this is a new character here.");
            PlayerCharacter = null;
            ServerCharacter = ServerCharacterState.ServerHasNone;
            CatchUpThisSession = false;
        }

        /// <summary>
        /// True when this machine owns the character store: singleplayer, or a listen host. False when a
        /// remote dedicated server owns it, in which case the Characters/ folder on this disk is nothing but
        /// leftovers from solo play or from some other server, and must never seed anything.
        /// </summary>
        internal static bool ThisMachineIsAuthority() {
            return ZNet.instance != null && ZNet.instance.IsServer();
        }

        /// <summary>
        /// A definite answer that the character is new here: this machine owns the store, or the server explicitly
        /// said it holds no save. ResolveSessionCharacter also reads "the server has not answered yet" as new, which
        /// is the safe direction for items - they are recorded and can be handed back. The join rules that cannot be
        /// undone (MapExploration, KnownRecipes) ask this instead.
        /// </summary>
        internal static bool ConfirmedNewCharacter() {
            return ThisMachineIsAuthority() || ServerCharacter == ServerCharacterState.ServerHasNone;
        }

        /// <summary>
        /// The one answer to "what does this session start from", and the fix for the bug this whole path
        /// exists around.
        ///
        /// The local save file is only ever consulted when this machine IS the server. On a remote server it
        /// is not evidence of anything: singleplayer writes to exactly the same
        /// Characters/&lt;account&gt;/&lt;name&gt;.yaml path, so a player who cheated items into a solo world has
        /// a local file describing that inventory sitting right there. Reading it was how a first-time joiner
        /// ended up validated against their own solo save - every item matched, nothing was confiscated, and
        /// the cheated inventory was uploaded as the server's authoritative copy.
        ///
        /// So on a remote server there are exactly two possibilities: the server sent a character, or this is
        /// a new character here. Not knowing yet resolves to "new", which is the safe direction - the join
        /// path is what enforces the new-character rules, and the server's own first-save check
        /// (FirstSaveEnforcement) is keyed off the server's lookup rather than this one, so a client that
        /// guesses wrong cannot make a returning player look new to the server.
        /// </summary>
        internal static DataObjects.Character ResolveSessionCharacter(string playerID, string playerName, out bool isNewCharacter) {
            if (PlayerCharacter != null) {
                isNewCharacter = false;
                return PlayerCharacter;
            }

            if (ThisMachineIsAuthority()) {
                DataObjects.Character local = ValConfig.LoadCharacterFromSave(playerID, playerName);
                isNewCharacter = local == null;
                if (isNewCharacter) {
                    Logger.LogInfo($"No local character save for {playerName} ({playerID}); treating as a new character.");
                }
                return local;
            }

            isNewCharacter = true;
            if (ServerCharacter == ServerCharacterState.Unknown) {
                Logger.LogWarning($"The server has not told us whether it holds a character for {playerName} ({playerID}) yet. Treating them as a new character; the local save on this machine is deliberately not used, because a solo world writes to that same file.");
            }
            return null;
        }

        /// <summary>
        /// The account this character belongs to. Every save is filed under it, on this machine and on the
        /// server, so it has to be the same string on both sides and the same string on every join.
        ///
        /// The local platform account is asked first because it is the only source that is always available: it
        /// is established at game start and depends on no network state at all. The player list is a fallback,
        /// not the primary, because it is routinely still empty at exactly the moments this is called - the
        /// first join, and the Player.Load postfix, which runs inside Game.SpawnPlayer.
        ///
        /// There is deliberately no last-resort fallback. The previous one returned the ZDOID
        /// (player.m_nview.GetZDO().m_uid), which is not an account id at all: a character filed under it is
        /// filed under a key the server will never look up again, so the player reads as brand new on every
        /// single join and has their whole inventory confiscated each time. An empty return says "I do not know
        /// who this is", and callers refuse to write a save rather than write it somewhere wrong.
        /// </summary>
        internal static string GetPlayerID(Player player) {
            string selectedID = LocalPlatformUserId();
            if (!string.IsNullOrEmpty(selectedID)) {
                return NormalizeAccountId(selectedID);
            }

            if (ZNet.instance == null) {
                Logger.LogWarning("Cannot resolve the local account id: the platform reported none and ZNet is not up yet.");
                return "";
            }

            List<ZNet.PlayerInfo> zplayerInfo = ZNet.instance.GetPlayerList();
            ZDOID localCharacterID = player?.m_nview?.GetZDO()?.m_uid ?? ZDOID.None;
            if (localCharacterID != ZDOID.None) {
                foreach (ZNet.PlayerInfo playerInfo in zplayerInfo) {
                    if (playerInfo.m_characterID == localCharacterID) {
                        selectedID = playerInfo.m_userInfo.m_id.m_userID;
                        Logger.LogDebug($"Matched local player by ZDO to account {selectedID}");
                        break;
                    }
                }
            }

            if (string.IsNullOrEmpty(selectedID)) {
                string playerName = player?.GetPlayerName();
                foreach (ZNet.PlayerInfo playerInfo in zplayerInfo) {
                    if (playerInfo.m_name == playerName) {
                        selectedID = playerInfo.m_userInfo.m_id.m_userID;
                        Logger.LogDebug($"Matched player {playerName} by name to ID {selectedID}");
                        break;
                    }
                }
            }

            if (string.IsNullOrEmpty(selectedID)) {
                Logger.LogError($"Failed to resolve an account id for local player {player?.GetPlayerName()}. Character data will not be tracked this session rather than be filed under a fabricated id.");
                return "";
            }
            return NormalizeAccountId(selectedID);
        }

        // The bare platform user id for whoever is signed in on this machine. Wrapped because the platform layer
        // is not guaranteed to be initialised in every host process (a dedicated server has no local user).
        private static string LocalPlatformUserId() {
            try {
                PlatformUserID local = PlatformManager.DistributionPlatform?.LocalUser?.PlatformUserID ?? default;
                return string.IsNullOrEmpty(local.m_userID) ? null : local.m_userID;
            } catch (Exception e) {
                Logger.LogDebug($"Platform layer could not supply a local user id: {e.Message}");
                return null;
            }
        }

        // Ids reach us in more than one spelling (see PlatformIds). Strip any platform prefix, and drop the
        // ':'-suffixed form some sources produce, so one account always yields one folder name.
        private static string NormalizeAccountId(string id) {
            if (string.IsNullOrEmpty(id)) { return ""; }
            if (id.Contains(":")) {
                Logger.LogDebug("Player ID contained invalid character : removing.");
                id = id.Split(':')[0];
            }
            return PlatformIds.Normalize(id);
        }

        internal static void SavePlayerCharacter(Player __instance) {
            if (__instance == null || SceneManager.GetActiveScene().name.Equals("main") == false) { return; }
            // A save marks the character Clean only when it is produced by a clean logout; every other save
            // represents an active (potentially soon-to-be-stale) session and is recorded as DirtyDisconnect.
            DataObjects.DisconnectionState lastDisconnect = LogoutInProgress ? DisconnectionState.Clean : DisconnectionState.DirtyDisconnect;
            string playerID = "";
            string PlayerName = "";
            DataObjects.Character savableChar = null;
            if (CharacterManager.PlayerCharacter != null) {
                savableChar = CharacterManager.PlayerCharacter;
                playerID = CharacterManager.PlayerCharacter.HostID;
                PlayerName = CharacterManager.PlayerCharacter.Name;
            } else {
                playerID = CharacterManager.GetPlayerID(__instance);
                PlayerName = __instance.GetPlayerName();
            }
            if (string.IsNullOrEmpty(playerID)) {
                Logger.LogError($"Not saving character {PlayerName}: no account id could be resolved, and a save filed under a fabricated id would be lost and treated as a new character on the next join.");
                return;
            }
            Logger.LogDebug($"Saving character for player {PlayerName} with id {playerID}");

            // Same rule as the join path: on a remote server the local save file is a solo-play artefact, not
            // a baseline. Without this gate a full-sync request arriving before the join validation finished
            // would load that file and push it to the server as authoritative - the same exploit as
            // LoadAndValidatePlayer's, reached by a different route.
            if (ServerCharacter == ServerCharacterState.Unreadable) {
                Logger.LogWarning($"Not saving {PlayerName}: the server's stored character could not be read, and overwriting it with an unvalidated snapshot would destroy whatever is still recoverable from it.");
                return;
            }

            // Nothing has been validated yet this session, and on a remote server there is no trustworthy
            // baseline to fall back on. Refusing beats inventing one: the block below would otherwise build a
            // character straight from the live inventory - with none of the new-character rules applied - and
            // push it to the server as authoritative. That is reachable during the JoinGate wait, when
            // PlayerCharacter is still null, via a full-sync request or a Game.Shutdown save; a player who
            // joined and quit inside that window would leave their un-validated solo inventory as the server's
            // copy, and would read as a returning player forever after.
            if (!JoinValidationComplete && !ThisMachineIsAuthority()) {
                Logger.LogWarning($"Not saving {PlayerName}: their join has not been validated yet, so there is nothing to save that the server should trust.");
                return;
            }

            if (CharacterManager.PlayerCharacter == null) {
                savableChar = ResolveSessionCharacter(playerID, PlayerName, out _);
            }

            if (savableChar == null) {
                Logger.LogWarning($"Attempted to save character for player {PlayerName} with ID {playerID} but no existing character data was found. Creating new character data.");
                savableChar = new DataObjects.Character() {
                    Name = PlayerName,
                    HostID = playerID,
                    SkillLevels = __instance.GetSkills().GetSkillList().ToDictionary(skill => skill.m_info.m_skill, skill => skill.m_level),
                    GuardianPower = ForsakenPower.Capture(__instance),
                    Foods = FoodSync.Capture(__instance),
                    ConfiscatedItems = null,
                    LastDisconnect = lastDisconnect
                };
                savableChar.Progress = ProgressionSync.Capture(__instance, null);
                // Add all of the players current items
                foreach (ItemDrop.ItemData item in __instance.GetInventory().GetAllItems().ToList()) {
                    savableChar.AddItemToPlayerItems(item);
                }
                if (ValConfig.PreventExternalCustomDataChanges.Value) {
                    // Copy: aliasing the live dictionary makes the tracked baseline and the player the same
                    // object, so the delta tracker can never see a change (it would diff a dict against itself).
                    savableChar.PlayerCustomData = CompatCustomData.SnapshotForTracking(__instance.m_customData);
                }
                if (ValConfig.SavePlayerStatusEffectsOnLogout.Value) {
                    savableChar.ActiveCharacterEffects.Clear();
                    foreach (StatusEffect se in __instance.GetSEMan().GetStatusEffects()) {
                        Logger.LogDebug($"Saving active status effect: {se.name}");
                        if (savableChar.ActiveCharacterEffects.ContainsKey(se.name)) {
                            savableChar.ActiveCharacterEffects[se.name] = new PackedStatusEffect(se);
                        } else {
                            savableChar.ActiveCharacterEffects.Add(se.name, new PackedStatusEffect(se));
                        }
                    }
                }
            } else {
                Logger.LogDebug($"Existing character data found for player {PlayerName} with ID {playerID}. Updating character data with current player information.");
                savableChar.LastDisconnect = lastDisconnect;
                savableChar.SkillLevels = __instance.GetSkills().GetSkillList().ToDictionary(skill => skill.m_info.m_skill, skill => skill.m_level);
                savableChar.GuardianPower = ForsakenPower.Capture(__instance);
                savableChar.Foods = FoodSync.Capture(__instance);
                savableChar.Progress = ProgressionSync.Capture(__instance, savableChar.Progress);
                Logger.LogDebug($"Updated player skills for {PlayerName} with ID {playerID}.");
                if (ValConfig.PreventExternalCustomDataChanges.Value) {
                    savableChar.PlayerCustomData = CompatCustomData.SnapshotForTracking(__instance.m_customData);
                    Logger.LogDebug("Updated player custom data.");
                }
                savableChar.PlayerItems.Clear();
                // Add all of the players current items
                foreach (ItemDrop.ItemData item in __instance.GetInventory().GetAllItems().ToList()) {
                    savableChar.AddItemToPlayerItems(item);
                }
                Logger.LogDebug($"Updated player Items for {PlayerName} with ID {playerID}.");

                if (ValConfig.SavePlayerStatusEffectsOnLogout.Value) {
                    savableChar.ActiveCharacterEffects.Clear();
                    foreach (StatusEffect se in __instance.GetSEMan().GetStatusEffects()) {
                        Logger.LogDebug($"Saving active status effect: {se.name}");
                        if (savableChar.ActiveCharacterEffects.ContainsKey(se.name)) {
                            savableChar.ActiveCharacterEffects[se.name] = new PackedStatusEffect(se);
                        } else {
                            savableChar.ActiveCharacterEffects.Add(se.name, new PackedStatusEffect(se));
                        }
                    }
                    Logger.LogDebug("Updated player active status effects.");
                }
            }

            if (savableChar == null) {
                Logger.LogWarning("Savable character was null, not sending network updates.");
                return;
            }

            ValConfig.WritePlayerCharacterToSave(playerID, savableChar);

            // The map rides its own channel, so it is offered here rather than being part of the payload
            // below. A logout forces past the cadence but still not past the unchanged check, so quitting
            // twice in a row does not send the same eight-megabyte package twice.
            MapSync.SendToServer(force: LogoutInProgress);

            ZNetPeer serverPeer = ZNet.instance?.GetServerPeer();
            if (serverPeer != null) {
                if (LogoutInProgress) {
                    // End-of-session save: send synchronously and flush the socket so it lands before the
                    // vanilla Game.Shutdown tears the connection down. Jotunn's paced coroutine send would be
                    // lost in the teardown here (see FinalSaveRpc).
                    Logger.LogDebug("Sending final character data to server (synchronous, logout).");
                    FinalSaveRpc.SendFinalSaveSync(serverPeer, savableChar);
                } else {
                    Logger.LogDebug("Sending updated character data to server.");
                    ValConfig.CharacterSaveRPC.SendPackage(serverPeer.m_uid, ValConfig.SendCharacterAsZpackage(savableChar));
                }
            } else if (ZNet.instance != null && ZNet.instance.IsServer()) {
                // Singleplayer / listen host: there is no server peer because we ARE the server; the local
                // write above is the authoritative save, so there is nothing to sync and no desync risk.
                Logger.LogDebug("No server peer; local write is authoritative.");
            } else {
                Logger.LogWarning("Server Disconnected, can't sync player data. This may result in desync issues.");
            }
        }

        internal static void LoadAndValidatePlayer(Player player) {
            // A fresh spawn is an active session; clear any stale logout flag so saves record DirtyDisconnect.
            LogoutInProgress = false;
            string playerID;
            string PlayerName;
            if (PlayerCharacter != null) {
                playerID = PlayerCharacter.HostID;
                PlayerName = PlayerCharacter.Name;
            } else {
                playerID = GetPlayerID(player);
                PlayerName = player.GetPlayerName();
            }
            if (string.IsNullOrEmpty(playerID)) {
                Logger.LogError($"Not validating character {PlayerName}: no account id could be resolved. Their character will not be tracked this session rather than be filed under a fabricated id.");
                return;
            }

            // Fail open: the server has a character for this player that we could not read, so we have nothing
            // to validate against and no basis to call them new. Leave their inventory and skills alone.
            if (ServerCharacter == ServerCharacterState.Unreadable) {
                Logger.LogError($"Not validating {PlayerName}: the server's stored character could not be read. Nothing will be confiscated, restored or tracked this session.");
                JoinValidationComplete = true;
                return;
            }

            // The server has said its copy is stale, so there is nothing trustworthy to validate against: every
            // rule below would enforce what the character looked like before the server stopped tracking it.
            if (CatchUpThisSession && PlayerCharacter != null) {
                CatchUpFromLivePlayer(player);
                return;
            }

            Logger.LogInfo($"Player {PlayerName} with ID {playerID} validating character data.");
            DataObjects.Character savableChar = ResolveSessionCharacter(playerID, PlayerName, out bool isNewCharacter);

            // Enforcement is switched off, so a returning character is taken exactly as it stands. A remote server
            // has already said so with its CATCHUP answer and been handled above; this is the same call for a
            // character this machine holds itself - singleplayer, or a listen host's own - which never gets one.
            bool enforce = CharacterEnforcement.Enabled;
            if (!enforce && !isNewCharacter && savableChar != null) {
                PlayerCharacter = savableChar;
                CatchUpFromLivePlayer(player);
                return;
            }

            if (isNewCharacter) {
                savableChar = BuildNewCharacter(player, playerID, PlayerName);
                // Not part of BuildNewCharacter: the map is not in the character record, and unlike everything that
                // is, a wrong call cannot be undone - so MapExploration makes its own, stricter, decision.
                MapExploration.ResetForNewCharacter(PlayerName);
                // Same reasoning, and after BuildNewCharacter on purpose: rediscovery starts from the items it kept.
                KnownRecipes.ResetForNewCharacter(player, PlayerName);
                // And the known texts, which vanilla's reset above does not cover at all - it clears recipes,
                // materials, stations and trophies and stops there. Mods park per-player progression in that
                // dictionary (EpicMMO keeps a character's level and experience in it), so without this a
                // first-time joiner kept the one thing every other rule here had already taken away.
                //
                // Usually a no-op by the time it gets here: CompatEpicMMO does the same reset ahead of every
                // spawn postfix whenever the server's answer arrived in time, precisely so that a mod reading
                // the dictionary at spawn reads the reset state. It clears something only on the join that
                // had to wait for that answer - and a mod that read the old value is then holding it, which
                // is what the resync below is for.
                if (KnownTexts.ResetForNewCharacter(player, PlayerName)) {
                    compat.CompatEpicMMO.Resync(player, PlayerName);
                }
                // And the statistics, which are neither in the character record nor cleared by either of the
                // two above. Same "only on a definite answer" rule - zeroed counters cannot be given back.
                ProgressionSync.ResetForNewCharacter(PlayerName);
            }

            // On a *dirty* reconnect the server save can be up to one delta window stale. An admin may opt into
            // leniency on removal (ItemRemovalForDirtyReconnection) so a crash victim keeps items gained in that
            // window; the default keeps removal on, so a forced-dirty disconnect cannot bypass confiscation.
            // Handing back is skipped by default (ItemReturnForDirtyReconnection), since it risks duping items
            // consumed in that window - and putting a changed item back to its saved copy is a hand-back too.
            bool dirty = savableChar.LastDisconnect == DisconnectionState.DirtyDisconnect;
            bool skipRemovalForDirty = dirty && ValConfig.ItemRemovalForDirtyReconnection.Value;
            bool suppressReturnForDirty = dirty && !ValConfig.ItemReturnForDirtyReconnection.Value;
            if (enforce && ValConfig.RemoveNontrackedItemsFromJoiningPlayers.Value && !skipRemovalForDirty) {
                // A new character's removals were already recorded by the new-character strip, so this pass
                // must not record them a second time; for a returning character it is the only recorder.
                ReconcilePlayerToCharacter(player, savableChar, recordConfiscation: !isNewCharacter, "Join validation",
                    ItemRules(handBackAllowed: !suppressReturnForDirty, dirty));
            }
            if (enforce && ValConfig.AddMissingItemsFromPlayerServerSave.Value && !suppressReturnForDirty) {
                RestoreMissingItems(player, savableChar);
            }
            Logger.LogDebug($"Validated player items.");

            // An admin's restore lands first, before the clamp below, and lifts the record's own level with it -
            // otherwise the restored level would read as an external gain and be taken straight back. A new
            // character has no record here and so nothing pending.
            if (!isNewCharacter) {
                SkillReductions.ApplyPendingOnJoin(player, savableChar);
            }

            // The skill counterpart of the item restore above, under the same dirty-reconnect rule. A stored level
            // above the live one is progress this server holds that the character no longer has - a local save
            // deleted and recreated, a death somewhere else - and it goes back on. Never lowers anything; the clamp
            // below is the other direction.
            if (enforce && !isNewCharacter && ValConfig.RestoreSkillsFromPlayerServerSave.Value && !suppressReturnForDirty) {
                SkillReductions.RestoreOnJoin(player, savableChar);
            }

            if (enforce && ValConfig.PreventExternalSkillRaises.Value) {
                player.GetSkills().GetSkillList().ForEach(skill => {
                    if (savableChar.SkillLevels.TryGetValue(skill.m_info.m_skill, out float savedLevel)) {
                        if (SkillReductions.IsAbove(skill.m_level, savedLevel)) {
                            Logger.LogInfo($"Removing external skill gains for {skill.m_info.m_skill} from {savedLevel} to {skill.m_level} from player {savableChar.Name}");
                            // Written down here, on the side that actually lowers it. The server's own copy of this
                            // rule (ReturningCharacterRules) finds nothing left to lower on an honest client and
                            // records nothing, which keeps it to one record per reduction.
                            SkillReductions.Record(savableChar, skill.m_info.m_skill, skill.m_level, savedLevel, "Join validation: above the stored level");
                            skill.m_level = savedLevel;
                        }
                    }
                });
            }
            Logger.LogDebug($"Validated player skills.");

            // A new character's power and foods were already decided by BuildNewCharacter.
            if (!isNewCharacter) {
                ForsakenPower.RestoreOnJoin(player, savableChar);
                FoodSync.RestoreOnJoin(player, savableChar);
                // Known items, trophies, statistics and spawn point. Apply first and clamp second, and the
                // two together are the overwrite: Apply puts back everything the server holds, the clamp
                // removes anything the live profile has above it. A new character has nothing stored to
                // restore from, and BuildNewCharacter has already decided what it keeps.
                ProgressionSync.Apply(savableChar.Progress, player, PlayerName);
                ProgressionSync.ClampStats(savableChar.Progress, PlayerName);
            }

            // The map is asked for rather than restored from the record: it is far too large to ride the
            // character payload, so it travels on a channel of its own and arrives when it arrives. Asked for
            // on a new character too - the answer is then an explicit "none held", which is what tells a
            // client running a stale local map for this world to stop trusting it.
            MapSync.RequestFromServer();

            // Custom data is decided twice, and this is the second time. The first is the Player.Load postfix
            // (CharacterPatches.LoadPlayerCustomData), which runs inside Game.SpawnPlayer - before this - and so
            // has to fail closed and clear the data when it does not yet know the character. That is the right
            // call at that moment, but it would strand a returning player whose character only arrived
            // afterwards (a join deferred by JoinGate, or a server push). Reapplying here repairs that, and is
            // a harmless no-op when Player.Load already got it right.
            if (ValConfig.PreventExternalCustomDataChanges.Value && !isNewCharacter) {
                // ApplyToPlayer rather than a plain snapshot: pass-through compat keys (the ExtraSlots
                // inventory backup) keep the live player's own value - see CompatCustomData.
                player.m_customData = CompatCustomData.ApplyToPlayer(savableChar.PlayerCustomData, player.m_customData);
                Logger.LogDebug("Reapplied tracked custom data.");
            }

            ApplySavedStatusEffects(player, savableChar);

            PlayerCharacter = savableChar;
            PersistAndPushCharacter(playerID, savableChar);
            // Everything above is join-only enforcement. Later spawns in this session (deaths, SkipIntro) take
            // RebaselineFromLiveInventory instead - see CharacterPatches.LoadAndValidatePlayerPatch.
            JoinValidationComplete = true;
        }

        /// <summary>
        /// The server held our first save to the new-character rules and sent back what it kept. Adopt it and
        /// bring the live player into line.
        ///
        /// This is the other half of server-side enforcement. Sanitizing the stored save alone would leave the
        /// player still carrying everything, and their next delta would simply put it all back.
        ///
        /// Nothing is recorded as confiscated here: the server already recorded every removal, and recording
        /// again would file a second entry with a second id for each item, so an admin returning one would hand
        /// back two.
        ///
        /// <paramref name="grantedLoadout"/> is the starter loadout the server wrote into the record, which this
        /// hands to the player. It has to be done here: removing what the record lacks never adds what it has,
        /// and the re-baseline below then rebuilt the record from an inventory that had never held the kit - so
        /// the kit the server granted was gone from its copy with the client's next save.
        /// </summary>
        internal static void ApplyServerSanitizedCharacter(DataObjects.Character sanitized, DataObjects.Loadout grantedLoadout = null) {
            if (sanitized == null) { return; }
            // With enforcement off the server's rules took nothing away, and a starter loadout is the only thing it
            // can have sent back - so that is all that is done with it. Bringing the live player into line with the
            // record anyway would only take back whatever the player picked up while the save was in flight.
            bool enforce = CharacterEnforcement.Enabled;
            if (enforce) {
                Logger.LogWarning($"The server applied its new-character rules to {sanitized.Name}: items and skills not in its record are being removed.");
            } else {
                Logger.LogInfo($"The server answered {sanitized.Name}'s first save with enforcement off; only a starter loadout, if any, is handed over.");
            }

            PlayerCharacter = sanitized;
            ServerCharacter = ServerCharacterState.Received;

            Player player = Player.m_localPlayer;
            if (player == null) {
                if (JoinValidationComplete) {
                    // Between the player being destroyed and respawned - a skipped intro, most likely, which
                    // lands right on top of a first save. The respawn's re-baseline would otherwise adopt an
                    // inventory that never held the kit.
                    if (grantedLoadout != null) {
                        pendingLoadout = grantedLoadout;
                        Logger.LogDebug("No local player right now; the starter loadout will be handed over when they respawn.");
                    }
                    return;
                }
                // Arrived before the player spawned; the join validation will run against this record.
                Logger.LogDebug("No local player yet; the sanitized character will be applied by join validation.");
                return;
            }

            if (sanitized.SkillLevels == null) { sanitized.SkillLevels = new Dictionary<Skills.SkillType, float>(); }
            if (sanitized.PlayerItems == null) { sanitized.PlayerItems = new List<PackedItem>(); }

            if (enforce) {
                ReconcilePlayerToCharacter(player, sanitized, recordConfiscation: false, "Server first-save enforcement",
                    ItemRules(handBackAllowed: true, dirty: false));

                foreach (Skills.Skill skill in player.GetSkills().GetSkillList()) {
                    if (!sanitized.SkillLevels.TryGetValue(skill.m_info.m_skill, out float savedLevel)) { continue; }
                    if (skill.m_level <= savedLevel) { continue; }
                    Logger.LogInfo($"Server first-save enforcement: lowering {skill.m_info.m_skill} from {skill.m_level} to {savedLevel}.");
                    skill.m_level = savedLevel;
                    skill.m_accumulator = 0;
                }

                ForsakenPower.ApplyRecord(player, sanitized, "Server first-save enforcement");
                FoodSync.ApplyRecord(player, sanitized, "Server first-save enforcement");
                ProgressionSync.Apply(sanitized.Progress, player, sanitized.Name);

                if (ValConfig.PreventExternalCustomDataChanges.Value) {
                    player.m_customData = CompatCustomData.ApplyToPlayer(sanitized.PlayerCustomData, player.m_customData);
                }
            }

            // After the removals and the skill clamp, so the kit is never measured against them, and before the
            // re-baseline, so it is in what gets pushed back.
            if (grantedLoadout != null) {
                StarterLoadouts.ApplyToPlayer(player, grantedLoadout, sanitized.Name);
            }

            // Re-baseline from what the player actually holds now, and drop the dirty flag the removals just
            // raised. Without this the client would stream Removed deltas for items the server has already
            // dropped from its copy; each would fail to match, the server would read that as drift, and it
            // would answer with a full-sync request. Self-healing but noisy, and nothing is lost by clearing:
            // BuildCharacterItemDeltas diffs the whole list against the baseline on the next real change.
            sanitized.PlayerItems.Clear();
            foreach (ItemDrop.ItemData item in player.GetInventory().GetAllItems().ToList()) {
                sanitized.AddItemToPlayerItems(item);
            }
            CharacterDeltaTracker.ClearDirty();

            // Push the result back so the server's copy carries the fields a delta never describes (durability,
            // grid position, equipped state). This cannot loop: the sanitized save now exists, so the store's
            // first-save check reports Found and does not fire again.
            PersistAndPushCharacter(sanitized.HostID, sanitized);
        }

        /// <summary>
        /// Builds the character for somebody this store has never seen, and applies the new-character rules to
        /// both the record and the live player.
        ///
        /// Everything they are carrying and everything they know was granted somewhere this server did not
        /// see, so the record is built from the live player and then sanitised - rather than the live player
        /// being sanitised and the record built from the result - so that the exact same
        /// <see cref="NewCharacterRules"/> code decides what survives here as decides it server-side.
        /// </summary>
        private static DataObjects.Character BuildNewCharacter(Player player, string playerID, string playerName) {
            Logger.LogInfo($"Building a new character record for {playerName} ({playerID}).");

            // Items are packed WITH their custom data, which is cleared further down once the rules have run.
            // Clearing first meant every confiscation below was recorded with an empty custom-data map, so an
            // admin returning an enchanted item handed back a bare one.
            DataObjects.Character character = new DataObjects.Character() {
                Name = playerName,
                HostID = playerID,
                SkillLevels = player.GetSkills().GetSkillList().ToDictionary(skill => skill.m_info.m_skill, skill => skill.m_level),
                GuardianPower = ForsakenPower.Capture(player),
                Foods = FoodSync.Capture(player),
            };
            foreach (ItemDrop.ItemData item in player.GetInventory().GetAllItems().ToList()) {
                character.AddItemToPlayerItems(item);
            }
            if (ValConfig.PreventExternalCustomDataChanges.Value) {
                character.PlayerCustomData = CompatCustomData.SnapshotForTracking(player.m_customData);
            }
            // Captured before the rules run, for the same reason everything else here is: the record is built
            // from the live player and then sanitised, so the same NewCharacterRules code decides what a new
            // character keeps on both sides.
            character.Progress = ProgressionSync.Capture(player, null);

            NewCharacterRules.Policy policy = NewCharacterRules.Current();
            NewCharacterRules.Result result = NewCharacterRules.Apply(character, policy, record: true);
            // Now that the confiscations are recorded as the items actually were, clear item custom data from
            // what the character keeps - on both sides. Packing copies it (PackedItem.CopyCustomData), so
            // clearing only the live items left the record claiming custom data they no longer had, and the
            // very first delta comparison saw every item as changed. Before the loadout reaches the player, as
            // it always was; the loadout's own record entries carry no custom data. Not with enforcement off,
            // when an item arriving enchanted is kept enchanted like everything else it arrived with.
            if (CharacterEnforcement.Enabled && ValConfig.ValidateItemCustomData.Value) {
                foreach (ItemDrop.ItemData item in player.GetInventory().GetAllItems()) {
                    item.m_customData?.Clear();
                }
                if (character.PlayerItems != null) {
                    foreach (PackedItem kept in character.PlayerItems) {
                        kept?.m_customdata?.Clear();
                    }
                }
            }
            if (result.Changed) {
                Logger.LogInfo($"New character rules applied to {playerName}: {result.Describe()}");
            }

            // Zeroing SkillLevels only rewrites the record. The live Skills object has to be told separately,
            // and it cannot be left to the PreventExternalSkillRaises clamp below: that is a different setting,
            // and with it off the delta tracker would upload the live (still raised) skills within one window
            // and the zeros would be gone.
            if (policy.ZeroSkills) {
                ZeroLiveSkills(player, character);
            }
            // Same reasoning: Apply only rewrote the record, and only when tracking put a power in it at all.
            if (policy.ClearGuardianPower) {
                ForsakenPower.StripLive(player, character.Name);
            }
            if (policy.ClearFoods) {
                FoodSync.StripLive(player, character.Name);
            }

            // The live inventory still holds everything; ReconcilePlayerToCharacter strips it down to what the
            // record kept. recordConfiscation is false because Apply above already recorded every removal -
            // recording again would file two entries, with two ids, for one item.
            ReconcilePlayerToCharacter(player, character, recordConfiscation: false, "New character",
                ItemRules(handBackAllowed: true, dirty: false));

            // The record now holds the loadout; put the same thing in the hands of the player standing here.
            // Last, the same order Apply uses on the record: grant after strip. Ahead of ZeroLiveSkills it had
            // every skill the kit raised dropped straight back to zero, leaving the record and the player
            // disagreeing until the next save took the zeros. Only ever set on this machine's own character -
            // a client of a remote server is handed the kit by the server (StarterLoadouts.Current).
            if (policy.Loadout != null) {
                StarterLoadouts.ApplyToPlayer(player, policy.Loadout, playerName);
            }
            return character;
        }

        // Drop every live skill to the (already zeroed) tracked level.
        private static void ZeroLiveSkills(Player player, DataObjects.Character character) {
            foreach (Skills.Skill skill in player.GetSkills().GetSkillList()) {
                if (skill.m_level <= 0) { continue; }
                Logger.LogInfo($"New character: resetting {skill.m_info.m_skill} from {skill.m_level} to 0 for {character.Name}");
                skill.m_level = 0;
                skill.m_accumulator = 0;
            }
        }

        /// <summary>
        /// Brings a live player's items into line with a character record: items the record holds a changed copy
        /// of are put back to it in place (when the rules allow a repair), and items it does not account for are
        /// removed.
        ///
        /// Deliberately NOT run on a respawn, where a death mod may legitimately have handed items back that
        /// the record cannot know about yet.
        ///
        /// <paramref name="recordConfiscation"/> is false when the removals have already been recorded by
        /// whoever produced the record - the new-character strip, or the server's first-save enforcement.
        /// </summary>
        internal static void ReconcilePlayerToCharacter(Player player, DataObjects.Character character, bool recordConfiscation, string reasonPrefix, JoinItemMatcher.Rules rules) {
            if (player == null || character == null) { return; }
            // The one place an item leaves a live player's inventory, so the master switch is checked here as well
            // as by each caller. Without it a new character's record, which keeps every item it arrived with,
            // would still lose the ones it cannot describe to ConfiscateUnidentifiableItems.
            if (!CharacterEnforcement.Enabled) { return; }

            foreach (KeyValuePair<ItemDrop.ItemData, JoinItemMatcher.Outcome> eval in ValidateItems(player.GetInventory().GetAllItems(), character, rules)) {
                switch (eval.Value.Verdict) {
                    case JoinItemMatcher.Verdict.Repair:
                        RepairInPlace(player, eval.Key, eval.Value, character.Name);
                        break;
                    case JoinItemMatcher.Verdict.Confiscate:
                        ConfiscateItem(player, eval.Key, eval.Value.Reason, character, recordConfiscation, reasonPrefix);
                        break;
                }
            }
        }

        // Write the character to the local save and, when connected to a dedicated server, push it as a full save.
        // The full push matters: BuildCharacterItemDeltas only describes the transition from the client's own
        // baseline, so a delta stream can never reconcile a server copy that has drifted away from it. The full
        // push is also the only thing that carries the fields PackedItem equality deliberately ignores -
        // durability, grid position and equipped state.
        internal static void PersistAndPushCharacter(string playerID, DataObjects.Character character) {
            if (character == null) { return; }
            ValConfig.WritePlayerCharacterToSave(playerID, character);

            ZNetPeer serverPeer = ZNet.instance?.GetServerPeer();
            if (serverPeer != null) {
                ValConfig.CharacterSaveRPC.SendPackage(serverPeer.m_uid, ValConfig.SendCharacterAsZpackage(character));
            }
        }

        // Every spawn after the session's first one is a respawn, not a join. Vanilla and any death mod have
        // already decided what the player keeps, so the live inventory is the truth - adopt it wholesale. No
        // confiscation (it would delete items a death mod legitimately returned) and no restore (the difference
        // is sitting in the tombstone, or was deliberately destroyed).
        internal static void RebaselineFromLiveInventory(Player player) {
            if (player == null) { return; }
            // A fresh spawn is an active session; clear any stale logout flag so saves record DirtyDisconnect.
            LogoutInProgress = false;

            DataObjects.Character savableChar = PlayerCharacter;
            if (savableChar == null) {
                // No tracked character (state was reset mid-session). The join pipeline bootstraps from the live
                // inventory, which is the same truth we would establish here.
                Logger.LogWarning("Respawn with no tracked character, falling back to full join validation.");
                LoadAndValidatePlayer(player);
                return;
            }

            Logger.LogInfo($"Player {savableChar.Name} respawned, re-baselining tracked state from their live inventory.");
            // Handed over before the capture below, so the kit is in the baseline this respawn pushes.
            if (pendingLoadout != null) {
                DataObjects.Loadout loadout = pendingLoadout;
                pendingLoadout = null;
                StarterLoadouts.ApplyToPlayer(player, loadout, savableChar.Name);
            }
            // Mid-session save, so it records the session as still active and potentially soon-to-be-stale.
            savableChar.LastDisconnect = DisconnectionState.DirtyDisconnect;
            savableChar.PlayerItems.Clear();
            foreach (ItemDrop.ItemData item in player.GetInventory().GetAllItems().ToList()) {
                savableChar.AddItemToPlayerItems(item);
            }
            // Vanilla has already applied the death skill penalty and removed every status effect by this point.
            savableChar.SkillLevels = player.GetSkills().GetSkillList().ToDictionary(skill => skill.m_info.m_skill, skill => skill.m_level);
            savableChar.GuardianPower = ForsakenPower.Capture(player);
            savableChar.Foods = FoodSync.Capture(player);
            savableChar.ActiveCharacterEffects.Clear();
            if (ValConfig.PreventExternalCustomDataChanges.Value) {
                savableChar.PlayerCustomData = CompatCustomData.SnapshotForTracking(player.m_customData);
            }

            PlayerCharacter = savableChar;
            PersistAndPushCharacter(savableChar.HostID, savableChar);
        }

        // Adopt the custom data the respawn's own profile save has just flushed (see CaptureRespawnSave). The next
        // Player.Load installs the tracked copy over whatever vanilla loaded, so this is what makes the two agree.
        // Nothing is pushed from here: the spawn that follows re-baselines and sends a full save with this copy in it.
        internal static void CaptureCustomDataAtRespawnSave(Player player) {
            if (player == null || PlayerCharacter == null) { return; }
            Dictionary<string, string> previous = PlayerCharacter.PlayerCustomData ?? new Dictionary<string, string>();
            Dictionary<string, string> current = CompatCustomData.SnapshotForTracking(player.m_customData);
            PlayerCharacter.PlayerCustomData = current;

            int changed = current.Count(kvp => !previous.TryGetValue(kvp.Key, out string value) || value != kvp.Value)
                + previous.Keys.Count(key => !current.ContainsKey(key));
            if (changed > 0) {
                Logger.LogDebug($"Respawn save: picked up {changed} custom data change(s) for {PlayerCharacter.Name} made since the last sync.");
            }
        }

        /// <summary>
        /// Join under CatchupOverwriteOnJoin: the server holds a save for this character but has been told it is
        /// stale - the server ran without this mod for a while and the character kept playing. Validating
        /// against it would confiscate, lower and roll back everything done in that time, so the live player is
        /// adopted as the record instead and pushed up to replace the server's copy.
        ///
        /// The record the server sent is kept for what the live player cannot supply: its identity, the
        /// progression sections not being tracked (Capture merges into it), and any pending admin skill restore,
        /// which only ever raises and still lands. The stored map is never asked for; this client's own is sent
        /// up instead.
        ///
        /// Also the whole join while EnableCharacterEnforcement is off, when there is nothing to validate against
        /// for the opposite reason: the record is current, but nothing is to be enforced with it.
        /// </summary>
        internal static void CatchUpFromLivePlayer(Player player) {
            DataObjects.Character savableChar = PlayerCharacter;
            if (player == null || savableChar == null) { return; }
            LogoutInProgress = false;

            if (CharacterEnforcement.Enabled) {
                Logger.LogInfo($"The server is catching up {savableChar.Name}: adopting this character exactly as it is here instead of validating it against the server's stale copy.");
            } else {
                Logger.LogInfo($"Character enforcement is off: adopting {savableChar.Name} exactly as it is here, without validating it.");
            }
            SkillReductions.ApplyPendingOnJoin(player, savableChar);

            // Mid-session save, so it records the session as still active and potentially soon-to-be-stale.
            savableChar.LastDisconnect = DisconnectionState.DirtyDisconnect;
            savableChar.PlayerItems = new List<PackedItem>();
            foreach (ItemDrop.ItemData item in player.GetInventory().GetAllItems().ToList()) {
                savableChar.AddItemToPlayerItems(item);
            }
            savableChar.SkillLevels = player.GetSkills().GetSkillList().ToDictionary(skill => skill.m_info.m_skill, skill => skill.m_level);
            savableChar.GuardianPower = ForsakenPower.Capture(player);
            savableChar.Foods = FoodSync.Capture(player);
            savableChar.Progress = ProgressionSync.Capture(player, savableChar.Progress);
            if (ValConfig.PreventExternalCustomDataChanges.Value) {
                savableChar.PlayerCustomData = CompatCustomData.SnapshotForTracking(player.m_customData);
            }
            // Under CatchupOverwriteOnJoin these were saved at a logout from before the gap, and putting them back
            // would be as stale as everything else. With enforcement merely switched off the record has been kept
            // current all along, so they are put back as on any join. Read as stale whenever it is not certain -
            // including a config sync that has not landed yet, when both settings still read their defaults.
            bool storedIsCurrent = !CharacterEnforcement.Enabled
                                   && (ValConfig.CatchupOverwriteOnJoin == null || !ValConfig.CatchupOverwriteOnJoin.Value);
            if (storedIsCurrent) {
                ApplySavedStatusEffects(player, savableChar);
            }
            savableChar.ActiveCharacterEffects = new Dictionary<string, PackedStatusEffect>();

            PlayerCharacter = savableChar;
            // Before the push and the map upload, both of which refuse to send for a join not yet validated.
            JoinValidationComplete = true;
            PersistAndPushCharacter(savableChar.HostID, savableChar);
            // A no-op until the minimap has loaded, in which case the next save sends it. Either way the
            // server's stale map is replaced rather than adopted.
            MapSync.SendToServer(force: true);
        }

        // The status effects a character logged out with go back on (SavePlayerStatusEffectsOnLogout), and the
        // record forgets them: from here on they are live effects, and the next logout saves them afresh.
        private static void ApplySavedStatusEffects(Player player, DataObjects.Character savableChar) {
            if (!ValConfig.SavePlayerStatusEffectsOnLogout.Value) { return; }
            if (player == null || savableChar?.ActiveCharacterEffects == null || savableChar.ActiveCharacterEffects.Count == 0) { return; }
            SEMan pseman = player.GetSEMan();
            foreach (KeyValuePair<string, PackedStatusEffect> kvp in savableChar.ActiveCharacterEffects) {
                Logger.LogDebug($"Applying status effect: {kvp.Key}");
                StatusEffect se = kvp.Value.ToStatusEffect();
                if (se == null) { continue; }
                pseman.AddStatusEffect(se);
            }
            savableChar.ActiveCharacterEffects.Clear();
            Logger.LogDebug("Validated saved status effects.");
        }

        // Drop the tracked item list the moment the player dies. This is deliberately a clear rather than a
        // snapshot: snapshotting would race other mods' Player.OnDeath patches and bake in whatever they happened
        // to have done by that instant. Clearing is order independent - it destroys the pre-death list, which is
        // the thing that was being duplicated back into the inventory on respawn, and leaves re-population to
        // CharacterDeltaTracker, which observes the inventory instead of guessing when a death mod is finished.
        // Pushing immediately means an alt-F4 during the 10s respawn wait cannot leave the pre-death list
        // authoritative and dupe the grave on rejoin.
        internal static void ClearTrackedItemsForDeath(Player player) {
            if (player == null || PlayerCharacter == null) { return; }
            Logger.LogInfo($"Player {PlayerCharacter.Name} died, clearing tracked items pending re-enumeration.");
            // Mid-session save. Recording it dirty also means that if the player crashes out before looting their
            // grave, the next join skips the item restore by default rather than restoring against this save.
            PlayerCharacter.LastDisconnect = DisconnectionState.DirtyDisconnect;
            PlayerCharacter.PlayerItems.Clear();
            PlayerCharacter.ActiveCharacterEffects.Clear();
            PlayerCharacter.SkillLevels = player.GetSkills().GetSkillList().ToDictionary(skill => skill.m_info.m_skill, skill => skill.m_level);
            PlayerCharacter.GuardianPower = ForsakenPower.Capture(player);
            // Vanilla has already emptied the stomach by this point (Player.OnDeath clears m_foods).
            PlayerCharacter.Foods = FoodSync.Capture(player);
            PersistAndPushCharacter(PlayerCharacter.HostID, PlayerCharacter);
        }

        /// <summary>
        /// The item rules as configured. <paramref name="handBackAllowed"/> is false on a join that may not hand
        /// anything back: a repair puts back the saved copy of an item as surely as a restore does. On a dirty
        /// reconnect durability is not checked, because a workbench repair only reaches the server with a full save.
        /// </summary>
        internal static JoinItemMatcher.Rules ItemRules(bool handBackAllowed, bool dirty) {
            return new JoinItemMatcher.Rules {
                ValidateCustomData = ValConfig.ValidateItemCustomData.Value,
                ValidateDurability = ValConfig.ValidateItemDurability.Value && !dirty,
                DurabilityVariance = ValConfig.ItemValidationDurabilityAllowedVariance.Value,
                RepairAvailable = handBackAllowed && ValConfig.RepairChangedItemsInPlace.Value,
            };
        }

        /// <summary>Pairs every live item with the saved list and says what happens to it. Live items are packed
        /// with their durability clamped, as the saved ones were, so an item whose real maximum a mod raises
        /// compares against its saved copy on the same scale.</summary>
        internal static List<KeyValuePair<ItemDrop.ItemData, JoinItemMatcher.Outcome>> ValidateItems(List<ItemDrop.ItemData> playerItems, DataObjects.Character savedChar, JoinItemMatcher.Rules rules) {
            List<KeyValuePair<ItemDrop.ItemData, JoinItemMatcher.Outcome>> results = new List<KeyValuePair<ItemDrop.ItemData, JoinItemMatcher.Outcome>>();
            List<ItemDrop.ItemData> trackable = new List<ItemDrop.ItemData>();
            List<PackedItem> packed = new List<PackedItem>();
            foreach (ItemDrop.ItemData item in playerItems) {
                PackedItem live = PackedItem.From(item);
                if (live == null) {
                    // No ItemDrop prefab, so no identity to compare: it was never written into the save
                    // (AddItemToPlayerItems skips it) and can never match anything here. Reading m_dropPrefab.name
                    // on one used to throw and take the whole pass down on modded servers.
                    bool confiscate = ValConfig.ConfiscateUnidentifiableItems.Value;
                    Logger.LogWarning($"{PackedItem.Describe(item)} in {savedChar.Name}'s inventory has no ItemDrop prefab, so it cannot be validated. {(confiscate ? "Confiscating it (ConfiscateUnidentifiableItems is on)." : "Leaving it in place.")}");
                    results.Add(new KeyValuePair<ItemDrop.ItemData, JoinItemMatcher.Outcome>(item, new JoinItemMatcher.Outcome {
                        Verdict = confiscate ? JoinItemMatcher.Verdict.Confiscate : JoinItemMatcher.Verdict.Keep,
                        Reason = "it has no ItemDrop prefab and cannot be validated",
                    }));
                    continue;
                }
                trackable.Add(item);
                packed.Add(live);
            }

            Logger.LogInfo($"Player Items: {playerItems.Count} | SavedCharacter Items: {savedChar.PlayerItems?.Count ?? 0}");
            JoinItemMatcher.Result match = JoinItemMatcher.Match(packed, savedChar.PlayerItems, rules);
            for (int i = 0; i < trackable.Count; i++) {
                results.Add(new KeyValuePair<ItemDrop.ItemData, JoinItemMatcher.Outcome>(trackable[i], match.Outcomes[i]));
            }
            return results;
        }

        /// <summary>
        /// Hands back every saved item the player does not have, into the cell it was saved in when that is free.
        /// One for one, and a live item that matches nothing better still accounts for a saved entry with its
        /// prefab and stack, so a player whose changed copy was kept (removal off, or the dirty-reconnect leniency)
        /// is not handed its twin as well. An item with no room goes on the confiscation list instead of the
        /// ground, where anyone could take it, so an admin can return it once there is room.
        /// </summary>
        internal static void RestoreMissingItems(Player player, DataObjects.Character savableChar) {
            if (player == null || savableChar?.PlayerItems == null || savableChar.PlayerItems.Count == 0) { return; }
            List<PackedItem> live = new List<PackedItem>();
            foreach (ItemDrop.ItemData item in player.GetInventory().GetAllItems()) {
                PackedItem packed = PackedItem.From(item);
                if (packed != null) { live.Add(packed); }
            }
            JoinItemMatcher.Result pairing = JoinItemMatcher.Match(live, savableChar.PlayerItems, new JoinItemMatcher.Rules {
                ForRestore = true,
                ValidateCustomData = ValConfig.ValidateItemCustomData.Value,
            });

            List<PackedItem> noRoom = new List<PackedItem>();
            using (CompatAdventureBackpacks.BypassMoveProtection()) {
                foreach (PackedItem missing in pairing.UnpairedSaved) {
                    Logger.LogInfo($"Adding missing item to {savableChar.Name}'s inventory: {missing.prefabName} x{missing.m_stack}");
                    if (missing.TryAddToInventory(player, PackedItem.NoRoom.Keep) == PackedItem.AddResult.NoRoom) {
                        noRoom.Add(missing);
                    }
                }
            }

            foreach (PackedItem item in noRoom) {
                int index = savableChar.PlayerItems.FindIndex(saved => ReferenceEquals(saved, item));
                if (index >= 0) { savableChar.PlayerItems.RemoveAt(index); }
                savableChar.AddConfiscatedItem(item, "Join restore: no room in the inventory to hand this back");
                Logger.LogWarning($"No room in {savableChar.Name}'s inventory for {item.prefabName} x{item.m_stack}; it is kept on their confiscation list to be returned later.");
            }
        }

        /// <summary>
        /// Puts a changed item back to its saved values where it is. A copy takes its place in the inventory list,
        /// so the item never goes through RemoveItem or AddItem: no mod can refuse it, tip a bag's contents onto
        /// the ground or move it to another cell. A new instance is also what makes Adventure Backpacks read the
        /// reverted contents, since it reads a bag once per item instance.
        /// </summary>
        private static void RepairInPlace(Player player, ItemDrop.ItemData live, JoinItemMatcher.Outcome outcome, string characterName) {
            Inventory inv = player.GetInventory();
            ItemDrop.ItemData repaired = live.Clone();
            if (outcome.RevertCustomData) {
                Dictionary<string, string> restored = PackedItem.CopyCustomData(outcome.Saved.m_customdata) ?? new Dictionary<string, string>();
                // Ignored keys are slot bookkeeping and per-use state the live copy holds current.
                foreach (string key in restored.Keys.Where(CompatCustomData.IsIgnoredItemKey).ToList()) {
                    restored.Remove(key);
                }
                foreach (KeyValuePair<string, string> kvp in live.m_customData) {
                    if (CompatCustomData.IsIgnoredItemKey(kvp.Key)) { restored[kvp.Key] = kvp.Value; }
                }
                repaired.m_customData = restored;
            }
            if (outcome.RevertDurability) {
                repaired.m_durability = outcome.Saved.m_durability;
            }
            repaired.m_equipped = false;

            bool wasEquipped = live.m_equipped;
            if (wasEquipped) { player.UnequipItem(live, false); }
            int index = inv.m_inventory.IndexOf(live);
            if (index < 0) {
                Logger.LogWarning($"{PackedItem.Describe(live)} left {characterName}'s inventory while it was being put back to the saved copy; nothing was changed.");
                return;
            }
            inv.m_inventory[index] = repaired;
            inv.Changed();
            if (wasEquipped && !player.EquipItem(repaired, false)) {
                Logger.LogWarning($"{PackedItem.Describe(repaired)} was put back to the saved copy but could not be equipped again.");
            }
            Logger.LogInfo($"Put {PackedItem.Describe(live)} x{live.m_stack} back to the saved copy for {characterName}: {outcome.Reason}.");
        }

        private static void ConfiscateItem(Player player, ItemDrop.ItemData item, string reason, DataObjects.Character character, bool recordConfiscation, string reasonPrefix) {
            Inventory inv = player.GetInventory();
            Logger.LogInfo($"Removing item {PackedItem.Describe(item)} x{item.m_stack} from {character.Name}: {reason}");
            // Packed before it leaves, in case leaving changes it.
            PackedItem record = PackedItem.From(item, clampDurability: false);
            bool wasEquipped = item.m_equipped;
            using (CompatAdventureBackpacks.BypassMoveProtection()) {
                player.UnequipItem(item);
                inv.RemoveItem(item);
            }
            // A mod can refuse the removal. Recording it anyway would let an admin return hand back a second copy.
            if (inv.ContainsItem(item)) {
                Logger.LogWarning($"{PackedItem.Describe(item)} could not be taken from {character.Name}: another mod refused to let it leave the inventory. It is left in place and not recorded as confiscated.");
                if (wasEquipped) { player.EquipItem(item, false); }
                return;
            }
            if (!recordConfiscation) { return; }
            if (record == null) {
                Logger.LogWarning($"Cannot record a confiscation of {PackedItem.Describe(item)} for {character.Name}: it has no ItemDrop prefab, so it could never be returned.");
                return;
            }
            character.AddConfiscatedItem(record, $"{reasonPrefix}: {reason}");
        }
    }
}
