using BepInEx;
using BepInEx.Configuration;
using Jotunn.Entities;
using Jotunn.Managers;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Principal;
using ValheimEnforcer.common;
using ValheimEnforcer.modules;
using ValheimEnforcer.modules.character;
using ValheimEnforcer.modules.cheatmonitor;
using ValheimEnforcer.modules.notifications;
using ValheimEnforcer.modules.worldintegrity;
using static ValheimEnforcer.common.DataObjects;

namespace ValheimEnforcer {
    internal class ValConfig {
        public static ConfigFile cfg;
        public static ConfigEntry<bool> EnableDebugMode;
        public static ConfigEntry<bool> EnableTerminalColors;
        public static ConfigEntry<bool> AllowPublicDiagnosticCommands;
        public static ConfigEntry<bool> UpdateLoadedModsOnStartup;
        public static ConfigEntry<bool> AutoAddModsToRequired;
        public static ConfigEntry<bool> RemoveUnloadedModsFromRequired;
        public static ConfigEntry<bool> AutoAddClientOnlyModsToOptional;
        public static ConfigEntry<bool> ModValidationExemptAdmins;
        public static ConfigEntry<string> HashEnforcement;
        public static ConfigEntry<bool> RecordHashesForLoadedMods;
        public static ConfigEntry<bool> ValidatePatchers;
        public static ConfigEntry<bool> AutoAddPatchersToAllowed;
        public static ConfigEntry<string> AttestationPolicy;
        public static ConfigEntry<bool> ResolveThunderstoreHashes;
        public static ConfigEntry<bool> OfferModDownloads;
        public static ConfigEntry<bool> AutoFillThunderstorePackages;
        // Read through modules.mods.PackageSites, never directly.
        public static ConfigEntry<bool> UseHexium;
        public static ConfigEntry<string> StrataHosts;
        public static ConfigEntry<int> HashComputeTimeoutSeconds;
        public static ConfigEntry<int> ThunderstoreMaxArchiveMB;
        // Master switch over every Player Sync rule below that takes something from a character or puts
        // something back. Read through modules.character.CharacterEnforcement, never directly.
        public static ConfigEntry<bool> EnableCharacterEnforcement;
        public static ConfigEntry<bool> RemoveNontrackedItemsFromJoiningPlayers;
        public static ConfigEntry<bool> AddMissingItemsFromPlayerServerSave;
        public static ConfigEntry<bool> RestoreSkillsFromPlayerServerSave;
        public static ConfigEntry<bool> PreventExternalSkillRaises;
        public static ConfigEntry<bool> NewCharactersRemoveExtraItems;
        public static ConfigEntry<bool> NewCharacterSetSkillsToZero;
        public static ConfigEntry<bool> newCharacterClearCustomData;
        public static ConfigEntry<bool> PassthroughCompatModCustomData;
        public static ConfigEntry<string> PlayerCustomDataPassthroughPrefixes;
        public static ConfigEntry<string> ItemCustomDataIgnoredPrefixes;
        public static ConfigEntry<bool> RepairChangedItemsInPlace;
        // Comma-separated rather than List<string>: BepInEx's config system only supports primitives,
        // string and enums, so binding a List<string> throws at startup.
        public static ConfigEntry<string> NewCharacterStartingItems;
        public static ConfigEntry<bool> ConfiscateUnidentifiableItems;
        public static ConfigEntry<int> InitialCharacterSyncWaitSeconds;
        public static ConfigEntry<bool> PreventExternalCustomDataChanges;
        public static ConfigEntry<bool> ValidateItemCustomData;
        public static ConfigEntry<bool> ValidateItemDurability;
        public static ConfigEntry<float> ItemValidationDurabilityAllowedVariance;
        public static ConfigEntry<bool> SavePlayerStatusEffectsOnLogout;
        public static ConfigEntry<bool> ItemRemovalForDirtyReconnection;
        public static ConfigEntry<bool> ItemReturnForDirtyReconnection;
        public static ConfigEntry<bool> ServerSideJoinEnforcement;
        public static ConfigEntry<bool> CatchupOverwriteOnJoin;
        public static ConfigEntry<bool> PreventExternalForsakenPowerChanges;
        public static ConfigEntry<bool> NewCharacterClearForsakenPower;
        public static ConfigEntry<bool> NewCharacterResetMapExploration;
        public static ConfigEntry<bool> PreventExternalFoodChanges;
        public static ConfigEntry<bool> NewCharacterClearKnownRecipes;
        public static ConfigEntry<bool> NewCharacterClearKnownTexts;
        public static ConfigEntry<string> KnownTextPassthroughPrefixes;
        public static ConfigEntry<bool> EpicMMOKnownTextCompat;
        public static ConfigEntry<bool> RecordSkillReductions;

        // Progression sync: the half of a character's progress that lives in the player profile rather than in
        // the character record. Every one of these is off by default - see the master switch's description.
        public static ConfigEntry<bool> EnableProgressionSync;
        public static ConfigEntry<bool> SyncMapExploration;
        public static ConfigEntry<bool> SyncKnownItems;
        public static ConfigEntry<bool> SyncTrophies;
        public static ConfigEntry<bool> SyncPlayerStats;
        public static ConfigEntry<bool> SyncSpawnPoint;
        public static ConfigEntry<int> MapSyncIntervalMinutes;
        public static ConfigEntry<bool> NewCharacterClearPlayerStats;
        public static ConfigEntry<bool> EnableStarterLoadouts;
        public static ConfigEntry<string> DefaultStarterLoadout;

        // Rolling save archives. Off by default, and expensive when on - see the master switch's description.
        public static ConfigEntry<bool> EnableSaveArchives;
        public static ConfigEntry<int> SaveArchiveIntervalMinutes;
        public static ConfigEntry<int> SaveArchiveKeepCount;
        public static ConfigEntry<int> SaveArchiveMaxTotalMB;
        public static ConfigEntry<bool> SaveArchiveIncludeCharacters;
        public static ConfigEntry<bool> SaveArchiveIncludeConfig;
        public static ConfigEntry<string> SaveArchiveCompression;
        public static ConfigEntry<string> SaveArchivePath;

        // Emergency crash recovery. Off by default; see the master switch's description for what it cannot do.
        public static ConfigEntry<bool> EnableCrashRecovery;
        public static ConfigEntry<bool> CrashRecoveryAutoRestore;
        public static ConfigEntry<int> CrashRecoveryWindowMinutes;
        public static ConfigEntry<int> CrashRecoveryPushIntervalMinutes;
        public static ConfigEntry<int> CrashRecoveryKeepBlobs;

        public static ConfigEntry<bool> EnforceCharacterLimit;
        public static ConfigEntry<int> MaxCharactersPerAccount;
        // Comma-separated rather than List<string>: BepInEx's config system only supports primitives,
        // string and enums, so binding a List<string> throws at startup.
        public static ConfigEntry<string> CharacterLimitExemptAccounts;
        public static ConfigEntry<bool> CharacterLimitExemptAdmins;

        public static ConfigEntry<bool> ImportServerCharacters;
        public static ConfigEntry<string> ServerCharactersImportPath;

        public static ConfigEntry<bool> InternalStorageMode;
        public static ConfigEntry<int> ConfigPollIntervalSeconds;
        public static ConfigEntry<int> DeltaSynchronizationFrequencyInSeconds;
        public static ConfigEntry<int> FullSyncPullIntervalMinutes;
        public static ConfigEntry<int> MaxDeltaUpdateKB;
        public static ConfigEntry<int> FullSyncMaxConcurrentPlayers;
        public static ConfigEntry<bool> EnforceRoutedRpcSender;
        public static ConfigEntry<int> StallWarningThresholdMs;
        public static ConfigEntry<int> CharacterCacheIdleMinutes;
        public static ConfigEntry<int> MemoryReportIntervalMinutes;
        public static ConfigEntry<int> CharacterWriteIntervalSeconds;
        public static ConfigEntry<bool> FullSyncSpreadAcrossInterval;
        public static ConfigEntry<bool> FastCharacterWriter;
        public static ConfigEntry<bool> BackgroundCharacterWrites;
        public static ConfigEntry<bool> BinaryDeltaUpdates;
        public static ConfigEntry<bool> CaptureCustomDataOnRespawn;

        public static ConfigEntry<bool> EnableCheatDetection;
        public static ConfigEntry<bool> DetectCheatEngine;
        public static ConfigEntry<bool> DetectValheimTooler;
        public static ConfigEntry<bool> DetectInjectedCheatAssemblies;
        public static ConfigEntry<bool> DetectProxyLoaders;
        public static ConfigEntry<bool> DetectCheatTools;
        public static ConfigEntry<bool> DetectGenericTrainers;
        public static ConfigEntry<bool> ScanLoadedModules;
        public static ConfigEntry<bool> ScanWindowTitles;
        public static ConfigEntry<bool> ScanElevatedProcesses;
        // Comma-separated rather than List<string>: BepInEx's config system only supports primitives,
        // string and enums, so binding a List<string> throws at startup.
        public static ConfigEntry<string> AdditionalCheatProcesses;
        public static ConfigEntry<string> IgnoredCheatProcesses;
        public static ConfigEntry<string> AllowedProxyLoaderHashes;
        //public static ConfigEntry<bool> DetectSpeedhack;
        public static ConfigEntry<string> CheatDetectionAction;
        public static ConfigEntry<int> CheatScanIntervalSeconds;
        // Server-only (never synced): a ban list handed to every client would be handed to cheat authors too.
        public static ConfigEntry<string> BannedProxyLoaderHashes;
        public static ConfigEntry<string> BannedAssemblyNamespaces;
        public static ConfigEntry<string> BannedAssemblyMvids;
        public static ConfigEntry<bool> VerifyDoorstopTarget;
        public static ConfigEntry<bool> DetectUnlistedGameFolderDlls;
        public static ConfigEntry<bool> ReportUnaccountedCode;
        public static ConfigEntry<bool> DetectAntiCheatTampering;
        public static ConfigEntry<bool> DetectCheatToolArtifacts;
        public static ConfigEntry<bool> CheatScanHeartbeat;
        public static ConfigEntry<int> CheatHeartbeatIntervalMinutes;
        public static ConfigEntry<int> CheatHeartbeatTimeoutSeconds;
        public static ConfigEntry<int> CheatHeartbeatMissesAllowed;

        public static ConfigEntry<bool> EnableStructureValidation;
        public static ConfigEntry<bool> DetectNonBuildableStructures;
        public static ConfigEntry<bool> BlockSpawnObjectRPC;
        public static ConfigEntry<bool> DetectExcessiveStructureHealth;
        public static ConfigEntry<float> StructureHealthAllowedMultiplier;
        public static ConfigEntry<string> StructureValidationAction;
        public static ConfigEntry<bool> RemoveDetectedStructures;
        public static ConfigEntry<bool> StructureValidationExemptAdmins;
        // Comma-separated rather than List<string>: BepInEx's config system only supports primitives,
        // string and enums, so binding a List<string> throws at startup.
        public static ConfigEntry<string> IgnoredStructurePrefabs;
        public static ConfigEntry<bool> DetectItemOrigins;
        public static ConfigEntry<bool> DetectUncraftedEquipment;
        public static ConfigEntry<bool> DetectUnknownCrafterIds;
        public static ConfigEntry<bool> ItemOriginExemptAdmins;
        public static ConfigEntry<string> IgnoredItemOriginPrefabs;
        public static ConfigEntry<bool> DetectInventoryGrid;
        public static ConfigEntry<bool> InventoryGridExemptAdmins;
        public static ConfigEntry<int> MaxInventoryWidth;
        public static ConfigEntry<int> MaxInventoryHeight;

        public static ConfigEntry<bool> EnableRpcGuards;
        public static ConfigEntry<bool> GuardChatSenderName;
        public static ConfigEntry<bool> GuardPlayerTeleportRpc;
        public static ConfigEntry<bool> GuardZdoDestruction;
        public static ConfigEntry<int> MaxZdoDestroysPerPacket;
        public static ConfigEntry<float> ZdoDestroyProximityMetres;
        public static ConfigEntry<bool> GuardDamageRpc;
        public static ConfigEntry<float> MaxAllowedHitDamage;
        public static ConfigEntry<bool> GuardPvpDamage;
        public static ConfigEntry<bool> GuardGlobalKeys;
        public static ConfigEntry<bool> BlockClientGlobalKeyRemoval;
        // Comma-separated rather than List<string>: BepInEx's config system only supports primitives,
        // string and enums, so binding a List<string> throws at startup.
        public static ConfigEntry<string> AllowedClientGlobalKeys;
        public static ConfigEntry<bool> RpcGuardExemptAdmins;
        public static ConfigEntry<string> RpcGuardAction;
        public static ConfigEntry<bool> ReportClientContradictions;
        public static ConfigEntry<int> ContradictionThreshold;
        public static ConfigEntry<string> ContradictionAction;

        // On by default, unlike most new behaviour: it only withholds information, and no client needs the seed name.
        public static ConfigEntry<bool> HideWorldSeed;
        // Also on by default: the camera it switches off is a photo mode, and nothing in play depends on it.
        public static ConfigEntry<bool> BlockFreeFly;

        // Audit. Records what players do so a report can be investigated afterwards; never enforces anything.
        public static ConfigEntry<bool> EnableAuditLog;
        public static ConfigEntry<int> AuditRetentionDays;
        public static ConfigEntry<int> AuditFlushIntervalSeconds;
        public static ConfigEntry<int> AuditDamageWindowSeconds;
        public static ConfigEntry<float> AuditHighDamageThreshold;
        public static ConfigEntry<float> AuditHighDamagePerWindow;
        public static ConfigEntry<int> AuditContainerTrackingLimit;
        public static ConfigEntry<int> AuditMaxDownloadDays;
        public static ConfigEntry<bool> AuditExemptAdmins;

        public static ConfigEntry<string> DiscordWebhookUrl;
        public static ConfigEntry<string> DiscordWebhookUrlPlayerActivity;
        public static ConfigEntry<string> DiscordWebhookUrlServerStatus;
        public static ConfigEntry<string> DiscordWebhookUrlModeration;
        public static ConfigEntry<string> DiscordWebhookUrlModMismatch;
        public static ConfigEntry<string> DiscordWebhookUrlChat;
        public static ConfigEntry<string> DiscordServerLabel;
        public static ConfigEntry<string> DiscordProxyUrl;
        public static ConfigEntry<bool> DiscordNotifyServerStartup;
        public static ConfigEntry<bool> DiscordNotifyServerShutdown;
        public static ConfigEntry<bool> DiscordNotifyWorldSaved;
        public static ConfigEntry<bool> DiscordNotifyPlayerJoined;
        public static ConfigEntry<bool> DiscordNotifyPlayerLeft;
        public static ConfigEntry<bool> DiscordNotifyWrongMods;
        public static ConfigEntry<bool> DiscordNotifyCheaterBanned;
        public static ConfigEntry<bool> DiscordNotifyCharacterRejected;
        public static ConfigEntry<bool> DiscordNotifyStructureFlagged;
        public static ConfigEntry<bool> DiscordNotifyClientContradiction;
        public static ConfigEntry<bool> DiscordNotifyItemOrigin;
        public static ConfigEntry<bool> DiscordNotifyCheatSuspected;
        public static ConfigEntry<string> RelayChatToDiscord;
        public static ConfigEntry<bool> RelayModChat;

        internal const string ModsFileName = "Mods.yaml";
        internal const string ServerActiveModsFileName = "ServerActiveMods.yaml";
        internal const string ValheimEnforcer = "ValheimEnforcer";
        internal const string CharacterFolder = "Characters";
        internal const string KnownCheatersFileName = "KnownCheaters.yaml";
        internal const string NotificationsFileName = "Notifications.yaml";
        internal static String ModsConfigFilePath = Path.Combine(Paths.ConfigPath, ValheimEnforcer, ModsFileName);
        internal static String ServerActiveModsFilePath = Path.Combine(Paths.ConfigPath, ValheimEnforcer, ServerActiveModsFileName);
        internal static String CharacterFilePath = Path.Combine(Paths.ConfigPath, ValheimEnforcer, CharacterFolder);
        internal static String KnownCheatersFilePath = Path.Combine(Paths.ConfigPath, ValheimEnforcer, KnownCheatersFileName);
        internal static String NotificationsFilePath = Path.Combine(Paths.ConfigPath, ValheimEnforcer, NotificationsFileName);

        internal static CustomRPC CharacterSaveRPC;
        internal static CustomRPC CheatDetectionRPC;
        // Both directions: the server's challenge goes down, the client's answer comes back on the same RPC.
        internal static CustomRPC CheatHeartbeatRPC;
        internal static CustomRPC ItemDeltaUpdateRPC;
        // The same update as plain package fields. A second RPC rather than a second format on the first one,
        // so a server that predates it simply has no handler - see DeltaWire for how a client finds that out.
        internal static CustomRPC ItemDeltaBinaryRPC;
        internal static CustomRPC FullSyncRequestRPC;

        // Server to the affected client only. Both used to double as the admin's request channel as well;
        // that half now goes through ClientCommandRequestRPC, leaving these to do one thing each.
        internal static CustomRPC ReturnConfiscatedItemsRPC;
        internal static CustomRPC ClearConfiscatedRPC;
        internal static CustomRPC SkillRestoreRPC;

        // One pair for every console command: the request going up, the output coming back. Replaces the
        // four per-command RPCs, each of which had to re-implement the admin check and invent its own reply
        // format - and two of which had no reply at all, so the admin saw nothing either way.
        internal static CustomRPC ClientCommandRequestRPC;
        internal static CustomRPC CommandOutputRPC;

        // The map channel. A pair, and a channel of its own rather than more fields on the character payload:
        // a fully explored map is 8.4 MB before compression, the character payload ceiling is 8 MB, and the
        // character record also has to fit in a ZDO string under InternalStorageMode. Request goes up or down,
        // the blob answers it.
        internal static CustomRPC MapSyncRPC;
        internal static CustomRPC MapRequestRPC;

        // The crash-recovery channel. The server pushes sealed snapshots down and asks for them back on the
        // same RPC (the payload says which); the offer coming up is a channel of its own so the server side
        // of it has one handler and one set of checks.
        internal static CustomRPC RecoveryRPC;
        internal static CustomRPC RecoveryOfferRPC;

        // The audit history channel. A pair rather than two, on the same reasoning as the command pair above:
        // listing and downloading share one server handler and therefore one admin gate. It cannot reuse the
        // command pair - that one carries console lines with a 256 line ceiling, and a week of one player's
        // activity is a file.
        internal static CustomRPC AuditRequestRPC;
        internal static CustomRPC AuditDataRPC;
        internal static CustomRPC ChatRelayRPC;

        public ValConfig(ConfigFile cf) {
            // ensure all the config values are created
            cfg = cf;
            cfg.SaveOnConfigSet = true;
            CreateConfigValues(cf);
            Logger.SetDebugLogging(EnableDebugMode.Value);
            ConfigFileWatcher.Initialize();
            SetupMainFileWatcher();

            CharacterSaveRPC = NetworkManager.Instance.AddRPC("VENFORCE_CHAR", OnServerRecieveCharacter, OnClientReceiveCharacter);
            ReturnConfiscatedItemsRPC = NetworkManager.Instance.AddRPC("VENFORCE_RETURN_CONFISCATED", NoServerHandler, OnClientReceiveConfiscatedItems);
            CheatDetectionRPC = NetworkManager.Instance.AddRPC("VENFORCE_CHEAT", OnServerReceiveCheatReport, OnClientReceiveCheatReport);
            CheatHeartbeatRPC = NetworkManager.Instance.AddRPC("VENFORCE_CHEAT_HB", CheatHeartbeat.OnServerReceive, CheatHeartbeat.OnClientReceive);
            ItemDeltaUpdateRPC = NetworkManager.Instance.AddRPC("VENFORCE_ITEMDELTA", OnServerRecieveDeltaItemUpdate, OnClientReceiveDeltaItemUpdate);
            ItemDeltaBinaryRPC = NetworkManager.Instance.AddRPC("VENFORCE_ITEMDELTA_BIN", OnServerReceiveBinaryDelta, NoClientHandler);
            ClearConfiscatedRPC = NetworkManager.Instance.AddRPC("VENFORCE_CLEAR_CONFISCATED", NoServerHandler, OnClientReceiveClearConfiscated);
            SkillRestoreRPC = NetworkManager.Instance.AddRPC("VENFORCE_SKILL_RESTORE", NoServerHandler, OnClientReceiveSkillRestore);
            FullSyncRequestRPC = NetworkManager.Instance.AddRPC("VENFORCE_FULLSYNC_REQ", OnServerReceiveFullSyncRequest, OnClientReceiveFullSyncRequest);
            ClientCommandRequestRPC = NetworkManager.Instance.AddRPC("VENFORCE_CMD_REQ", OnServerReceiveCommandRequest, NoClientHandler);
            CommandOutputRPC = NetworkManager.Instance.AddRPC("VENFORCE_CMD_OUT", NoServerHandler, OnClientReceiveCommandOutput);
            MapSyncRPC = NetworkManager.Instance.AddRPC("VENFORCE_MAP", OnServerReceiveMap, OnClientReceiveMap);
            // One direction only: a client asks, the server answers on VENFORCE_MAP. The server never has to
            // ask - a full-sync pull already has the client offer its map - so there is no client handler
            // rather than one nothing would ever call.
            MapRequestRPC = NetworkManager.Instance.AddRPC("VENFORCE_MAP_REQ", OnServerReceiveMapRequest, NoClientHandler);
            RecoveryRPC = NetworkManager.Instance.AddRPC("VENFORCE_RECOVERY", NoServerHandler, OnClientReceiveRecovery);
            RecoveryOfferRPC = NetworkManager.Instance.AddRPC("VENFORCE_RECOVERY_OFFER", OnServerReceiveRecoveryOffer, NoClientHandler);
            AuditRequestRPC = NetworkManager.Instance.AddRPC("VENFORCE_AUDIT_REQ", OnServerReceiveAuditRequest, NoClientHandler);
            AuditDataRPC = NetworkManager.Instance.AddRPC("VENFORCE_AUDIT_OUT", NoServerHandler, OnClientReceiveAuditData);
            ChatRelayRPC = NetworkManager.Instance.AddRPC("VENFORCE_CHAT", ChatRelay.OnServerReceive, NoClientHandler);

            SynchronizationManager.Instance.AddInitialSynchronization(CharacterSaveRPC, SendSavedCharacter);

            // Deliberately not in the list below: ServerActiveMods.yaml is output, not config, so it is neither
            // watched nor created empty. Cleared here and rewritten by ModManager.SetModsActive once every plugin
            // has loaded.
            ModManager.DeleteActiveModsFile();
            LoadYamlConfigs(new Dictionary<string, Action<string>>() {
                { ModsConfigFilePath, CreateModsFile },
                { KnownCheatersFilePath, CreateKnownCheatersFile },
                { NotificationsFilePath, CreateNotificationsFile },
                { modules.character.StarterLoadouts.FilePath, CreateLoadoutsFile }
            });
            modules.character.StarterLoadouts.Initialize();
            KnownCheaterTracker.Initialize();
            modules.worldintegrity.KnownPlayerIds.Initialize();
            NotificationTemplates.Initialize();
        }

        private void CreateConfigValues(ConfigFile Config) {
            // Debugmode
            EnableDebugMode = Config.Bind("Client config", "EnableDebugMode", false,
                new ConfigDescription("Enables Debug logging.",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true }));
            EnableDebugMode.SettingChanged += Logger.EnableDebugLogging;
            Logger.CheckEnableDebugLogging();

            // Local rather than synced: this is how console output looks on the machine reading it, so each
            // person decides for themselves rather than inheriting the server's preference.
            EnableTerminalColors = BindLocalConfig("Client config", "EnableTerminalColors", true,
                "Colour the output of this mod's console commands by severity - green for a result, blue for detail lines, amber for a warning, red for a failure. Turn it off if your console theme makes the colours hard to read, or if you are copying output somewhere that would show the markup.");

            AllowPublicDiagnosticCommands = BindServerConfig("Advanced", "AllowPublicDiagnosticCommands", true,
                "If enabled (the default), the two commands that tell somebody nothing but what they could already work out - 'enforcer-help', which lists the command names, and 'enforcer-whoami', which reports what this server makes of the connection the caller is sitting on - run for any player rather than admins only. This exists because the person who most needs to ask 'why am I not an admin here?' is by definition the person the admin check is refusing, and with the answer locked behind that same check an operator whose id is misspelled in adminlist.txt has no way to find out from in-game. Neither command reads or changes anything belonging to the server or to another player, and enforcer-whoami never names another admin. Turn it off if you would rather players could not see the command list at all; every other command stays admin-only regardless.", advanced: true);

            UpdateLoadedModsOnStartup = BindServerConfig("Mods", "UpdateLoadedModsOnStartup", true, "Whether or not the mod configuration file will update its loaded mods once they are detected.");
            AutoAddModsToRequired = BindServerConfig("Mods", "AutoAddModsToRequired", true, "If true, automatically adds mods not found in the optional, admin, or server-only mod lists.");
            RemoveUnloadedModsFromRequired = BindServerConfig("Mods", "RemoveUnloadedModsFromRequired", true, "If enabled, any mod in requiredMods that this server does not have loaded is removed from the list at startup, so a mod taken off the server stops being demanded of every client without anyone editing Mods.yaml. Only requiredMods is touched: optionalMods, adminOnlyMods and serverOnlyMods routinely hold mods the server never runs, and are left alone. This also removes a mod you required by hand that the server does not run itself, including one pinned with a thunderstorePackage - put 'keepWhenUnloaded: true' on those entries and they are left alone without having to turn this off for every other mod. Needs UpdateLoadedModsOnStartup for the removal to reach disk. On by default.");
            AutoAddClientOnlyModsToOptional = BindServerConfig("Mods", "AutoAddClientOnlyModsToOptional", true,"If enabled, mods installed on this server that only run in the game client are added to optionalMods at startup, so players may connect with or without them. BepInEx skips such a mod on a dedicated server (its log says 'because of process filters (valheim.exe)'), so the server never loads it and AutoAddModsToRequired never sees it. Entries are added without a version: any version is allowed and the file is not checked, until you give the entry a version or a thunderstorePackage yourself. A mod already on any list is left where it is. Needs UpdateLoadedModsOnStartup for the entries to reach disk. On by default; turn it off to list these mods yourself, and the server logs a warning naming them instead.");
            ModValidationExemptAdmins = BindServerConfig("Mods", "ModValidationExemptAdmins", false, "If enabled, anyone on the server's adminlist may connect with any mods at all - missing required mods, mods this server does not allow, mismatched versions, modified mod files, unlisted BepInEx patchers, and a missing or wrong attestation. It also covers an admin running no ValheimEnforcer at all, who is otherwise refused for never sending a mod list. The check still runs and its result is still written to the server log, so you can see what your admin was carrying; only the rejection is skipped, and the Discord mod-mismatch notification is not sent for them. This exists so you can test a mod against the live server without editing Mods.yaml first. OFF by default, and be deliberate about turning it on: it makes a place on adminlist.txt the only thing between an account and the entire mod gate, so every admin id in that file needs to be somebody you would trust with an arbitrary client. Admin status is read from the server's own admin list against the connection the request arrived on, so no client can claim it.");
            HashEnforcement = BindServerConfig("Mods", "HashEnforcement", "WhenKnown", "Controls SHA256 file verification of client plugin DLLs during the connect handshake, which catches a mod somebody recompiled with different numbers in it even though its version string is unchanged. 'Off' never checks. 'WhenKnown' (the default) enforces only the mods this server has a recorded hash for, so verification is opt-in per mod and enabling it breaks nothing. 'Strict' additionally rejects any client carrying a Required or AdminOnly mod the server has NO recorded hash for - a deliberately loud signal that the mod list is not fully pinned. Individual mods override this with a 'hashEnforcement' field in Mods.yaml. Note this raises the bar from 'edit one file and rebuild' to 'reverse engineer and patch the enforcer'; it is not a wall.", new AcceptableValueList<string>("Off", "WhenKnown", "Strict"));
            AttestationPolicy = BindServerConfig("Mods", "AttestationPolicy", "Report", "Make each client prove its mod report was generated for THIS connection. The server hands every connection a random value during the handshake and the client returns a digest over that value and the exact mod and patcher list it is sending; the server recomputes it and compares. Without this, a client reports the same list and the same file hashes every session forever, so a client patched to skip the work can replay one captured answer indefinitely. Be clear on what a pass means: it proves the report was produced now, by code that actually ran - it does NOT prove the report is true, because a client that keeps the original DLLs and hashes those still passes. What it costs an attacker is the difference between returning a constant and keeping a working hashing path alive. Off does nothing at all. Report (the default) logs a failure and lets the player in. Require rejects them - and note that a player on an older ValheimEnforcer sends no attestation at all and is therefore rejected too, so only set Require once your pack has rolled out.", new AcceptableValueList<string>("Off", "Report", "Require"));
            ValidatePatchers = BindServerConfig("Mods", "ValidatePatchers", false, "Hold clients to a list of allowed BepInEx patchers, the same way they are held to a list of allowed mods. Patchers are the DLLs in BepInEx/patchers - not plugins. BepInEx loads them before any plugin exists and hands each one the game assemblies to rewrite on the way in, which is a more powerful position than any plugin has, and until now nothing here looked at that folder at all. The list is an allowlist, not a required list: a client with no patchers always passes, and only a patcher the server has not allowed is refused. Off by default. Patchers are enumerated and logged either way, so leave this off for a while first and read the log to see what your players actually carry.");
            AutoAddPatchersToAllowed = BindServerConfig("Mods", "AutoAddPatchersToAllowed", true, "Adds the patchers this server itself has to the allowedPatchers list in Mods.yaml at startup, with their file hashes, so a server running patchers of its own does not have to write them out by hand. Mirrors AutoAddModsToRequired. Hashes are only ever added, never replaced, so an entry an admin pinned by hand survives. Turn it off to curate the list yourself - patchers the server runs are then refused for clients like any other.");
            RecordHashesForLoadedMods = BindServerConfig("Mods", "RecordHashesForLoadedMods", true, "If enabled, the SHA256 of every plugin DLL loaded on this machine is recorded into Mods.yaml at startup, so the mods the server itself runs get pinned with no manual work. Hashes an admin pinned by hand, or that came from a thunderstorePackage, are never overwritten. Requires UpdateLoadedModsOnStartup for the result to reach disk.");
            ResolveThunderstoreHashes = BindServerConfig("Mods", "ResolveThunderstoreHashes", true, "If enabled, the server downloads any mod in Mods.yaml carrying a 'thunderstorePackage' field (format Owner-ModName or Owner-ModName-Version, the same format a Thunderstore manifest uses, with hexium/ or a Strata host and / in front for a package on those sites), hashes the DLLs inside the archive in memory, records them, and discards the download. This is how you pin a client-only mod the server never loads itself, and what lets OfferModDownloads offer one. Each package is downloaded once and re-downloaded only when its pinned version changes. Only thunderstore.io is contacted unless UseHexium or StrataHosts allow more; arbitrary download URLs are deliberately not supported. On by default; turn it off if this server should make no outbound requests, along with AutoFillThunderstorePackages.");
            OfferModDownloads = BindServerConfig("Mods", "OfferModDownloads", true, "If enabled, a player turned away for their mods is offered a fix. The server's mod list already goes to every connecting client; with this on it also tells the client it may install from it. ValheimEnforcer itself never installs anything for a player: a player who has the separate mod sync add-on gets a 'Fix mods' button in the connection error window, and everyone else sees the usual list of what to change. A server with this on also accepts players who carry that add-on, unless Mods.yaml lists it, in which case the entry decides. Only entries that can be pinned exactly are offered: a 'thunderstorePackage' with a version (or one ResolveThunderstoreHashes has resolved) AND recorded file hashes, so the client downloads exactly the build the server checks for and refuses anything that does not match. Mods with no package or no hash are listed as things the player has to fix by hand. Unlisted mods the player carries are offered to be turned off. Nothing is installed without the player confirming it, and packages on a Strata host only once the player has allowed that host in the add-on's own config. On by default; AutoFillThunderstorePackages fills in the packages for the mods this server runs.");
            AutoFillThunderstorePackages = BindServerConfig("Mods", "AutoFillThunderstorePackages", true, "If enabled, a mod in Mods.yaml with no 'thunderstorePackage' gets one filled in, so it can be offered to players (OfferModDownloads) and resolved (ResolveThunderstoreHashes) without writing each one by hand. The server first reads the manifest.json of the package folder the mod is installed in - the BepInEx/plugins/Owner-Name folder r2modman and Gale create - which needs no network. Failing that it looks the mod up on thunderstore.io, then on Hexium and the Strata hosts this server may use (UseHexium, StrataHosts), and only accepts a result after downloading that exact version and finding the plugin in it; for a mod the server runs itself, the file has to be the very one the server runs. Filled-in entries are marked 'packageSource' and kept current when the mod is updated; a thunderstorePackage you wrote yourself is never touched, and deleting packageSource makes a filled-in one yours. Each mod that lacks a manifest is looked up once, and the result is remembered in Mods.yaml. On by default.");
            UseHexium = BindServerConfig("Mods", "UseHexium", false, "If enabled, the server may also download mod packages from Hexium (valheim.hexium.gg), for mods that are not on Thunderstore or whose build there differs. Entries in Mods.yaml can then name one as 'thunderstorePackage: hexium/Owner-ModName-Version', a mod installed by r2modman or Gale whose version is not on Thunderstore is looked for on Hexium, and so is a mod with no package (AutoFillThunderstorePackages). The downloads are checked and hashed exactly like Thunderstore's, and players with the mod sync add-on are offered them the same way. Off by default, which means Hexium is never contacted.");
            UseHexium.SettingChanged += (sender, args) => modules.mods.PackageSites.SettingsChanged();
            // Local, not synced: which machines this server connects to is for whoever runs it, not for every
            // admin who can change settings in game.
            StrataHosts = BindLocalConfig("Mods", "StrataHosts", "", "Strata mod hosts this server may also download mod packages from, separated by commas, for example 'mods.example.com, strata.example.org:8443'. Anyone can run a Strata host, so there is no default. Entries in Mods.yaml can then name a package there as 'thunderstorePackage: mods.example.com/Owner-ModName-Version', and mods that are not on Thunderstore are looked for on each host in the order given. The downloads are checked and hashed exactly like Thunderstore's. Hosts are contacted over https, except localhost. A player with the mod sync add-on is only offered a package on one of these hosts after allowing that host in the add-on's own AllowedStrataHosts setting. Empty by default, which means no Strata host is ever contacted. Server-only: changed in this file, never synced.");
            StrataHosts.SettingChanged += (sender, args) => modules.mods.PackageSites.SettingsChanged();
            EnableCharacterEnforcement = BindServerConfig("Player Sync", "EnableCharacterEnforcement", true, "Master switch for every Player Sync rule that takes something away from a character or puts something back. Enabled (the default), each rule below applies as it is set. Disabled, none of them do: nothing is confiscated, no skill is lowered or raised back, no item is handed back, and custom data, the Forsaken Power, food, known recipes and texts, statistics, the map and the spawn point are neither cleared for a new character nor put back for a returning one - on the client or by ServerSideJoinEnforcement. Characters are still saved on the server the whole time, each one exactly as its player brings it, so switching this back on later starts from where everybody actually is and needs no CatchupOverwriteOnJoin. Confiscated items and recorded skill reductions are kept, and the admin commands that hand them back still work. Starter loadouts and the character limit have switches of their own and are not affected, and a reported skill level outside the 0-100 the game can produce is still corrected.");
            RemoveNontrackedItemsFromJoiningPlayers = BindServerConfig("Player Sync", "RemoveNontrackedItemsFromJoiningPlayers", true, "If enabled, any items that are not tracked by the server will be removed from joining player's inventories.");
            AddMissingItemsFromPlayerServerSave = BindServerConfig("Player Sync", "AddMissingItemsFromPlayerServerSave", true, "If enabled, any items the player does not have that are listed on the server will be given to the player when joining");
            RestoreSkillsFromPlayerServerSave = BindServerConfig("Player Sync", "RestoreSkillsFromPlayerServerSave", true, "If enabled, a returning character whose skills are below the levels the server holds for them has them raised back to those levels when they join - the skill counterpart of AddMissingItemsFromPlayerServerSave. This is what brings a character back after its local save was deleted and the character recreated under the same name: the server still holds their progress, and without this the recreated character's blank skills would be uploaded as the new record on their first save. Never lowers a skill; PreventExternalSkillRaises covers the other direction. Skipped on a dirty reconnect unless ItemReturnForDirtyReconnection is on, for the same reason item restoration is: the stored copy can be a delta window stale, and the one way it can hold a higher skill than the player has is a death the server never heard about. On by default.");
            PreventExternalSkillRaises = BindServerConfig("Player Sync", "PreventExternalSkillRaises", true, "If enabled, player skill gains outside of the server are removed when connecting.");
            NewCharactersRemoveExtraItems = BindServerConfig("Player Sync", "NewCharactersRemoveExtraItems", false, "If enabled, new characters that have no existing character file will have all items removed except for starting items.");
            NewCharacterSetSkillsToZero = BindServerConfig("Player Sync", "NewCharacterSetSkillsToZero", false, "If enabled, new characters will have their skills set to zero. Prevents players from raising skills before connecting.");
            PreventExternalCustomDataChanges = BindServerConfig("Player Sync", "PreventExternalCustomDataChanges", true, "If enabled, tracks player custom data. Warning: custom data can be large and can impact how other mods function.");
            newCharacterClearCustomData = BindServerConfig("Player Sync", "newCharacterClearCustomData", true, "If enabled, new characters will have their custom data cleared.");
            PassthroughCompatModCustomData = BindServerConfig("Player Sync", "PassthroughCompatModCustomData", true, "Leaves inventory-describing custom data owned by slot mods (ExtraSlots and its CustomSlots addon, EquipmentAndQuickSlots including its 2.x legacy keys, InventorySlots) to those mods instead of tracking and enforcing it. These mods keep a serialized backup of every slot item in player custom data and restore those items whenever a character loads with empty slots; when the enforcer tracked that backup and re-applied its (stale) copy on every spawn, each death resurrected and duplicated the player's slot gear. With this enabled the affected keys are never stored in server saves, never streamed as deltas, and never overwrite the live player's own value, and the mods' per-item slot-memory keys are ignored when deciding whether an item matches the save. Disable only to restore the old behaviour.", advanced: true);
            // The flag is read from worker threads through a volatile snapshot (see CompatCustomData); keep
            // that snapshot current from the main thread, including on config reload and server sync.
            PassthroughCompatModCustomData.SettingChanged += (sender, args) => modules.compat.CompatCustomData.RefreshEnabled();
            modules.compat.CompatCustomData.RefreshEnabled();
            PlayerCustomDataPassthroughPrefixes = BindServerConfig("Player Sync", "PlayerCustomDataPassthroughPrefixes", "", "Comma separated key prefixes in a character's custom data that are left to the mod that owns them instead of being tracked and enforced - the same treatment PassthroughCompatModCustomData gives the slot mods, for any other mod. A matched key is never stored in a server save, never sent in incremental updates, and never overwrites the live player's own value. Use it for keys a mod keeps current itself and that the server's older copy would only roll back: large state rewritten constantly (the server log names any key big enough to matter, see MaxDeltaUpdateKB) and layout or progress keys. Matching is by prefix and case sensitive. Empty by default. Note that newCharacterClearCustomData still clears these keys for a character joining for the first time.", advanced: true);
            ItemCustomDataIgnoredPrefixes = BindServerConfig("Player Sync", "ItemCustomDataIgnoredPrefixes", "", "Comma separated key prefixes in an item's custom data that do not count when deciding whether a player's item matches the server's save - for per-use state a mod rewrites during play, such as a crossbow's loaded bolt or a shot counter, which would otherwise make the item look changed. The keys stay on the items. Only list keys that carry nothing worth protecting: whatever is listed here can be edited offline without the server noticing, so never list a bag's contents or an enchantment. Matching is by prefix and case sensitive. Empty by default.", advanced: true);
            // Both are read from worker threads through volatile snapshots (see CompatCustomData).
            PlayerCustomDataPassthroughPrefixes.SettingChanged += (sender, args) => modules.compat.CompatCustomData.RefreshPrefixes();
            ItemCustomDataIgnoredPrefixes.SettingChanged += (sender, args) => modules.compat.CompatCustomData.RefreshPrefixes();
            modules.compat.CompatCustomData.RefreshPrefixes();
            KnownTextPassthroughPrefixes = BindServerConfig("Player Sync", "KnownTextPassthroughPrefixes", modules.compat.CompatKnownTexts.DefaultPrefixes, "Comma separated key prefixes in a character's known texts that are left to the mod that owns them instead of being tracked and enforced. Valheim's known texts are the compendium - the runestone and lore entries a character has read - but nothing namespaces the keys, so some mods keep per-player progression there. EpicMMO is the shipped case: its level, experience and attribute points are one entry each, all prefixed EpicMMOSystem. Progression is only captured on full saves, never on deltas, so enforcing such a key against the server's copy would roll back everything earned since the last one. A matched key is never stored in a server save and never overwrites the live player's own value. Matching is by prefix and case sensitive. Leave this empty to track known texts in full, and note that it does not exempt anything from NewCharacterClearKnownTexts.", advanced: true);
            // Parsed into a volatile snapshot read from worker threads (see CompatKnownTexts); keep it
            // current from the main thread, including on config reload and server sync.
            KnownTextPassthroughPrefixes.SettingChanged += (sender, args) => modules.compat.CompatKnownTexts.RefreshPrefixes();
            modules.compat.CompatKnownTexts.RefreshPrefixes();
            EpicMMOKnownTextCompat = BindServerConfig("Player Sync", "EpicMMOKnownTextCompat", true, "Only does anything when EpicMMO is installed, and only for a character joining this server for the first time under NewCharacterClearKnownTexts. EpicMMO does not read its level out of the known texts when something asks for it - it reads them once in a Game.SpawnPlayer patch and publishes what it found to the player's ZDO and custom data, which is where its own monster scaling reads a player's level from. That patch runs before the enforcer's join validation, so the reset left the character at level 1 while the world went on scaling monsters to the level they walked in with for the rest of the session. With this on, the reset is done ahead of every spawn patch when the server has already confirmed the character is new, so EpicMMO reads the reset state itself; when the join had to wait for that answer and there was nothing left to get in front of, EpicMMO is asked to read again afterwards instead. Turn it off to leave EpicMMO entirely alone, at the cost of the stale level above. Nothing here changes what is reset - only when, and who is told about it.", null, true);
            NewCharacterStartingItems = BindServerConfig("Player Sync", "NewCharacterStartingItems", "ArmorRagsChest,ArmorRagsLegs,Torch", "Comma separated prefab names a brand new character is allowed to arrive holding when NewCharactersRemoveExtraItems is enabled. Anything else in their inventory on their first join is confiscated, as is any item above quality 1. Names are matched exactly (case insensitively), not as substrings, so 'Torch' does not also permit 'TorchMist'. Change this if your modpack starts players with different gear; leave it empty to allow no starting items at all.");
            ConfiscateUnidentifiableItems = BindServerConfig("Player Sync", "ConfiscateUnidentifiableItems", false, "Controls what happens to an inventory item whose ItemDrop prefab does not resolve on the client - usually a modded item, or an entry another mod created directly. These cannot be tracked, matched or handed back, so by default they are left alone and logged. Enable to confiscate them instead; note that a confiscated item with no prefab name can never be returned with the confiscation commands.", null, true);
            InitialCharacterSyncWaitSeconds = BindServerConfig("Player Sync", "InitialCharacterSyncWaitSeconds", 10, "How long a joining client waits for the server's answer about its stored character before giving up and treating the character as new. The answer normally arrives during the connection handshake, well before the world finishes loading, so this only matters if that is delayed. Set to 0 to never wait. Either way the character is treated as NEW when no answer arrives - the local save file on the joining machine is never used as the baseline for a server.", true, 0, 60);
            ValidateItemCustomData = BindServerConfig("Player Sync", "ValidateItemCustomData", true, "If enabled, custom data on items will be validated.");
            ValidateItemDurability = BindServerConfig("Player Sync", "ValidateItemDurability", true, "If enabled, a returning player's item whose durability is higher than the server's save holds for it, by more than ItemValidationDurabilityAllowedVariance, counts as changed and is put back to the saved durability. Only checked while RepairChangedItemsInPlace is on; with it off durability is not checked at all, as in earlier versions. Lower durability is ordinary wear and always passes. Skipped after a crash or dropped connection, because a repair at a workbench only reaches the server with a full save.");
            ItemValidationDurabilityAllowedVariance = BindServerConfig("Player Sync", "ItemValidationDurabilityAllowedVariance", 10f, "How far above the saved durability an item may be before ValidateItemDurability counts it as changed.", true, 0, 100f);
            RepairChangedItemsInPlace = BindServerConfig("Player Sync", "RepairChangedItemsInPlace", true, "If enabled (the default), a returning player's item that matches the server's save in everything except its custom data, or a durability above the saved one, is put back to the saved values where it is - same slot, still equipped - instead of being confiscated and replaced with a fresh copy of the saved item. The player ends up with the item the server holds either way; this stops their gear being unequipped, moved, or, with a backpack mod, emptied onto the ground. Like any other hand-back it is skipped after a crash or dropped connection unless ItemReturnForDirtyReconnection is on. Turn it off to confiscate items with changed custom data as earlier versions did; durability is then not checked at all.", null, true);
            SavePlayerStatusEffectsOnLogout = BindServerConfig("Player Sync", "SavePlayerStatusEffectsOnLogout", true, "Whether or not to save active character effects on logout and reapply on login");
            ItemRemovalForDirtyReconnection = BindServerConfig("Player Sync", "ItemRemovalForDirtyReconnection", false, "Leniency for dirty reconnects (crash/timeout, where the server save may be up to one delta window stale). RemoveNontrackedItemsFromJoiningPlayers always runs otherwise; if this is enabled, untracked items are NOT confiscated when the player's last disconnect was dirty, so crash victims keep items gained in the unsaved window.");
            ItemReturnForDirtyReconnection = BindServerConfig("Player Sync", "ItemReturnForDirtyReconnection", false, "Leniency for dirty reconnects. AddMissingItemsFromPlayerServerSave always restores missing tracked items on a clean join, and RestoreSkillsFromPlayerServerSave raises lowered skills the same way; on a dirty reconnect both are skipped by default (to avoid duping items consumed, or handing back skill lost to a death, in the unsaved window) unless this is enabled.");
            ServerSideJoinEnforcement = BindServerConfig("Player Sync", "ServerSideJoinEnforcement", true, "If enabled, the server re-applies the join rules (item confiscation, skill clamping, custom-data, Forsaken Power and food reset) to the first full character save a RETURNING player uploads each session, instead of trusting the client to have done it. This is the returning-character counterpart to the first-save enforcement the server already runs for brand new characters: the client runs the same checks, but the client is what you are defending against, so this is the copy a modified client cannot skip. Honours RemoveNontrackedItemsFromJoiningPlayers, PreventExternalSkillRaises, PreventExternalCustomDataChanges, PreventExternalForsakenPowerChanges, PreventExternalFoodChanges and the dirty-reconnect leniency settings, so turning those off turns off the matching server-side check too. Inert if none of them are on.");
            CatchupOverwriteOnJoin = BindServerConfig("Player Sync", "CatchupOverwriteOnJoin", false, "For switching this mod back on after the server has run without it for a while. The characters it already holds a save for still count as returning players, but those saves stopped being updated when the mod was turned off, so a normal join would enforce the stale copy - confiscating what a player gained in the meantime, lowering their skills and putting back their old progression, Forsaken Power, food, custom data and map. While this is enabled, a returning character is instead adopted exactly as the joining client holds it, and the stored save is replaced by it on that join; nothing is confiscated, lowered or restored, on the client or by ServerSideJoinEnforcement. The confiscated item and skill reduction records are kept, a pending admin skill restore still lands, and a character the server has no save for is still held to the new-character rules. Enforcement against returning players is effectively suspended while this is on, so turn it off again once everyone has rejoined. The replaced saves are not kept - enable EnableSaveArchives first if you want a copy of them. Off by default.");

            PreventExternalForsakenPowerChanges = BindServerConfig("Player Sync", "PreventExternalForsakenPowerChanges", false, "If enabled, each character's save records the Forsaken Power they have selected, and it is put back when they join - so a power picked up in a solo world or on another server, one this server may never have unlocked at its boss stones, cannot be brought in. Selecting a power at a boss stone while playing here is saved as normal. A character whose save was written before this was enabled has no power recorded yet: they keep the one they arrive with on their next join and are tracked from then on, so switching this on strips nobody. Also checked server side when ServerSideJoinEnforcement is on. Pair with NewCharacterClearForsakenPower, which covers a character's first join. Off by default.");
            NewCharacterClearForsakenPower = BindServerConfig("Player Sync", "NewCharacterClearForsakenPower", false, "If enabled, a character joining this server for the first time has their Forsaken Power cleared, so one selected in a solo world or on another server does not come with them. They can select one at a boss stone here as normal. Pair with PreventExternalForsakenPowerChanges, which stops a returning character bringing a different one in later. Off by default.");
            NewCharacterResetMapExploration = BindServerConfig("Player Sync", "NewCharacterResetMapExploration", false, "If enabled, a character joining this server for the first time has their map of this world wiped: explored areas, anything a cartography table revealed, and their saved pins. Valheim keeps a separate map for every world, so arriving with this one already uncovered means having played a copy of this world somewhere else - or being a character whose save an admin deleted to reset them, who now gets a fresh map along with everything else. The wipe only happens once the server has confirmed it holds no save for the character; if that answer has not arrived by the time the join is validated the map is left alone, because unlike an item a wiped map cannot be given back. The map lives only in the player's own character file and never reaches the server, so this is carried out by the client and cannot be checked server side. Off by default.");
            PreventExternalFoodChanges = BindServerConfig("Player Sync", "PreventExternalFoodChanges", false, "If enabled, each character's save records the foods they have eaten and how long each has left, and those exact foods are put back when they join. Vanilla keeps eaten food in the player's own character file, so without this a player can log off, eat food this server has not reached yet in a solo world, and come straight back with it - or just top their food back up for free. A returning character gets back what they left with, whatever they ate or let run out in between; a character joining for the first time has all their food cleared, and can eat as normal once here. A character whose save was written before this was enabled has no foods recorded yet: they keep what they arrive with on their next join and are tracked from then on, so switching this on strips nobody. The record is only as fresh as the character's last save, so after a crash or dropped connection a player can get back the burn time used since then - at most FullSyncPullIntervalMinutes' worth. Also checked server side when ServerSideJoinEnforcement is on. Off by default.");
            EnableProgressionSync = BindServerConfig("Player Sync", "EnableProgressionSync", false, "Master switch for storing a character's map, known recipes, trophies, statistics and spawn point on the server the way their items and skills already are. Everything in this group lives in the player's own character file, which means a player can edit it offline and a corrupted local save loses it for good; with this on the server keeps its own copy, hands it back on join, and its copy is the one that counts. Nothing is stored until at least one of the Sync* settings below is also on, and no extra data crosses the wire or reaches the disk while this is off. Note what this cannot do: the server can restore a statistic and refuse a value higher than the one it holds, but it has no way to prove any individual increment was earned honestly, so treat the statistics as progress that survives a lost save rather than as a cheat-proof record. Steam and Xbox achievement unlocks are held by the platform, not in the save, and are not touched at all. Off by default; every part of the feature is inert until this is on.");
            SyncMapExploration = BindServerConfig("Player Sync", "SyncMapExploration", false, "If enabled, the server stores each character's map of this world - explored ground, what a cartography table revealed, and their saved pins - and pushes its copy back when they join. A map uncovered in a copy of this world elsewhere is replaced by what this server has seen, and a player whose local character file is lost gets their exploration back. The map is stored beside the character save as an opaque .map file rather than inside it, because a fully explored map is 8.4 megabytes before compression; a real one costs tens of kilobytes to a megabyte of disk per character per world. The client only rebuilds and uploads it when something has actually been explored since the last upload, at most once every MapSyncIntervalMinutes and once more at logout, because building it is not free on the player's machine. Requires EnableProgressionSync. Not stored in InternalStorageMode - a megabyte of opaque bytes per character does not belong in the world file - so the two together leave the map untracked and say so in the log. Off by default.");
            SyncKnownItems = BindServerConfig("Player Sync", "SyncKnownItems", false, "If enabled, the server stores what each character knows - recipes, build pieces, materials, crafting stations, discovered biomes, runestone texts and permanent unlocks - and restores its copy on join. This is the opposite end of NewCharacterClearKnownRecipes: instead of wiping what a character arrived knowing because there is nothing to check it against, the server now has something to check it against, and anything learned somewhere it did not see is replaced. Vanilla rediscovers a recipe the moment the player holds its materials and has seen its crafting station, so the materials and stations are what is really being held and the recipe list is rebuilt from them on arrival. Requires EnableProgressionSync. Off by default.");
            SyncTrophies = BindServerConfig("Player Sync", "SyncTrophies", false, "If enabled, the server stores the trophy list vanilla keeps in each character file - every trophy that character has ever picked up, which is what the compendium reads - and restores it on join. Kept separate from SyncKnownItems because vanilla files trophies by prefab name while everything else is a localization token, and because an admin may reasonably want one without the other. Requires EnableProgressionSync. Off by default.");
            SyncPlayerStats = BindServerConfig("Player Sync", "SyncPlayerStats", false, "If enabled, the server stores each character's statistics - the counters behind the in-game Statistics panel and the post-1.0 achievement system: kills, deaths, distance travelled, items crafted, pieces placed and the rest - and restores them on join. A counter the client reports above the value the server holds was raised somewhere this server did not see, and is put back, the same way PreventExternalSkillRaises handles skills. Be clear about the limit: the server can hold a ceiling and restore a lost save, but it cannot verify that any single increment was honest. Achievement unlocks themselves are held by Steam or Xbox rather than in the save and are not affected. Requires EnableProgressionSync. Off by default.");
            SyncSpawnPoint = BindServerConfig("Player Sync", "SyncSpawnPoint", false, "If enabled, the server stores where each character respawns on this world - the bed they have claimed, and the point the game falls back to when that bed is gone - and restores it on join, so a lost or corrupted local character file no longer means waking up at the start stone with a base on the other side of the map. Only the spawn point is stored; where a character logged out and where they died are deliberately not, because putting a player back at a stale logout point would relocate somebody who has since walked away. Requires EnableProgressionSync. Off by default.");
            MapSyncIntervalMinutes = BindServerConfig("Advanced", "MapSyncIntervalMinutes", 15, "How often, in minutes, a client may upload its map. Building the upload means rebuilding and compressing an 8.4 megabyte package on the player's own machine, so this is deliberately coarse; the client also skips the upload entirely when nothing has been explored since the last one, and sends once more at logout regardless. Only used when SyncMapExploration is on.", advanced: true, valmin: 1, valmax: 240);
            NewCharacterClearPlayerStats = BindServerConfig("Player Sync", "NewCharacterClearPlayerStats", false, "If enabled, a character joining this server for the first time starts with their statistics at zero rather than carrying in the totals from wherever they were played before. The same reasoning as NewCharacterSetSkillsToZero, and worth knowing before turning it on: these counters are per character and not per world, so this discards a record of everything that character has ever done anywhere, and it cannot be undone. Only used when SyncPlayerStats is on. Off by default.");
            EnableSaveArchives = BindServerConfig("Backups", "EnableSaveArchives", false, "Master switch for keeping rolling, compressed archives of this server's world save together with its character saves. The game already rotates backups of its own - two of them, uncompressed, of the world only - so what this adds is a longer history, compression, and the character store in the same archive. That last part is the reason it exists: restoring one of the game's backups puts the world back and leaves every character exactly as they were, which is its own kind of rollback. Be aware of the cost before switching it on. A real world file reaches 200 megabytes, the game's own rotation already keeps around a gigabyte beside it, and each archive here is another copy of that on top - compressed, but still measured in hundreds of megabytes. Archives are written after a world save finishes, never during one, so an archive is always of a complete save. Off by default; every part of the feature is inert until this is on.");
            SaveArchiveIntervalMinutes = BindServerConfig("Backups", "SaveArchiveIntervalMinutes", 120, "The shortest gap, in minutes, between two archives. An archive is only ever taken just after a world save completes, so the real cadence is this rounded up to the next save; a value below the server's own save interval simply means every save. enforcer-archive-now ignores this for one archive.", valmin: 5, valmax: 1440);
            SaveArchiveKeepCount = BindServerConfig("Backups", "SaveArchiveKeepCount", 5, "How many archives to keep. The oldest beyond this are deleted right after a new one is written, and lowering it takes effect at the next archive rather than one file at a time - this is a setting about disk space, so it has to give the disk back when you ask.", valmin: 1, valmax: 100);
            SaveArchiveMaxTotalMB = BindServerConfig("Backups", "SaveArchiveMaxTotalMB", 0, "A ceiling, in megabytes, on what all archives together may occupy. Oldest first are deleted until the total fits. 0 means no ceiling, and SaveArchiveKeepCount alone decides. The newest archive is never deleted to satisfy this, so setting it below the size of a single archive keeps one rather than none.", valmin: 0, valmax: 1000000);
            SaveArchiveIncludeCharacters = BindServerConfig("Backups", "SaveArchiveIncludeCharacters", true, "Whether to include the Characters folder - every player's items, skills, confiscation record and, if it is on, their synced progression. On by default, because a world restored without it is a world where everybody's character is from a different moment in time.");
            SaveArchiveIncludeConfig = BindServerConfig("Backups", "SaveArchiveIncludeConfig", true, "Whether to include this mod's own configuration: the .cfg and the YAML files beside it (Mods.yaml, Notifications.yaml, KnownCheaters.yaml, PlayerIds.yaml). Small, and it is what makes an archive enough to rebuild a server from. Other mods' configuration is deliberately not included - it is not this mod's to copy around.");
            SaveArchiveCompression = BindServerConfig("Backups", "SaveArchiveCompression", "Fastest", "How hard to compress. 'Fastest' is the default and the right answer for a world file, which is already dense; 'Optimal' buys a little more at a large cost in CPU time on a file this size; 'NoCompression' just packs the files together. The work happens on a background thread either way, so this trades disk against a background core rather than against frame time.", new AcceptableValueList<string>(new string[] { "Fastest", "Optimal", "NoCompression" }));
            SaveArchivePath = BindServerConfig("Backups", "SaveArchivePath", "", "Where archives are written. Empty means BepInEx/config/ValheimEnforcer/Archives. Point it at another drive if you would rather not keep a second copy of the world on the same one that holds the first.");
            EnableCrashRecovery = BindServerConfig("Crash Recovery", "EnableCrashRecovery", false, "Master switch for emergency crash recovery. Every few minutes the server hands each connected player a sealed snapshot of their own character - encrypted and signed with a key that never leaves the server, so it is opaque to whoever is holding it and useless anywhere else. If this server then crashes and comes back from an older save, it asks for those snapshots back and adopts the ones that verify and are genuinely newer than what it holds. Understand the trade before switching it on. The world and the character store are separate saves and roll back independently, so restoring a character to a state newer than the world can re-introduce items whose source in the world - the chest they came out of, the vein they were mined from - has itself rolled back. That is item duplication, and it is inherent to putting a character back rather than a fault in how it is done. It is also why restoration only ever happens inside a narrow window after an unclean shutdown. Note what this is not: the client cannot read its own snapshot, so this is no help against a lost or corrupted LOCAL character file - EnableProgressionSync is what covers that direction. Off by default; every part of the feature is inert until this is on.");
            CrashRecoveryAutoRestore = BindServerConfig("Crash Recovery", "CrashRecoveryAutoRestore", true, "Whether a verified, newer snapshot is adopted on its own while the recovery window is open, or whether the window only reports what could be restored. On by default, because the window is already narrow and only opens after an unclean shutdown - but it is a separate switch from EnableCrashRecovery so an admin can have the snapshots kept and distributed without the server ever acting on one unasked. With this off, nothing a client hands back is ever applied.");
            CrashRecoveryWindowMinutes = BindServerConfig("Crash Recovery", "CrashRecoveryWindowMinutes", 30, "How long after an unclean shutdown the server keeps accepting snapshots. The window opens only when the previous run left no clean-shutdown marker, and closes on its own after this many minutes; an admin can open one by hand with enforcer-recovery-open for a rollback the server could not have noticed, such as a restore from a backup.", valmin: 1, valmax: 720);
            CrashRecoveryPushIntervalMinutes = BindServerConfig("Crash Recovery", "CrashRecoveryPushIntervalMinutes", 10, "How often each connected player is sent a fresh snapshot. This is the bound on how much can be lost: a crash costs at most whatever happened since a player's last snapshot. It is also the bandwidth knob - a snapshot is a compressed character save, tens to hundreds of kilobytes, sent per player per interval - so a busy server should think about this number rather than only about the smallest one.", valmin: 1, valmax: 120);
            CrashRecoveryKeepBlobs = BindServerConfig("Crash Recovery", "CrashRecoveryKeepBlobs", 3, "How many characters' snapshots a client keeps per world. One file per character, each replaced by a newer one rather than accumulating, so this bounds how many different characters are remembered rather than how many copies of one.", valmin: 1, valmax: 20);
            EnableStarterLoadouts = BindServerConfig("Player Sync", "EnableStarterLoadouts", false, "Master switch for starter loadouts: a kit of items, skill levels, known materials and a spawn point handed to a character joining this server for the first time. The kits themselves are written in Loadouts.yaml beside this file, and DefaultStarterLoadout says which one new characters get. A loadout is granted AFTER the new-character rules have stripped whatever the character arrived with, so its items do not also need listing in NewCharacterStartingItems, and it may hand over an upgraded item even though the allowlist refuses one that turns up on its own. Skills are only ever raised, never lowered. Off by default.");
            DefaultStarterLoadout = BindServerConfig("Player Sync", "DefaultStarterLoadout", "", "The name of the loadout in Loadouts.yaml that a character joining for the first time gets. Empty means none, which leaves the feature doing nothing even with EnableStarterLoadouts on. A name that is not in the file is reported in the log and treated as none, rather than as a reason to refuse the join.");
            RecordSkillReductions = BindServerConfig("Player Sync", "RecordSkillReductions", true, "If enabled (the default), every time this mod lowers a character's skill - a returning character clamped back to the level the server holds for them under PreventExternalSkillRaises, or a first-time character's skills set to zero under NewCharacterSetSkillsToZero - the skill, the level it was lowered from and to, when, and why are written into that character's save, and enforcer-skills-list shows them. That record is what lets an admin undo one: enforcer-skills-restore puts each skill back to the highest level it was recorded being lowered from, straight away if the player is online and on their next join if not, and enforcer-skills-clear forgets a record without restoring anything. Only reductions this mod makes are recorded - the skill loss on death is the game's own, and a reported value the game could never produce (above 100, negative) is corrected without a record because there is nothing valid to put it back to. Turn this off to stop recording; records already made are kept until they are restored or cleared.");
            NewCharacterClearKnownRecipes = BindServerConfig("Player Sync", "NewCharacterClearKnownRecipes", true, "If enabled, a character joining this server for the first time forgets every recipe and build piece they discovered somewhere else. Valheim discovers a recipe as soon as the player knows its materials and crafting station, so the materials, crafting stations and trophies they know are cleared too - the same reset as the game's resetknownitems command - and discovery starts again from what they are carrying once the other new-character rules have run. Like NewCharacterResetMapExploration this only happens once the server has confirmed it holds no save for the character, because forgotten recipes cannot be given back, and it is carried out by the client because recipes never reach the server. Never applies in singleplayer or to a listen host's own character. Note that on a server which already has players, anyone joining for the first time since Valheim Enforcer was installed has no save yet and counts as new. On by default.");
            NewCharacterClearKnownTexts = BindServerConfig("Player Sync", "NewCharacterClearKnownTexts", true, "If enabled, a character joining this server for the first time forgets its known texts - the runestone and lore entries of the in-game compendium, read somewhere this server never saw. Vanilla's own reset does not cover these: Player.ResetCharacterKnownItems, which NewCharacterClearKnownRecipes runs, clears recipes, materials, crafting stations and trophies and leaves known texts untouched. That matters beyond the compendium, because some mods keep per-player progression in the same dictionary - EpicMMO stores a character's level, experience and attribute points there, one entry each - so with this off a first-time joiner whose items, skills, recipes and custom data were all reset still arrives at the level they reached elsewhere. KnownTextPassthroughPrefixes does not exempt anything from this; it governs what is enforced between joins, not what a character may bring in on its first one. Like the recipe and map resets this cannot be undone, so it only happens once the server has confirmed it holds no save for the character, and it is carried out by the client because known texts never reach the server. Never applies in singleplayer or to a listen host's own character. On by default.");

            EnforceCharacterLimit = BindServerConfig("Player Sync", "EnforceCharacterLimit", false, "Master switch for the one-character-per-account rule. When enabled, an account may only join with a character the server already has a save for, up to MaxCharactersPerAccount; any other character is refused at the connect handshake and told which character to use instead. Characters that already have a save are always allowed, so turning this on never locks out an existing player - it only stops new characters being added. Freeing a slot means deleting that character's save file (BepInEx/config/ValheimEnforcer/Characters/<accountId>/<Name>.yaml), which is what a character reset already involves. Off by default.");
            MaxCharactersPerAccount = BindServerConfig("Player Sync", "MaxCharactersPerAccount", 1, "How many characters one account may have on this server when EnforceCharacterLimit is enabled. Accounts that already have more than this keep every character they have; the limit only blocks adding another.", valmin: 1, valmax: 20);
            CharacterLimitExemptAccounts = BindServerConfig("Player Sync", "CharacterLimitExemptAccounts", "", "Comma-separated list of account ids allowed to connect with any number of characters, regardless of EnforceCharacterLimit. Independent of admin status - an id listed here does not need to be an admin, and an admin is not exempt unless listed (or CharacterLimitExemptAdmins is enabled). Both the platform-prefixed form (Steam_76561198012345678) and the bare id (76561198012345678) are accepted. Note this setting is synced to connected clients, so the ids in it are visible to players.");
            CharacterLimitExemptAdmins = BindServerConfig("Player Sync", "CharacterLimitExemptAdmins", false, "If enabled, anyone on the server's adminlist is exempt from the character limit without needing an entry in CharacterLimitExemptAccounts. Off by default so the two permissions stay separate.");

            // Migration. Deliberately local (non-synced) configs: these are server-only operational settings
            // with no client-side behaviour, and the path in particular would otherwise be pushed to every
            // connected client, exposing the server's filesystem layout. Edit them in the config file; the
            // server-side main file watcher reloads it.
            ImportServerCharacters = BindLocalConfig("Migration", "ImportServerCharacters", false, "If enabled, the server imports character saves from the ServerCharacters mod once at startup, so players migrating from it keep their inventory and skills instead of having everything confiscated on their first join. Characters that already have a save here are left alone, so the pass is safe to leave on. IMPORTANT: uninstall ServerCharacters first - the two mods are declared incompatible and BepInEx will refuse to load ValheimEnforcer while both are present. The files ServerCharacters leaves behind in the character folder are what gets read; nothing is moved or deleted. Off by default.");
            ServerCharactersImportPath = BindLocalConfig("Migration", "ServerCharactersImportPath", "", "Where to look for ServerCharacters' character files. Leave empty to use the game's own local character folder, which is where ServerCharacters puts them and which follows Valheim's -savedir argument automatically. Only set this if you moved the files somewhere else.");

            // portable mode
            InternalStorageMode = BindServerConfig("Advanced", "InternalStorageMode", false, "If enabled, player character data will be stored within your world. Enables full portability of the world without having to synchronize configurations.", advanced: true);
            StallWarningThresholdMs = BindServerConfig("Advanced", "StallWarningThresholdMs", 100, "How long (in milliseconds) one of this mod's operations may take before it is reported as a frame hitch in the log. Covers the periodic cheat scans, the character delta flush and character saves. Purely diagnostic - it changes nothing about what the mod does, it only decides when a slow operation is worth a warning. Lower it while chasing a stutter report; raise it, or set 0 to disable the warning entirely, if a slow disk makes it noisy.", advanced: true, valmin: 0, valmax: 10000);
            ConfigPollIntervalSeconds = BindServerConfig("Advanced", "ConfigPollIntervalSeconds", 30, "How frequently (in seconds) the mod polls config files on disk for changes.", advanced: true, valmin: 1, valmax: 300);
            DeltaSynchronizationFrequencyInSeconds = BindServerConfig("Advanced", "CharacterDeltaTracker", 15, "Minimum time (in seconds) between incremental inventory/skill/custom-data updates. Updates are only produced when the player's inventory actually changes, so an idle player sends nothing; this is a rate limit rather than a polling interval.", advanced: true, valmin: 5, valmax: 300);
            FullSyncPullIntervalMinutes = BindServerConfig("Advanced", "FullSyncPullIntervalMinutes", 25, "How often (in minutes) the server asks connected players to upload a full character save. Full saves are a periodic reconciliation layered on top of the incremental delta updates (CharacterDeltaTracker); they are no longer tied to the world/profile autosave.", advanced: true, valmin: 1, valmax: 1440);
            MaxDeltaUpdateKB = BindServerConfig("Advanced", "MaxDeltaUpdateKB", 1024, "Largest incremental character update (CharacterDeltaTracker), in kilobytes before compression, the server accepts. A larger one is not used: the server logs which character sent it and asks that player for a full save instead. Clients keep any single custom-data key bigger than half of this, and never bigger than 256, out of their incremental updates and send it with full saves only; the server log names such keys, so they can be added to PlayerCustomDataPassthroughPrefixes if their mod keeps them itself.", advanced: true, valmin: 256, valmax: 8192);
            HashComputeTimeoutSeconds = BindServerConfig("Advanced", "HashComputeTimeoutSeconds", 30, "Maximum time spent hashing local plugin DLLs at startup before giving up and reporting the remainder as unverifiable. Hashing runs on background threads and usually takes well under a second; this is a safety valve for a stalled disk, not a tuning knob.", advanced: true, valmin: 5, valmax: 300);
            ThunderstoreMaxArchiveMB = BindServerConfig("Advanced", "ThunderstoreMaxArchiveMB", 128, "Largest package archive, in megabytes, the server will download when resolving mod hashes, from any site. Archives are held in memory while their DLLs are hashed, so this is also the peak transient allocation; packages are resolved one at a time so it is never multiplied. Larger archives are skipped and logged.", advanced: true, valmin: 1, valmax: 512);
            FullSyncMaxConcurrentPlayers = BindServerConfig("Advanced", "FullSyncMaxConcurrentPlayers", 5, "Maximum number of players the server asks to upload a full character save at the same time. Larger player counts are staggered into successive waves of this size to avoid a bandwidth spike. 10 is safe on a healthy server; lower it on constrained upload/VPS hosts.", advanced: true, valmin: 1, valmax: 50);
            EnforceRoutedRpcSender = BindServerConfig("Advanced", "EnforceRoutedRpcSender", true, "If enabled (the default), the server verifies the sender id on every routed network message against the connection it actually arrived on, and corrects it if they disagree. Valheim's routed RPC carries a sender id that the sending client writes and the server never checks, so without this a modified client can impersonate any other connected player - running admin commands, getting someone else banned, or overwriting another player's character save. This affects only forged packets; an honest client is never touched. Leave it on unless another mod is misbehaving because of it, in which case report the mod - turning this off re-opens sender spoofing for this mod AND every other routed RPC on the server.", advanced: true);

            CharacterCacheIdleMinutes = BindServerConfig("Advanced", "CharacterCacheIdleMinutes", 30, "How long, in minutes, the server keeps a character's save in memory after that character was last touched - a save, an incremental update, a death record, or a login. Saves on disk are always the authority, so an entry dropped from memory costs one file read the next time that player's data changes; this exists so a busy server's memory reflects who is playing now rather than everyone who has joined since the last restart. Keep it above FullSyncPullIntervalMinutes so players who are online but idle are not reloaded after every periodic pull. 0 keeps every character in memory until restart, which is what earlier versions did. Not used with InternalStorageMode.", advanced: true, valmin: 0, valmax: 1440);
            // Read from the character store's worker thread through a volatile snapshot; keep that snapshot
            // current from the main thread, including on config reload and server sync.
            CharacterCacheIdleMinutes.SettingChanged += (sender, args) => modules.character.CharacterStore.SetIdleEvictionMinutes(CharacterCacheIdleMinutes.Value);
            modules.character.CharacterStore.SetIdleEvictionMinutes(CharacterCacheIdleMinutes.Value);
            MemoryReportIntervalMinutes = BindServerConfig("Advanced", "MemoryReportIntervalMinutes", 0, "When above 0, writes the summary enforcer-memory prints to the server log every this-many minutes: process working set, managed heap, what this mod is holding (cached characters, audit buffers, per-player tables) and the world's object counts. Purely diagnostic. Off by default.", advanced: true, valmin: 0, valmax: 1440);

            CharacterWriteIntervalSeconds = BindServerConfig("Advanced", "CharacterWriteIntervalSeconds", 0, "When above 0, a character changed by an incremental update is written to disk at most once every this-many seconds, instead of after every update. The copy in memory is what the server works from either way, so nothing a connected player does is affected; what changes is how far the FILE can trail it. Full saves, deaths, a player leaving, a player joining and a server shutdown all still write straight away, so this only ever delays the routine updates in between. The cost is the obvious one: a server that dies without shutting down loses up to this many seconds of those updates for whoever was mid-session, on top of the rate limit they already ride (CharacterDeltaTracker). Worth turning on for a busy server, where rewriting a whole character for every player every few seconds is the largest single source of memory churn this mod has; 30 to 60 is a sensible value. 0, the default, writes after every update as earlier versions did. Not used with InternalStorageMode.", advanced: true, valmin: 0, valmax: 600);
            CharacterWriteIntervalSeconds.SettingChanged += (sender, args) => modules.character.CharacterStore.SetWriteIntervalSeconds(CharacterWriteIntervalSeconds.Value);
            modules.character.CharacterStore.SetWriteIntervalSeconds(CharacterWriteIntervalSeconds.Value);
            FullSyncSpreadAcrossInterval = BindServerConfig("Advanced", "FullSyncSpreadAcrossInterval", true, "If enabled (the default), the periodic full character saves are asked for one player at a time, evenly spaced across FullSyncPullIntervalMinutes, rather than from everybody at once in waves at the end of it. Each player is still asked exactly as often. The difference is to the server: a full save is the most expensive thing a player sends, and a hundred of them inside a minute is a burst of work and memory every interval where one every few seconds is nothing at all. Turn it off to go back to waves of FullSyncMaxConcurrentPlayers, which that setting then controls again.", advanced: true);
            FastCharacterWriter = BindServerConfig("Advanced", "FastCharacterWriter", true, "If enabled (the default), character saves are written by a purpose-built writer instead of the general YAML serializer. The file is the same file - same keys, same layout, read back by the same reader, and interchangeable with saves written the other way - but producing it costs a small fraction of the memory, which matters because a character is rewritten every time a player's inventory changes. The writer checks itself against the serializer once at startup and hands everything back to the serializer for the session if the two disagree about anything, saying so in the log. Turn this off only if you suspect it of a problem; saves keep working exactly as they did before it existed.", advanced: true);
            FastCharacterWriter.SettingChanged += (sender, args) => CharacterYaml.SetEnabled(FastCharacterWriter.Value);
            CharacterYaml.SetEnabled(FastCharacterWriter.Value);
            // Read only on the main thread, by WritePlayerCharacterToSave, so no worker snapshot is needed.
            BackgroundCharacterWrites = BindServerConfig("Advanced", "BackgroundCharacterWrites", true, "If enabled (the default), character saves are written to disk on a background thread. The game takes a quick copy of the character and carries on, and the file is written a moment later - the same file, published the same way. Before this, every save this machine made for itself was written in the middle of a frame: on a client that is the join, every death and every respawn, each a visible stutter with a large character. Saves of the same character that pile up are written once, anything that reads a character back waits for its pending write first, and logging out, a server shutting down and quitting all wait for every pending write before going on. Saves clients send to a server were already written in the background and still are, regardless of this setting. Turn this off only if you suspect it of a problem; saves are then written on the spot, exactly as before. The in-world copy InternalStorageMode keeps is written on the spot either way, because the world's data can only be changed from the game's main thread.", advanced: true);
            BinaryDeltaUpdates = BindServerConfig("Advanced", "BinaryDeltaUpdates", true, "If enabled (the default), the server tells connecting clients it accepts incremental character updates in a compact binary form, and clients that understand that send it instead of YAML. Same content either way; the binary form costs the server a few kilobytes to read where the YAML one cost around a hundred and fifty, once per player every few seconds, on the main thread. Clients running a build from before this existed keep sending YAML and are handled as they always were, and turning this off makes every client do the same from its next connection.", advanced: true);
            CaptureCustomDataOnRespawn = BindServerConfig("Advanced", "CaptureCustomDataOnRespawn", true, "If enabled (the default), a player's custom data is recorded at the save the game takes just before every respawn, so what other mods wrote there survives the respawn. Many mods only write their player data into the character at the moment the game saves it - Travel Totems keeps its unlocked totems that way, EpicLoot its bounties and adventure progress - and the game's own save before a respawn is one this mod never used to see. The respawn then put back the copy this mod last recorded, which could be up to half an hour old, and the other mod read that back in: totems unlocked since were forgotten on every death. Only used with PreventExternalCustomDataChanges, and only after a player's join has been checked, so what a character arrives with is enforced exactly as before. Turn this off to go back to the old behaviour.", advanced: true);

            EnableCheatDetection = BindServerConfig("Anti-Cheat", "EnableCheatDetection", true, "Master switch for client-side cheat scanning. When enabled the client checks running processes, the DLLs loaded into the game, and open window titles against a catalog of known cheat tools. Only matched entries are reported to the server - the player's full process list is never transmitted.");
            DetectInjectedCheatAssemblies = BindServerConfig("Anti-Cheat", "DetectInjectedCheatAssemblies", true, "Detect injected cheat menus by the namespace of the types they load into the game, including assemblies that arrive mid-session. This is the vector that sees a cheat which is not a BepInEx plugin: it has no file in BepInEx/plugins to hash, it is not in the mod list the client declares at join, and a menu that draws inside the game has neither a process nor a window to find it by - but its own types are loaded in this process, and their namespace survives renaming the file. Currently covers ValheimTooler and Valheaven (a.k.a. ValheimAdminMenu). Both are auto-banned on a confirmed detection regardless of ActionOnDetection. High confidence, very low cost: an assembly is inspected once and the result cached for the session.");
            DetectValheimTooler = BindServerConfig("Anti-Cheat", "DetectValheimTooler", true, "Include ValheimTooler in the injected-assembly scan. Split out from the rest because it predates the catalog and servers may already have turned it off. Requires DetectInjectedCheatAssemblies.");
            DetectProxyLoaders = BindServerConfig("Anti-Cheat", "DetectProxyLoaders", true, "Detect proxy-DLL loaders: a copy of a Windows system DLL sitting beside valheim.exe instead of in System32. Windows resolves a DLL from the game folder first, so dropping one there gets it loaded into the game ahead of the real one, which then does as it likes and forwards the genuine exports on. This is how Valheaven ships (as version.dll) and it is the standard way to load a cheat that is not a mod. The check is not the name - every name involved is a real Windows DLL the game legitimately loads - it is where the file was loaded FROM, so it survives renaming and rebuilding. Every flagged file is hashed, and the hash decides first: a build known to be a cheat is reported under that tool's own name and cannot be allowlisted away. BepInEx's own doorstop is a winhttp.dll proxy and is recognised as such. The graphics names (dxgi, d3d9/10/11/12, ddraw, opengl32) are reported as low confidence and never enforced on their own, because ReShade, Special K and ENB all install exactly this way. Everything else is an injector nobody has identified and follows ActionOnDetection, legitimate ones included - nothing is trusted here that an admin has not vouched for. If you recognise one, put its hash in AllowedProxyLoaderHashes rather than its name in IgnoredCheatProcesses. Requires ScanLoadedModules.");
            DetectCheatTools = BindServerConfig("Anti-Cheat", "DetectCheatTools", true, "Scan for the built-in catalog of known cheat tools: WeMod/Wand, ArtMoney, PLITCH, Speed Gear, Squalr, WPE Pro, and the injectors/loaders used to deliver Valheim cheats (SharpMonoInjector, Xenos, Extreme Injector, ValheimTooler launcher, ValHack, Valheim Mod Menu). Tools with no legitimate purpose are auto-banned; the rest follow ActionOnDetection.");
            DetectCheatEngine = BindServerConfig("Anti-Cheat", "DetectCheatEngine", true, "Include Cheat Engine in the catalog scan (process names, window titles, and injected speedhack/DBK modules). Its TfrmMain/TfrmMemView window classes are generic Delphi names shared by legitimate software, so a class-only sighting is logged but never kicked or banned. Note: Cheat Engine has legitimate uses — prefer Log action over Kick/Ban. Requires DetectCheatTools.");
            DetectGenericTrainers = BindServerConfig("Anti-Cheat", "DetectGenericTrainers", true, "Flag any running process whose executable name contains the word 'trainer' (e.g. 'Valheim Trainer.exe', 'Hitman 3 Trainer - FLiNG.exe'). Catches FLiNG, MrAntiFun and Cheat Happens trainers without listing each one. Follows ActionOnDetection.");
            ScanLoadedModules = BindServerConfig("Anti-Cheat", "ScanLoadedModules", true, "Scan the native DLLs loaded into the game process itself. This is the only way to see a cheat that has already injected and then closed its launcher, and it survives renaming the tool's executable. Also carries the proxy-loader check (DetectProxyLoaders). Cheap - the module list is local to our own process.");
            ScanWindowTitles = BindServerConfig("Anti-Cheat", "ScanWindowTitles", true, "Scan open window classes and titles. Catches tools that have been renamed to evade the process-name check, most notably Cheat Engine. Generic framework window classes (e.g. Delphi's TfrmMain) are treated as low confidence: the server logs the sighting but takes no action on it alone.");
            ScanElevatedProcesses = BindServerConfig("Anti-Cheat", "ScanElevatedProcesses", true, "Let the process scan see programs run as administrator and background services. Valheim's runtime silently leaves those out of its own process list - roughly a third of what runs on a typical desktop - so without this any cheat tool started elevated, WeMod/Wand included, is invisible to the process check. Names are read from a Windows process snapshot without opening any process, and as before only matched names are reported to the server. Turn off only to go back to the old process list if this causes a problem. Windows only.", advanced: true);
            AdditionalCheatProcesses = BindServerConfig("Anti-Cheat", "AdditionalCheatProcesses", "", "Comma-separated list of extra process names to treat as cheat tools, without the '.exe' suffix, matched exactly and case-insensitively. Empty by default. Suggested opt-in values for strict servers: x64dbg, x32dbg, x96dbg, ProcessHacker, SystemInformer, HxD, ReClass.NET, ollydbg, Scylla_x64, frida, Fiddler, Charles. WARNING: every one of those is a standard developer tool with heavy legitimate use by modders and streamers, which is why none of them ship enabled. Deliberately excluded from the built-in catalog and NOT recommended here: Aurora (collides with Aurora RGB lighting software), Process Lasso (a CPU priority optimiser, not a speedhack), AutoHotkey (compiled scripts take arbitrary names, so the check is worthless, and it is widely used for accessibility and key remapping), and MSI Afterburner/RivaTuner/OBS (their overlay DLLs look injector-shaped).");
            IgnoredCheatProcesses = BindServerConfig("Anti-Cheat", "IgnoredCheatProcesses", "", "Comma-separated allowlist of process, module or window names to never flag, matched as a case-insensitive substring. Applied last, so it overrides the built-in catalog and AdditionalCheatProcesses. Use this to keep playing when a legitimate program trips a signature. An entry containing a path separator ('\\' or '/') is also matched against the folder a proxy DLL was loaded from, so a whole directory can be exempted - entries without one keep matching names only, so an existing entry like 'steam' cannot become an exemption for the entire game folder. One thing this no longer overrides: a proxy DLL whose build is known to be a cheat is matched before any allowlist, and DetectProxyLoaders is the only way past that.");
            AllowedProxyLoaderHashes = BindServerConfig("Anti-Cheat", "AllowedProxyLoaderHashes", "", "Comma-separated SHA256 hashes of proxy DLLs to treat as legitimate, matched against the hash of the file itself, case-insensitively. Empty by default, and this is the right escape hatch to reach for when DetectProxyLoaders flags something it should not. A proxy DLL is judged by where it was loaded from, and the game folder is also where every mod manager puts its own loader - so past the names, a legitimate loader is not distinguishable from a cheat by name or by path, and the file's own content is all that is left. The hash of the flagged file is printed in the server log line for the detection; copy it from there. Two things this deliberately does not do. It does not exempt a build known to be a cheat: those are matched first and cannot be allowlisted. And it does not exempt a name - a hash is one specific file, so the check keeps working against every other DLL that later turns up under the same name, which is the whole difference between this and putting the name in IgnoredCheatProcesses. Set it on the server; connected clients pick it up on their next module scan, but a player already kicked has to rejoin.");
            //DetectSpeedhack = BindServerConfig("Anti-Cheat", "DetectSpeedhack", true, "Detect speedhack via Unity time vs. wall-clock drift.");
            CheatDetectionAction = BindServerConfig("Anti-Cheat", "ActionOnDetection", "Kick", "Server-side action taken when a cheat tool is reported. Note that dedicated game-cheating tools (injectors, ValheimTooler, Valheaven, ValHack, Valheim Mod Menu) are always auto-banned regardless of this setting, and low-confidence sightings (generic window classes, graphics proxy DLLs) are always logged only, regardless of this setting. An unidentified proxy loader follows this setting: it says a loader is installed, not which one. See AllowedProxyLoaderHashes if one of those turns out to be legitimate.", new AcceptableValueList<string>("Log", "Kick", "Ban"));
            CheatScanIntervalSeconds = BindServerConfig("Anti-Cheat", "ScanIntervalSeconds", 30, "Seconds between periodic client scan ticks. The process, module and window scans are staggered across successive ticks so their cost never lands on the same frame, so each individual scan runs every three intervals. Injected-assembly detection is event-driven and not affected by this interval.", false, 5, 300);
            BannedProxyLoaderHashes = BindLocalConfig("Anti-Cheat", "BannedProxyLoaderHashes", "", "Comma-separated SHA256 hashes of proxy DLLs to ban on sight, in addition to the builds this mod already knows. Matched on the server against the hashes a client reports for a DLL loaded from the game folder - both the whole file and its code - so a build you have identified is banned from the next report on, without waiting for a release. Server-only: never sent to clients. The hash to paste is in the server log line for the detection. Same format as AllowedProxyLoaderHashes; a hash in both lists is banned.");
            BannedAssemblyNamespaces = BindLocalConfig("Anti-Cheat", "BannedAssemblyNamespaces", "", "Comma-separated namespaces to ban on sight when a client reports unaccounted code carrying them (see ReportUnaccountedCode). Matched exactly or as a dotted prefix, so 'Foo' covers 'Foo.UI' and not 'FooBar'. Server-only: never sent to clients.");
            BannedAssemblyMvids = BindLocalConfig("Anti-Cheat", "BannedAssemblyMvids", "", "Comma-separated module version ids (MVIDs, the GUID printed in the server log for an unaccounted assembly) to ban on sight. An MVID names one exact build of an assembly, whatever it is called. Server-only: never sent to clients.");
            VerifyDoorstopTarget = BindServerConfig("Anti-Cheat", "VerifyDoorstopTarget", true, "Only treat the winhttp.dll in the game folder as BepInEx's own loader when the assembly it started is the BepInEx preloader this game is actually running. Anything else is reported as a low-confidence sighting: logged, never acted on. Turn off to go back to recognising it by the files installed beside it. Requires DetectProxyLoaders.", advanced: true);
            DetectUnlistedGameFolderDlls = BindServerConfig("Anti-Cheat", "DetectUnlistedGameFolderDlls", true, "Report any DLL loaded into the game from the game folder itself that the game does not ship there, whatever its name. The game folder is where Windows looks first, so a DLL placed there is loaded ahead of the real one. Reported as a low-confidence sighting with the file's hashes: logged, never acted on, unless the hash is a known cheat build or listed in BannedProxyLoaderHashes. Requires ScanLoadedModules.");
            ReportUnaccountedCode = BindServerConfig("Anti-Cheat", "ReportUnaccountedCode", true, "Have clients report managed code loaded into the game that no installed mod, patcher, BepInEx or the game itself accounts for - for example an assembly loaded straight from memory. Each report names the assembly, its build id (MVID), up to eight namespaces, its file name without the folder, what it patches and whether it draws on screen. The server logs each one once per session and bans only on a match against the cheat catalog, BannedAssemblyNamespaces or BannedAssemblyMvids.");
            DetectAntiCheatTampering = BindServerConfig("Anti-Cheat", "DetectAntiCheatTampering", true, "Have the client check that nothing has patched the cheat detector's own methods or detached it from the game's assembly loading. A finding is a medium-confidence sighting: written to the server log and posted to the moderation channel (Discord.NotifyCheatSuspected), never kicked or banned on by itself. Requires EnableCheatDetection.");
            DetectCheatToolArtifacts = BindServerConfig("Anti-Cheat", "DetectCheatToolArtifacts", true, "Watch for data that known cheat tools write into the world and onto items: an object created with a cheat tool's marker is handled like any other structure detection (StructureValidationAction, Discord.NotifyStructureFlagged), and an item carrying one is logged and posted to the moderation channel (Discord.NotifyItemOrigin) without any action, because items change hands. Read on the server from data it already receives, so it works whether or not the client's own scan is running.", advanced: true);
            CheatScanHeartbeat = BindServerConfig("Anti-Cheat", "CheatScanHeartbeat", true, "The server asks each connected client for the state of its cheat scan every CheatHeartbeatIntervalMinutes, and the client must answer even when it has found nothing. A client that stops answering is logged, and fed to ReportClientContradictions as the cheat-heartbeat guard. An answer that shows the scan stopped, reports that never arrived, or anti-cheat tampering is a medium-confidence sighting: logged and posted to the moderation channel, never acted on by itself. Requires EnableCheatDetection.");
            CheatHeartbeatIntervalMinutes = BindServerConfig("Anti-Cheat", "CheatHeartbeatIntervalMinutes", 5, "Minutes between heartbeat checks for each client. Each client is checked on its own schedule, so the server never asks everybody at once.", false, 1, 60);
            CheatHeartbeatTimeoutSeconds = BindServerConfig("Anti-Cheat", "CheatHeartbeatTimeoutSeconds", 60, "How long a client has to answer a heartbeat check before it counts as missed.", true, 15, 600);
            CheatHeartbeatMissesAllowed = BindServerConfig("Anti-Cheat", "CheatHeartbeatMissesAllowed", 2, "Consecutive missed heartbeat checks before the client is reported. One missed answer is usually a hitch; several in a row is not.", true, 1, 10);

            EnableStructureValidation = BindServerConfig("World Integrity", "EnableStructureValidation", false, "Master switch for server-side validation of the structures clients place. When enabled, the server inspects the objects arriving from each client and reports the ones no legitimate client can produce: geometry that is not in any build menu, and pieces whose health is above what the prefab was designed to hold. This is the check for somebody spawning dungeon rooms, dvergr towns and ruins into a world - the structures that show a nameplate with no crafter on it, cannot be destroyed, and flatten the ground where they land. Off by default; every part of the feature is inert until this is on.");
            DetectNonBuildableStructures = BindServerConfig("World Integrity", "DetectNonBuildableStructures", true, "Flag a client that creates a structure which is in no build menu. Membership of a piece table is what makes a prefab placeable at all - by the hammer, the hoe, the cultivator, and by every blueprint or bulk-building mod, which all place out of those same tables - so a mod's own pieces are covered automatically and a large blueprint cannot trip this.");
            BlockSpawnObjectRPC = BindServerConfig("World Integrity", "BlockSpawnObjectRPC", true, "Block ZNetScene's SpawnObject RPC, an unused routed call that nothing in the game legitimately sends but which lets any client have the server instantiate any prefab by hash - creatures and items, not just structures. When on (the default), every client-originated SpawnObject is refused, reported to the moderation Discord channel (the structureFlagged notification, controlled by Discord.NotifyStructureFlagged) and follows StructureValidationAction for what happens to the player - which defaults to Log, so the default is 'block it and post to Discord' without kicking or banning. A structure spawned this way is reported as a structure detection either way. The call is refused before the server relays it, so no other client receives it either. Works on its own; EnableStructureValidation is not required. Calls the server makes itself are never blocked, and admins are exempt while StructureValidationExemptAdmins is on. Turn this off in case a mod on your server legitimately has clients send this RPC; non-buildable structures sent through it are still refused while structure validation is on.");
            DetectExcessiveStructureHealth = BindServerConfig("World Integrity", "DetectExcessiveStructureHealth", true, "Flag a client that writes a piece's health above the maximum its prefab allows, which is how an indestructible structure is actually made - there is no separate invulnerability flag in Valheim, just an absurd number in the health field. The ceiling accounts for world modifiers that raise building health, and repairing a piece to full is never flagged. Health that was already too high before the client touched it is attributed to nobody, so walking past a cheated structure cannot get an innocent player reported; use Enforcer-Scan-Structures to find those. This is the one check that needs a hook on every ZDO the server deserializes - it compares against the health the object held before the client's write, which no longer exists once the packet is done - so the hook is only installed when this and EnableStructureValidation are both on at startup, and turning either on in a running server takes a restart before this check begins working. The other checks, and the server-side death handling under ServerSideJoinEnforcement, are unaffected either way.");
            StructureHealthAllowedMultiplier = BindServerConfig("World Integrity", "StructureHealthAllowedMultiplier", 1f, "Headroom on the health ceiling, for servers running a mod that raises piece health at runtime rather than on the prefab (a building-strength skill, for example). 1 means the prefab's own maximum, which is correct for vanilla and for mods that edit the prefab. Raise it only if legitimate pieces are being flagged, and prefer IgnoredStructurePrefabs if only a few prefabs are affected.", advanced: true, valmin: 1f, valmax: 1000f);
            StructureValidationAction = BindServerConfig("World Integrity", "StructureValidationAction", "Log", "Server-side action taken against a player caught placing invalid structures. Detections are always written to the server log and posted to Discord regardless of this setting; this only controls what happens to the player. Defaults to Log so a server can watch the detector for a while before letting it remove anybody.", new AcceptableValueList<string>("Log", "Kick", "Ban"));
            RemoveDetectedStructures = BindServerConfig("World Integrity", "RemoveDetectedStructures", false, "Destroy a flagged structure instead of only reporting it. Deliberately separate from the action above, and off by default, because a false positive here deletes something rather than merely naming it - run with this off first and read the log. Note this removes the structure, not the terrain flattening that came with it; that arrives as separate objects and still needs re-terraforming by hand.");
            StructureValidationExemptAdmins = BindServerConfig("World Integrity", "StructureValidationExemptAdmins", true, "Whether anyone on the server's adminlist is exempt from structure validation. On by default, unlike the other admin exemptions in this mod: spawning a non-buildable prefab is an ordinary thing to do with devcommands, and an admin building with them should not have to notice this feature exists. Turn it off to hold admins to the same rules as everyone else.");
            DetectItemOrigins = BindServerConfig("World Integrity", "DetectItemOrigins", false, "Master switch for checking where a player's new equipment came from. A crafted item records who made it; an item conjured with devcommands or a mod menu records nobody, because only the crafting path ever writes that field. Note that having no crafter is perfectly normal on its own - every loot drop, chest item and trader purchase in the game has none - so the server works out from the loaded prefabs which equipment has no uncrafted route at all, and only reports that. Only items that have just appeared are examined, never whole inventories, so gear a character already had is never re-examined and no migration is needed. This warns and never confiscates. Off by default; every part of the feature is inert until this is on.");
            DetectUncraftedEquipment = BindServerConfig("World Integrity", "DetectUncraftedEquipment", true, "Report equipment that appears with no crafter recorded and that nothing in this world drops, sells or spawns. The list of things obtainable without crafting is read from the loaded prefabs - drop tables, creature drops, pickables and trader stock - so a modded boss with a custom weapon drop is covered without anyone listing it. Requires DetectItemOrigins.");
            DetectUnknownCrafterIds = BindServerConfig("World Integrity", "DetectUnknownCrafterIds", true, "Report equipment whose crafter is a player id nobody on this server has ever reported. Somebody who spawns gear and then stamps a crafter on it has to invent a number, and an invented one belongs to no player here. Trading is unaffected: the question is whether the id is known, not whether it is yours, so a sword one player made and gave to another is fine. Ids are collected from connected players and kept in PlayerIds.yaml. Expect some noise at first - an item crafted by somebody who has not joined since you enabled this has a crafter the registry does not know yet - and note that nothing is reported at all until the registry has somebody in it. Requires DetectItemOrigins.");
            ItemOriginExemptAdmins = BindServerConfig("World Integrity", "ItemOriginExemptAdmins", true, "Whether admins are exempt from item origin checks. On by default, matching StructureValidationExemptAdmins: spawning items is an ordinary thing to do with devcommands and an admin should not have to notice this feature exists.");
            IgnoredItemOriginPrefabs = BindServerConfig("World Integrity", "IgnoredItemOriginPrefabs", "", "Comma-separated allowlist of item prefab names never reported, matched as a case-insensitive substring so one entry can cover a family. Applied before every other check. This is the escape hatch for a mod that hands out gear by a route the prefab scan cannot see - a quest reward written in code, an item granted by a script - and it is the thing to reach for rather than turning the feature off.");
            DetectInventoryGrid = BindServerConfig("World Integrity", "DetectInventoryGrid", true, "Report items sitting in an inventory cell that inventory does not have. Every item records the grid cell it occupies, so an item in column 11 of an eight-column inventory is not suspicious, it is impossible - the only way to produce one is to have resized the grid, which is a feature of the injected cheat menus and of nothing else. Only items that have just appeared are examined, never whole inventories, so nothing a character already had is re-examined and no migration is needed. This warns; it never confiscates. What it also does is record a contradiction against the connection, so it counts toward ContradictionThreshold alongside the network guards - see enforcer-trust.");
            InventoryGridExemptAdmins = BindServerConfig("World Integrity", "InventoryGridExemptAdmins", true, "Whether admins are exempt from the inventory grid check. On by default, matching ItemOriginExemptAdmins.");
            MaxInventoryWidth = BindServerConfig("World Integrity", "MaxInventoryWidth", 8, "Columns a player inventory may legitimately have. 8 is correct for vanilla and for every inventory mod in wide use: vanilla builds the player inventory eight columns wide and offers no way to change that - Player.SetInventorySize takes ROWS only - and ExtraSlots, AzuExtendedPlayerInventory and EquipmentAndQuickSlots all add rows and leave the width alone. Raise it only if a mod on your server genuinely widens the grid; 0 disables the column check. Requires DetectInventoryGrid.", advanced: true, valmin: 0, valmax: 64);
            MaxInventoryHeight = BindServerConfig("World Integrity", "MaxInventoryHeight", 0, "Rows a player inventory may legitimately have, or 0 to not check rows at all. Off by default because, unlike the width, there is no answer that is right for everybody: vanilla itself sells rows at the trader up to nine, and ExtraSlots, AzuExtendedPlayerInventory and EquipmentAndQuickSlots each add more on top, some of them hidden. Set this only if you know what your own mod set produces - count the rows on a fully equipped player and add a margin - and watch the log before trusting it. A vanilla server can use 9. Requires DetectInventoryGrid.", advanced: true, valmin: 0, valmax: 64);
            IgnoredStructurePrefabs = BindServerConfig("World Integrity", "IgnoredStructurePrefabs", "", "Comma-separated allowlist of prefab names never flagged, matched as a case-insensitive substring so one entry can cover a family of prefabs (e.g. 'dvergrprops_' covers all of them). Applied last, so it overrides every check above. This is the escape hatch when a mod on your server legitimately creates an object this detector does not recognise - reach for it rather than turning the whole feature off, and reach for it before enabling RemoveDetectedStructures.");

            EnableRpcGuards = BindServerConfig("Network Integrity", "EnableRpcGuards", false, "Master switch for server-side validation of the vanilla routed RPCs a client can send. Valheim relays these without checking anything about who sent them or what they contain, so one modified client can teleport everybody into the ocean, delete a base, impersonate an admin in chat or one-shot another player. Each guard below inspects the packet on the server, where a client cannot lie about it, and drops the ones no legitimate client produces. Off by default; every guard is inert until this is on.");
            GuardChatSenderName = BindServerConfig("Network Integrity", "GuardChatSenderName", true, "Replace the display name on every relayed chat message with the name the SERVER holds for that connection. Valheim carries the sender's name inside the chat payload, written by the sending client and never checked, so any client can speak as any player or as an admin - a documented feature of the cheat tools in circulation. This rewrites the name rather than dropping the message, so an honest player never notices and an impersonator simply appears under their own name. No false positives are possible. Requires EnableRpcGuards.");
            GuardPlayerTeleportRpc = BindServerConfig("Network Integrity", "GuardPlayerTeleportRpc", true, "Refuse the RPC_TeleportPlayer message from non-admin clients. It teleports whoever RECEIVES it, and a client may address it to everybody at once, so it is the cheapest way to relocate a whole server into the ocean or the Ashlands. Vanilla sends it from exactly one place - the admin-only 'recall' console command - so an admin using recall still works while everyone else is refused. Honours RpcGuardExemptAdmins. Requires EnableRpcGuards.");
            GuardZdoDestruction = BindServerConfig("Network Integrity", "GuardZdoDestruction", true, "Filter the DestroyZDO message, which names a list of world objects for the server to delete and is checked for nothing at all - not ownership, not distance, not count. Vanilla only ever sends it for objects the sending client owns, so this drops the ids a client neither owns nor is standing near, and lets the rest through. Objects the SERVER destroys are never filtered. The packet is filtered rather than dropped whole, so one bad id cannot cancel a legitimate batch. Requires EnableRpcGuards.");
            MaxZdoDestroysPerPacket = BindServerConfig("Network Integrity", "MaxZdoDestroysPerPacket", 512, "Largest number of objects one client may ask the server to delete in a single DestroyZDO message. Ids beyond this are discarded and the sender is reported. Vanilla batches a client's destroys per frame, so legitimate packets are small even when a large structure collapses; the default leaves generous headroom. Requires GuardZdoDestruction.", advanced: true, valmin: 8, valmax: 100000);
            ZdoDestroyProximityMetres = BindServerConfig("Network Integrity", "ZdoDestroyProximityMetres", 96f, "How far from a client's last known position an object may be for that client to be allowed to destroy it, when the server does not have the client recorded as its owner. Ownership is the primary test and covers the normal case; this is the tolerance for the window where a client has taken ownership of something and the server has not caught up. A zone is 64 metres, so the default is a little over one zone. Requires GuardZdoDestruction.", advanced: true, valmin: 16f, valmax: 10000f);
            GuardDamageRpc = BindServerConfig("Network Integrity", "GuardDamageRpc", true, "Drop relayed damage messages carrying impossible values. Damage in Valheim is applied by the victim's own client from numbers the ATTACKER's client wrote, and nothing checks them, so a modified client can send any figure it likes at any player or creature. This rejects NaN, infinity, negative components and totals above MaxAllowedHitDamage. It is a sanity bound, not a damage model: it stops one-shot kills and health-bar corruption, it does not try to work out whether a plausible hit was earned. Requires EnableRpcGuards.");
            MaxAllowedHitDamage = BindServerConfig("Network Integrity", "MaxAllowedHitDamage", 5000f, "Largest total damage a single relayed hit may carry before it is dropped as impossible. The total is the sum of every damage component in the hit, before the receiver applies resistances and multipliers. Vanilla's heaviest hits land in the low hundreds, so the default is roughly an order of magnitude of headroom for modded weapons, damage-multiplier mods and world modifiers. Raise it if a mod on your server legitimately deals more; lower it only after watching the log. Requires GuardDamageRpc.", advanced: true, valmin: 100f, valmax: 1000000f);
            GuardPvpDamage = BindServerConfig("Network Integrity", "GuardPvpDamage", false, "Refuse player-to-player damage on the server when the victim has PvP switched off. Vanilla already refuses this on the victim's own client, but the check is skipped whenever the attacker sets the hit's ignore-PvP flag - and that flag is written by the attacker, so a modified client sets it and kills anybody it likes. This re-runs the decision on the server, where the flag carries no weight. Self-damage is always allowed: a player standing in their own area effect is the one case vanilla sets that flag for legitimately. Off by default even with the other guards on, because a few area-effect prefabs set the flag on purpose and a PvP arena mod may rely on it - watch the log before switching it on. Requires GuardDamageRpc.");
            GuardGlobalKeys = BindServerConfig("Network Integrity", "GuardGlobalKeys", false, "Restrict which global keys a client may set. Global keys hold world progression and the world modifiers - which bosses are dead, whether building costs resources, the damage rates - and any client can set or clear any of them with one message. The allowed set is worked out from the loaded prefabs, so every boss, offering bowl, trader and vegvisir that legitimately sets a key is covered automatically, modded content included; AllowedClientGlobalKeys adds anything the scan cannot see. Off by default even when EnableRpcGuards is on, because a key wrongly refused here silently stops progression registering - turn it on deliberately, watch the log for refusals, and add what you find to the allowlist. Keys the server sets itself are never filtered, and nothing is filtered until the prefab scan has succeeded.");
            BlockClientGlobalKeyRemoval = BindServerConfig("Network Integrity", "BlockClientGlobalKeyRemoval", true, "Refuse global key REMOVAL from non-admin clients outright, rather than checking it against the allowlist. Nothing in vanilla gameplay removes a global key - only console commands and world setup do - so a client asking to remove one is asking to erase progression or switch off a world modifier. Honours RpcGuardExemptAdmins. Requires GuardGlobalKeys.");
            AllowedClientGlobalKeys = BindServerConfig("Network Integrity", "AllowedClientGlobalKeys", "", "Comma-separated list of extra global keys clients may set, on top of the ones worked out from the loaded prefabs. Matched on the key name only, so an entry covers the valued form too ('activeBosses' also permits 'activeBosses 2'). Empty by default. Use this when the log shows a legitimate key being refused - a mod that sets a key from code rather than from a prefab field is the usual reason. Requires GuardGlobalKeys.");
            RpcGuardExemptAdmins = BindServerConfig("Network Integrity", "RpcGuardExemptAdmins", true, "Whether anyone on the server's adminlist is exempt from the RPC guards. On by default, matching StructureValidationExemptAdmins: admins legitimately teleport players with 'recall', set keys, and clean up objects they do not own, and none of that should require noticing this feature exists. The chat name binding is NOT covered by this exemption - it applies to everyone, because an admin has no reason to speak under another player's name. Turn this off to hold admins to the same rules as everyone else.");
            ReportClientContradictions = BindServerConfig("Network Integrity", "ReportClientContradictions", false, "Correlate what a client declared at join with what the guards later catch it doing. Every player who gets past the join gate is running only mods this server approved, so when a server-authoritative guard refuses something they sent, an approved mod set produced traffic the server does not sanction - and the guard is the half of that which cannot be forged. The report names the player, the guard and the mod list they claimed at join, which is what makes it actionable. It deliberately does NOT decide who lied: a guard trip cannot tell a client that lied about its mods apart from an approved mod that legitimately sends this, and nothing can work that out in general. Where the inference IS tight - the client declared only mods the server itself requires, and the server offers no optional mods - the report says so explicitly. Requires EnableRpcGuards for the RPC guards, and EnableStructureValidation for the structure half.");
            ContradictionThreshold = BindServerConfig("Network Integrity", "ContradictionThreshold", 2, "How many DISTINCT guards one player must trip in a session before ContradictionAction applies. Distinct rather than total on purpose: one player hitting the same guard four hundred times is a single behaviour the guard already stopped, while tripping the teleport, global-key and object-destroy guards once each is a toolkit. Every trip is reported regardless of this number; it only gates the action.", advanced: true, valmin: 1, valmax: 20);
            ContradictionAction = BindServerConfig("Network Integrity", "ContradictionAction", "Log", "What happens to a player who reaches ContradictionThreshold. Separate from RpcGuardAction on purpose, so a server can leave the individual guards on Log - blocking the packet and saying so - while still treating the pattern of several different guards from one player as something to act on. Applied at most once per connection.", new AcceptableValueList<string>("Log", "Kick", "Ban"));
            RpcGuardAction = BindServerConfig("Network Integrity", "RpcGuardAction", "Log", "What happens to a player whose packet a guard refused. The packet is always dropped or corrected and always written to the server log regardless of this setting; this only decides whether the player is also kicked or banned. Defaults to Log so a server can watch the guards for a while before letting them remove anybody - do that first, because a mod doing something unusual shows up here as a refusal.", new AcceptableValueList<string>("Log", "Kick", "Ban"));

            HideWorldSeed = BindServerConfig("World Privacy", "HideWorldSeed", true, "Keep the world seed from players, so nobody can type it into a seed map viewer and see where every biome, boss altar, trader and dungeon is before exploring. The server stops sending the seed name to joining players and to the crossplay server listing, and the printseeds command - which any player can run from chat as /printseeds - is refused. Anyone on the adminlist, and the host of a listen server, still sees the real seed. Limits: the numeric seed the game needs to build terrain still reaches every client, so a modified client could rebuild the map from it; this stops the seed being looked up, not a determined cheater. A change reaches the crossplay listing at the next restart, and players already connected keep what they were sent until they rejoin. On by default.");
            BlockFreeFly = BindServerConfig("World Privacy", "BlockFreeFly", true, "Refuse the freefly command for players. It is vanilla's photo mode camera and not a cheat command, so any player can run it from chat as /freefly, and the camera passes through walls and terrain: into other players' bases, behind cover in PvP, and underground to dungeons and ore. It only shows what is already loaded around the player, because the world loads around the character rather than the camera. Anyone on the adminlist, and the host of a listen server, can still use it. A player already in free fly when this is switched on is dropped out of it. This is enforced on the client, so it stops ordinary players, not a modified client. On by default.");

            EnableAuditLog = BindServerConfig("Audit", "EnableAuditLog", true, "Master switch for the player activity audit, and the only switch it has: the audit records all three of the things below, or it records nothing. When enabled, the server writes three things to BepInEx/config/ValheimEnforcer/Audit, one file per day, deleted once they pass AuditRetentionDays. (1) Items gained and lost, read from the character delta stream the server already receives, so it costs nothing extra - but it inherits that stream's shape: the client coalesces changes over a couple of seconds before sending them, so a timestamp is when the server heard about it rather than when it happened, and it is a NET diff, so picking something up and dropping it again within one window produces no entry at all. It is also the one part that is client-reported. (2) What players take out of and put into chests, ships, carts and graves, read from the container's own world data rather than from any message the client sends, so it catches every route in - taking, storing, Take All, and a modified client writing the item list directly - and cannot be avoided by a client that stays quiet. Items are matched by prefab and quality with stacks summed, so tidying a chest is not reported as a flurry of takes. Graves are containers too, so this also records somebody looting a grave that is not theirs. (3) How much damage each player is dealing, and the spikes. The figure is the PRE-MITIGATION damage the attacking client claimed, before the victim applies armour, resistances and difficulty scaling - the right number for spotting the impossible, the wrong number for comparing builds. Only hits from a player's own character count; damage from their tamed creatures does not. When GuardDamageRpc is also on the damage message is read once and used for both, so running the two together is cheaper than it looks. This records and reports only - it never kicks, bans, confiscates or blocks anything, and it is not a detector. ON by default, which means a server that installs this mod and changes nothing is keeping a log of what its players do on disk. That is the point of the feature and it is why the default is on - an audit you have to have known to switch on beforehand is no use on the day you need it - but it is a decision to make deliberately, and to tell your players about if that is how you run your server. Set this to false to record nothing. Turning it OFF takes effect immediately; turning it back ON takes a server restart, because the container half has to watch every object a client replicates and its hook is only installed at startup.");
            AuditRetentionDays = BindServerConfig("Audit", "AuditRetentionDays", 7, "How many days of history to keep. Older day-files are deleted, one file per pass every five minutes, so a server that has been offline for a month drains its backlog gradually instead of stalling on a single large sweep. Anything an admin has downloaded with enforcer-audit-download is their own copy and is not covered by this.", false, 1, 90);
            AuditFlushIntervalSeconds = BindServerConfig("Audit", "AuditFlushIntervalSeconds", 30, "Seconds between writes of buffered events to disk. Writing happens on a background thread, so this trades how much is held in memory against how much a hard crash could lose - a clean shutdown always flushes first, and a report always reads the buffer as well as the files, so this never affects what a command shows you.", true, 5, 600);
            AuditDamageWindowSeconds = BindServerConfig("Audit", "AuditDamageWindowSeconds", 60, "Length of the rolling window enforcer-audit-damage reports over, in seconds. The default of one minute is long enough to show a sustained rate and short enough that a fight from ten minutes ago is not still in the numbers. Requires EnableAuditLog.", false, 10, 600);
            AuditHighDamageThreshold = BindServerConfig("Audit", "AuditHighDamageThreshold", 200f, "Damage on a SINGLE hit above which an entry is written to the audit log. Deliberately far below MaxAllowedHitDamage: that setting drops packets carrying impossible numbers, while this one only notes hits that are merely suspicious, which is the range a careful cheater actually operates in. Expect legitimate late-game hits to reach this; it is a thing to look at, not an accusation. Requires EnableAuditLog.", true, 1f, 1000000f);
            AuditHighDamagePerWindow = BindServerConfig("Audit", "AuditHighDamagePerWindow", 5000f, "Total damage across one window above which an entry is written, for the case that matters more than any single hit: a stream of individually plausible hits arriving far faster than a player can swing. At most one entry per player per window either way, so a long boss fight cannot flood the log. Requires EnableAuditLog.", true, 1f, 10000000f);
            AuditContainerTrackingLimit = BindServerConfig("Audit", "AuditContainerTrackingLimit", 5000, "How many containers the server remembers the previous contents of at once, so it can tell what changed. Beyond this the least recently touched are forgotten; a forgotten container is not lost from the audit, but the first change after it is forgotten re-establishes a baseline instead of being recorded. Raise it on a server with a very large number of chests in active use. Requires EnableAuditLog.", true, 64, 200000);
            AuditMaxDownloadDays = BindServerConfig("Audit", "AuditMaxDownloadDays", 7, "Largest number of days one enforcer-audit-download request may ask for. A request for more is clamped to this rather than refused, so an admin asking for everything gets everything there is.", true, 1, 90);
            // The writer is otherwise started from the ZNet.Start patch, which has already run by the time an
            // admin switches this on from a client. Without this hook the audit would record into a buffer
            // nothing ever flushed until the next server restart.
            EnableAuditLog.SettingChanged += (sender, eventArgs) => {
                if (ZNet.instance == null || !ZNet.instance.IsServer()) { return; }
                if (EnableAuditLog.Value) {
                    modules.audit.AuditLog.Initialize();
                } else {
                    modules.audit.AuditLog.Shutdown();
                }
            };

            AuditExemptAdmins = BindServerConfig("Audit", "AuditExemptAdmins", false, "Whether anyone on the server's adminlist is left out of the audit. OFF by default, unlike every other admin exemption in this mod - and the difference is deliberate. The other exemptions exist because those features punish, and an admin using devcommands should not be kicked for it. This feature only records, so exempting admins buys nothing and puts a blind spot in exactly the accounts that can do the most damage and are the most worth impersonating. Turn it on only if you have a specific reason to stop recording your own staff.");

            // Local rather than synced: a webhook URL is a secret and must not be sent to clients.
            DiscordWebhookUrl = BindLocalConfig("Discord", "WebhookUrl", "", "Discord webhook URL the server posts notifications to. This is a server-only secret and is never synced to clients. Leave empty to disable. Note: player names are sent to Discord when enabled. Every category except chat falls back to this URL unless it has one of its own, so a server that wants all its notifications in one channel only needs this setting.");
            DiscordWebhookUrlPlayerActivity = BindLocalConfig("Discord", "WebhookUrlPlayerActivity", "", "Webhook URL for player joins and leaves. Leave empty to use WebhookUrl. Set this to keep routine join/leave traffic out of the channel you actually watch - it is by far the noisiest category on a busy server.");
            DiscordWebhookUrlServerStatus = BindLocalConfig("Discord", "WebhookUrlServerStatus", "", "Webhook URL for server startup, shutdown and world-save messages. Leave empty to use WebhookUrl.");
            DiscordWebhookUrlModeration = BindLocalConfig("Discord", "WebhookUrlModeration", "", "Webhook URL for cheat bans and character-limit rejections. Leave empty to use WebhookUrl. This is the one worth pointing at a private moderator channel: the messages name the account behind a ban.");
            DiscordWebhookUrlModMismatch = BindLocalConfig("Discord", "WebhookUrlModMismatch", "", "Webhook URL for connections refused over a mod mismatch. Leave empty to use WebhookUrl. Often worth a support channel of its own, since the message lists exactly which mods the player needs to fix.");
            DiscordWebhookUrlChat = BindLocalConfig("Discord", "WebhookUrlChat", "", "Webhook URL for in-game chat. Chat never falls back to WebhookUrl and is not posted if this is the same webhook as any of the others, so it needs a webhook of its own. Nothing is posted until RelayChatToDiscord or RelayModChat is turned on as well.");
            RelayChatToDiscord = BindServerConfig("Discord", "RelayChatToDiscord", ChatRelay.Off, "Which in-game chat is posted to the Discord webhook in WebhookUrlChat. 'Shout' posts shouts, 'ShoutAndSay' also posts normal chat, which in the game only players nearby can read. Whispers and map pings are never posted. Synced, unlike the webhook URLs, because each player's game sends the server its own lines.", new AcceptableValueList<string>(ChatRelay.Off, ChatRelay.Shout, ChatRelay.ShoutAndSay));
            RelayModChat = BindLocalConfig("Discord", "RelayModChat", false, "Also post chat that other mods hand to Enforcer, such as the Global channel of Clans, to the webhook in WebhookUrlChat. Works with RelayChatToDiscord on or off.");
            DiscordServerLabel = BindLocalConfig("Discord", "ServerLabel", "", "Name for this server in notification messages, available to templates as the {server} placeholder. Empty by default, and no built-in template uses it - set it only if several servers post into the same channel and you need to tell them apart. Deliberately a setting rather than the server's advertised name, so it also works on a player-hosted world.");
            DiscordProxyUrl = BindLocalConfig("Discord", "ProxyUrl", "", "HTTP proxy every webhook post is sent through, for a server whose network blocks Discord. Leave empty to connect directly. Written as http://host:port, or http://user:password@host:port for a proxy that needs a login - percent-encode any ':' or '@' inside the user name or password. SOCKS proxies are not supported, but most proxy clients offer an HTTP port alongside their SOCKS one. The connection to Discord stays encrypted through the proxy, so it sees only that the server is talking to discord.com - never the webhook URL or the messages. If this is set but unusable, nothing is posted rather than falling back to a direct connection. Server only and never synced, like the webhook URLs.");
            DiscordNotifyServerStartup = BindLocalConfig("Discord", "NotifyServerStartup", true, "Post a message when the server comes online.");
            DiscordNotifyServerShutdown = BindLocalConfig("Discord", "NotifyServerShutdown", true, "Post a message when the server shuts down.");
            DiscordNotifyWorldSaved = BindLocalConfig("Discord", "NotifyWorldSaved", false, "Post a message every time the world is saved, covering both the periodic autosave and a manual 'save' from the console. Off by default because the autosave fires roughly every twenty minutes, all day, whether or not anyone is playing - on most servers that buries everything else in the channel. Worth turning on temporarily when you are chasing a save problem, or permanently if it has its own channel via WebhookUrlServerStatus.");
            DiscordNotifyPlayerJoined = BindLocalConfig("Discord", "NotifyPlayerJoined", true, "Post a message when a player joins.");
            DiscordNotifyPlayerLeft = BindLocalConfig("Discord", "NotifyPlayerLeft", true, "Post a message when a player leaves, including whether their saved data is up to date.");
            DiscordNotifyWrongMods = BindLocalConfig("Discord", "NotifyWrongMods", true, "Post a message when a player is rejected for a mod mismatch, listing the offending mods.");
            DiscordNotifyCheaterBanned = BindLocalConfig("Discord", "NotifyCheaterBanned", true, "Post a message when a player is banned for cheat usage, including the detected cheat(s).");
            DiscordNotifyCharacterRejected = BindLocalConfig("Discord", "NotifyCharacterRejected", true, "Post a message when a connection is refused by EnforceCharacterLimit, naming the character that was turned away.");
            DiscordNotifyItemOrigin = BindLocalConfig("Discord", "NotifyItemOrigin", true, "Post a message when a player gains equipment that has no crafter, or one no player here has ever reported. Inert unless DetectItemOrigins is on. One post per player per minute at most, however many items were involved - a cheat tool hands over a whole loadout at once, and a message per item would walk the webhook straight into Discord's rate limiter.");
            DiscordNotifyCheatSuspected = BindLocalConfig("Discord", "NotifyCheatSuspected", true, "Post to the moderation channel when a client shows signs of anti-cheat tampering: a patched or detached cheat detector, a scan that stopped, or reports that never arrived. Medium confidence - nobody is kicked or banned for these alone. Inert unless DetectAntiCheatTampering or CheatScanHeartbeat is on.");
            DiscordNotifyClientContradiction = BindLocalConfig("Discord", "NotifyClientContradiction", true, "Post to the moderation channel when a connected player trips a server-side guard, naming what they declared at join. Inert unless ReportClientContradictions is on. One post per player per guard - a repeat of the same guard is not posted again, so a player hammering one of them cannot walk the webhook into Discord's rate limiter.");
            DiscordNotifyStructureFlagged = BindLocalConfig("Discord", "NotifyStructureFlagged", true, "Post a message when structure validation catches a player placing something no legitimate client can place, naming the prefab and where it landed. Inert unless EnableStructureValidation is on. One post per player per minute at most, however many objects were involved - a cheat tool drops a whole village at once, and a message per piece would walk the webhook straight into Discord's rate limiter.");
        }

        // routine: set for the recurring background baseline write driven by CharacterDeltaTracker, which happens
        // often enough that logging every one at info level would drown the log. Notable saves (join, logout,
        // death, an incoming character from a client) leave it false and stay visible without debug logging -
        // the line is written by whichever thread writes the file, when it has.
        //
        // Threading: the main thread takes a copy of the character (CharacterSnapshot) and queues it, and that is
        // all. Turning it into YAML and writing the file happen on the CharacterStore worker, which publishes by
        // rename as this always did, writes saves of the same character that reach it together once (the latest
        // wins), and orders the write against everything else queued for that character. The caller keeps its
        // object and may change it again the moment this returns. Nothing can read a stale file because of it:
        // LoadCharacterFromSave and a login wait for that character's pending write first, and ZNet.Shutdown and
        // Application.quitting land every pending write before the session or the process ends - see the flush
        // rules on CharacterStore.
        //
        // What still happens on the main thread: the in-world registry in InternalStorageMode, which is a ZDO; and
        // the whole write, the old way, when BackgroundCharacterWrites is off or the copy has failed its self-test.
        internal static void WritePlayerCharacterToSave(string id, DataObjects.Character character, bool routine = false) {
            // The id and the character name are both used as path segments below. On the server they arrive from
            // a client (the account id from the socket, the name from the peer-info package), so a
            // traversal-shaped one must never reach Path.Combine. Refuse rather than throw - a bad save is
            // dropped, the server keeps running.
            if (character == null || !modules.character.PeerIdentity.IsSafeToken(id) || !modules.character.PeerIdentity.IsSafeToken(character.Name)) {
                Logger.LogWarning($"Refusing to write a character save under an unsafe account id or name ('{id}' / '{character?.Name}').");
                return;
            }
            if (ValConfig.InternalStorageMode.Value) {
                if (routine) { Logger.LogDebug("Saving character with internal storage mode."); } else { Logger.LogInfo("Saving character with internal storage mode."); }
                InternalDataStore.SaveAccountCharacter(character);
            }
            // Double write the data so that if the storage mode is switched the data will still be present.
            if (BackgroundCharacterWrites == null || BackgroundCharacterWrites.Value) {
                // Timed because it is the one part of a save left on the frame. It should not come near the
                // threshold; if it does, a character has grown large enough to be worth knowing about.
                StallWatch snapshotTimer = StallWatch.Start("Character save (snapshot)");
                DataObjects.Character copy;
                try {
                    copy = CharacterSnapshot.TryCopy(character);
                } finally {
                    snapshotTimer.Stop();
                }
                if (copy != null) {
                    modules.character.CharacterStore.SubmitSnapshot(id, copy, routine);
                    return;
                }
            }
            WritePlayerCharacterNow(id, character, routine);
        }

        // The synchronous write, on the calling thread: BackgroundCharacterWrites is off, or the snapshot copy
        // failed its self-test this session.
        private static void WritePlayerCharacterNow(string id, DataObjects.Character character, bool routine) {
            // Anything still queued for this character has to land first, or the worker would write it after this
            // and it would win. Only ever true here when the setting was switched off mid-session.
            if (modules.character.CharacterStore.HasUnwrittenChanges(id, character.Name)) {
                modules.character.CharacterStore.FlushCharacter(id, character.Name, LoginFlushBound);
            }
            Directory.CreateDirectory(Path.Combine(Paths.ConfigPath, ValheimEnforcer, CharacterFolder));
            string accountDir = Path.Combine(Paths.ConfigPath, ValheimEnforcer, CharacterFolder, id);
            // A folder that is about to exist for the first time is a new account, which the remembered folder
            // listing in CharacterSaves does not know about yet.
            if (!Directory.Exists(accountDir)) { modules.character.CharacterSaves.InvalidateFolderListing(); }
            var saveDir = Directory.CreateDirectory(accountDir);
            string path = Path.Combine(saveDir.FullName, $"{character.Name}.yaml");
            if (routine) { Logger.LogDebug($"Writing to {path}"); } else { Logger.LogInfo($"Writing to {path}"); }
            // Serializing the whole character and writing it here is on the main thread, and a large save (the
            // confiscated list can run to hundreds of entries) makes that long enough to see. Timed so it shows
            // up as itself rather than as an unexplained hitch.
            StallWatch timer = StallWatch.Start("Character save (serialize + write)");
            try {
                // Through CharacterYaml rather than Serialize + WriteAllText: the same document for a fraction of
                // the allocation, and published by rename so a crash mid-write cannot leave half a save behind.
                CharacterYaml.WriteFile(path, character);
            } catch (Exception e) {
                Logger.LogWarning($"Failed to write character data to disk at {path}: {e.Message}");
            } finally {
                timer.Stop();
            }
            // Written around the store, so a copy it still holds would be written back over this on its next
            // change. The background path needs none of this: there the write IS the store's.
            modules.character.CharacterStore.Invalidate(id, character.Name);
        }

        internal static DataObjects.Character LoadCharacterFromSave(string id, string name) {
            if (!modules.character.PeerIdentity.IsSafeToken(id) || !modules.character.PeerIdentity.IsSafeToken(name)) {
                Logger.LogWarning($"Refusing to load a character save for an unsafe account id or name ('{id}' / '{name}').");
                return null;
            }
            if (ValConfig.InternalStorageMode.Value) {
                Logger.LogInfo("Loading character from internal storage system.");
                // Timed for the same reason as the write side, and this branch is the heavier of the two: the
                // registry holds one YAML document per ACCOUNT, so this inflates every character on it to
                // return one of them.
                StallWatch internalTimer = StallWatch.Start("Character load (internal storage)");
                DataObjects.Character savedChar;
                try {
                    savedChar = InternalDataStore.GetAccountCharacter(id, name);
                } finally {
                    internalTimer.Stop();
                }
                if (savedChar == null) {
                    Logger.LogDebug($"No character file found for player with {id}-{name} is this character new?");
                }
                return savedChar;
            }

            // The store may be holding a change for this character that has not reached the file yet - for about
            // a second normally, and for up to CharacterWriteIntervalSeconds when that is set - including a save
            // this machine queued itself through WritePlayerCharacterToSave. Everything that comes through here
            // is about to act on what the file says (a join on a host, an admin command, the death observer), so
            // ask for that write first. Costs a dictionary probe when nothing is outstanding.
            if (modules.character.CharacterStore.HasUnwrittenChanges(id, name)) {
                modules.character.CharacterStore.FlushCharacter(id, name, LoginFlushBound);
            }

            var charFile = Path.Combine(Paths.ConfigPath, ValheimEnforcer, CharacterFolder, id, $"{name}.yaml");
            if (!File.Exists(charFile)) {
                Logger.LogDebug($"No character file found for player with {id}-{name} is this character new?");
                return null;
            }
            // Reading the file and inflating the whole character is synchronous and on the main thread for
            // every caller of this (join validation, the death observer, the admin commands), and a large save
            // - hundreds of confiscated items, a full progression record - makes it long enough to see. Timed
            // like WritePlayerCharacterToSave so it shows up as itself rather than as an unexplained hitch;
            // the load side used to be the untimed half, which is why the cost of the old disconnect-path
            // read never appeared in a log.
            StallWatch timer = StallWatch.Start("Character load (read + deserialize)");
            try {
                var chartext = File.ReadAllText(charFile);
                return DataObjects.yamldeserializer.Deserialize<DataObjects.Character>(chartext);
            } finally {
                timer.Stop();
            }
        }

        public static string GetSecondaryConfigDirectoryPath() {
            string patchesFolderPath = Path.Combine(Paths.ConfigPath, ValheimEnforcer);
            if (!Directory.Exists(patchesFolderPath)) {
                Directory.CreateDirectory(patchesFolderPath);
            }
            
            return patchesFolderPath;
        }

        /// <summary>
        /// Creates any of these config files that is not already there, and watches all of them for edits.
        ///
        /// "Is it already there?" is File.Exists and nothing else. It used to be a case-sensitive ordinal
        /// comparison of full path strings against a Directory.GetFiles listing, which asks a case-insensitive
        /// file system a case-sensitive question: a file whose name on disk differed from the expected spelling
        /// by so much as a letter's case was reported absent, and the create callback - which opens a truncating
        /// writer - then emptied the very file the check had just failed to recognise. For Mods.yaml that meant
        /// an admin's mod lists were deleted at startup, silently, by the code meant to create the file for them.
        ///
        /// The same mismatch also registered a file twice with the watcher, once under each spelling, so every
        /// edit was parsed and applied twice.
        /// </summary>
        internal void LoadYamlConfigs(Dictionary<string, Action<string>> configFilesToFind) {
            ValConfig.GetSecondaryConfigDirectoryPath(); // called for its side effect: it creates the directory

            foreach (KeyValuePair<string, Action<string>> cfg in configFilesToFind) {
                if (File.Exists(cfg.Key)) {
                    Logger.LogDebug($"Found config: {cfg.Key}");
                } else {
                    cfg.Value(cfg.Key);
                }
                Logger.LogDebug($"Setting filewatcher for {Path.GetFileName(cfg.Key)}");
                SetupFileWatcher(cfg.Key);
            }
        }

        private void SetupFileWatcher(string fullPath) {
            ConfigFileWatcher.Register(fullPath, UpdateConfigFileOnChange);
        }

        private static void UpdateConfigFileOnChange(string filepath) {
            if (SynchronizationManager.Instance.PlayerIsAdmin == false) {
                Logger.LogInfo("Player is not an admin, and not allowed to change local configuration. Ignoring.");
                return;
            }
            if (File.Exists(filepath) == false) { return; }

            string filetext = File.ReadAllText(filepath);
            var fileInfo = new FileInfo(filepath);
            Logger.LogDebug($"Filewatch changes from: ({fileInfo.Name}) {fileInfo.FullName}");
            switch (fileInfo.Name) {
                case ModsFileName:
                    Logger.LogDebug("Triggering Mod Settings update.");
                    ModManager.UpdateModSettingConfigs(filetext);
                    // An admin may have just added or repinned a thunderstorePackage.
                    if (ZNet.instance != null && ZNet.instance.IsServer()) {
                        modules.mods.ThunderstoreResolver.StartOver("Mods.yaml changed");
                    }
                    break;
                case KnownCheatersFileName:
                    Logger.LogDebug("Triggering KnownCheaters list update.");
                    KnownCheaterTracker.LoadFromText(filetext);
                    break;
                case NotificationsFileName:
                    Logger.LogDebug("Triggering notification template update.");
                    // Deliberately not persisting the filled-in defaults here, unlike the startup path: an admin
                    // mid-edit would get their file rewritten under them one poll after every save.
                    NotificationTemplates.LoadFromText(filetext);
                    break;
                case modules.character.StarterLoadouts.FileName:
                    Logger.LogDebug("Triggering starter loadout update.");
                    modules.character.StarterLoadouts.LoadFromText(filetext);
                    break;
            }
        }

        /// <summary>
        /// Writes a starter Mods.yaml the first time.
        ///
        /// The File.Exists guard is the one that matters most of the four. This method runs from the ValConfig
        /// constructor, long before ModManager has read anything, so GetDefaultConfig() here serializes a null
        /// ModSettings - an empty list under every heading. Reaching this with the file already present replaced
        /// an admin's whole mod policy with blanks, and the only survivor was requiredMods, because that one is
        /// rebuilt from the loaded plugins a moment later. That is exactly the "my optional and admin-only lists
        /// were cleared by a restart" report.
        /// </summary>
        private static void CreateModsFile(string filepath) {
            if (File.Exists(filepath)) {
                Logger.LogWarning($"Not recreating {Path.GetFileName(filepath)}: it is already there. Leaving it untouched.");
                return;
            }
            Logger.LogDebug("Mods config missing, recreating.");
            using (StreamWriter writetext = new StreamWriter(filepath)) {
                // Shared with the header restore in ModManager.PersistModSettings, so a file that is recreated
                // and one that is rewritten carry the same guide. It survives rewrites now that comments do.
                writetext.WriteLine(string.Join(Environment.NewLine, ModManager.ModsFileHeaderLines));
                writetext.WriteLine();
                writetext.WriteLine(ModManager.GetDefaultConfig());
            }
        }

        private static void CreateNotificationsFile(string filepath) {
            if (File.Exists(filepath)) { return; } // never overwrite an admin's edited templates
            Logger.LogDebug("Notification templates file missing, recreating.");
            // The embedded copy verbatim - banner and templates together, exactly as it sits in the repo. Not
            // reserialized from the parsed object: the file is hand-authored JSON inside YAML, and a round trip
            // through the serializer would reflow it into something less pleasant to read than what was written.
            File.WriteAllText(filepath, NotificationTemplates.GetDefaultConfig());
        }

        /// <summary>
        /// Writes an example Loadouts.yaml the first time.
        ///
        /// Guarded with File.Exists even though the caller is only supposed to call this when the file is
        /// missing. LoadYamlConfigs answers that question correctly now, but every one of these create methods
        /// opens a truncating writer, so the cost of a caller ever being wrong is an admin's file emptied. The
        /// guard is one line; being the second place that has to be right is not worth the saving.
        /// </summary>
        private static void CreateLoadoutsFile(string filepath) {
            if (File.Exists(filepath)) { return; }
            Logger.LogDebug("Loadouts file missing, creating an example.");
            using (StreamWriter writer = new StreamWriter(filepath)) {
                writer.Write(@"#################################################
# Starter loadouts
#
# A kit handed to a character joining this server for the FIRST time. Set
# EnableStarterLoadouts to true and point DefaultStarterLoadout at one of the
# names below.
#
# The kit is granted AFTER the new-character rules have stripped whatever the
# character arrived carrying, so nothing here needs listing in
# NewCharacterStartingItems as well.
#
# items       prefabName is the name in the game's object database, the same
#             spelling NewCharacterStartingItems takes. quality is the upgrade
#             level (1 = unupgraded). equipped is ignored for anything that
#             cannot be worn or held.
# skills      only ever RAISES a level, never lowers one.
# known*      only used when SyncKnownItems is on, which is what gives the
#             server somewhere to record them. Materials are usually what you
#             want: the game works most recipes out from the materials and
#             crafting stations a character knows.
# spawn       only used when SyncSpawnPoint is on. Leave haveSpawnPoint false
#             to use the world's own start location.
#
# This file is re-read while the server is running.
#################################################
loadouts: {}

# Remove the {} above and uncomment this to start from an example:
#
#loadouts:
#  starter:
#    description: A hood, a cloak and something to eat
#    items:
#      - prefabName: HelmetLeather
#        quality: 1
#        equipped: true
#      - prefabName: CapeDeerHide
#        quality: 1
#        equipped: true
#      - prefabName: CookedMeat
#        stack: 5
#    skills:
#      Run: 10
#      Swim: 10
#    knownMaterials:
#      - $item_wood
#      - $item_stone
#    haveSpawnPoint: false
");
            }
        }

        private static void CreateKnownCheatersFile(string filepath) {
            if (File.Exists(filepath)) { return; } // never overwrite a ban list that is already there
            Logger.LogDebug("KnownCheaters file missing, recreating.");
            // Seeded with the embedded internal list by KnownCheaterTracker.Initialize(), which
            // runs immediately after this and rewrites the file with the merged entries.
            using (StreamWriter writetext = new StreamWriter(filepath)) {
                String header = @"#################################################
# Valheim Enforcer - Known Cheaters (server side)
# Auto-populated when cheaters are banned. Entries: { id, reason }
#################################################
";
                writetext.WriteLine(header);
            }
        }

        /// <summary>
        /// Server side, once per connect: hand the joining player the character we hold for them, or tell them
        /// plainly that we hold none.
        ///
        /// This is also where the server records its own verdict for FirstSaveEnforcement. It has to be here:
        /// this is the moment the server does the lookup itself, against the peer that is connecting, before
        /// that peer has said anything. Deciding "is this character new" any later means deciding it from data
        /// the client supplied, which a modified client chooses.
        /// </summary>
        internal static ZPackage SendSavedCharacter(ZNetPeer peer) {
            // The account, not the endpoint. On a PlayFab (crossplay) socket GetEndPointString is
            // "playfab/<entity id>", which matches no save the client ever filed.
            string id = modules.character.PeerIdentity.AccountFor(peer);
            Logger.LogInfo($"Sending saved character data to player {peer.m_playerName} with ID: {id}");

            // The id a save was filed under is not always spelled the way the socket spells it (see
            // PlatformIds), so resolve before concluding anything. Getting this wrong used to mean "we sent you
            // nothing" - now it would mean "you are new here", and a new character gets stripped, so a lookup
            // that cannot answer must never be read as an answer.
            bool resolved = modules.character.CharacterSaves.TryResolveSave(
                id, peer.m_playerName, out string saveId, out string saveName, out bool lookupFailed);
            if (lookupFailed) {
                Logger.LogWarning($"Could not read the character store while {peer.m_playerName} ({id}) was connecting. Treating them as a returning player so nothing is confiscated on a store error.");
                modules.character.FirstSaveEnforcement.ClearForPeer(peer);
                return CharacterPayload("", CharPayloadNone);
            }
            if (!resolved) {
                Logger.LogInfo($"No stored character named '{peer.m_playerName}' for account {id}; this is a new character on this server.");
                modules.character.FirstSaveEnforcement.MarkNoSaveOnConnect(peer, id, peer.m_playerName);
                return CharacterPayload("", CharPayloadNone);
            }
            // This peer connected WITH a stored character: arm the returning-character reconciliation, so the
            // first full save it uploads this session is validated against that stored character server-side
            // rather than trusted. Keyed by peer uid from the server's own lookup, exactly like the no-save case.
            //
            // Unless an admin has asked for a catch-up: the stored copy is known to be stale (the server ran
            // without this mod for a while), so nothing is armed and the first save simply replaces it.
            //
            // Or has switched enforcement off altogether, which wants the very same join: nothing reconciled,
            // the character adopted as its client holds it. The stored copy is current in that case rather than
            // stale, but there is nothing to be done with it either way, so the same answer serves both.
            string payloadKind = CharPayloadCharacter;
            if (modules.character.FirstSaveEnforcement.CatchUpEnabled) {
                modules.character.FirstSaveEnforcement.MarkCatchUpOnConnect(peer, saveId, saveName);
                payloadKind = CharPayloadCatchUp;
                Logger.LogWarning($"CatchupOverwriteOnJoin is on: {saveName} ({saveId}) will be adopted exactly as their client holds it, replacing the stored save. Turn it off once everyone has rejoined.");
            } else if (!modules.character.CharacterEnforcement.Enabled) {
                modules.character.FirstSaveEnforcement.MarkCatchUpOnConnect(peer, saveId, saveName);
                payloadKind = CharPayloadCatchUp;
                Logger.LogInfo($"EnableCharacterEnforcement is off: {saveName} ({saveId}) is taken exactly as their client holds it.");
            } else {
                modules.character.FirstSaveEnforcement.MarkHasSaveOnConnect(peer, saveId, saveName);
            }

            if (ValConfig.InternalStorageMode.Value) {
                Logger.LogInfo("Using internal storage mode to send character data.");
                DataObjects.Character chara = InternalDataStore.GetAccountCharacter(saveId, saveName);
                if (chara == null) {
                    // The registry listed it a moment ago and now cannot produce it. That is a store problem,
                    // not a new character, so say "none" without arming the first-save enforcement.
                    Logger.LogWarning($"Internal storage listed a character '{saveName}' for {saveId} but could not load it; sending no character data.");
                    return CharacterPayload("", CharPayloadNone);
                }
                return SendCharacterToClientAsZpackage(chara, payloadKind);
            }

            // Disk mode. The file is the authority: the async store holds parsed objects for the characters
            // being played and no serialized copy, so a login reads the file. The one way the file can trail
            // the store is a change the worker has applied but not yet written - a save or delta inside the
            // last second or so - and a login that close behind a save is a fast rejoin, whose previous
            // session's last save is exactly what must be sent. So wait for that write, bounded: a burst of
            // other players' saves must not hold a connection handshake for long.
            var charFile = Path.Combine(Paths.ConfigPath, ValheimEnforcer, CharacterFolder, $"{saveId}");
            string fullpath = Path.Combine(charFile, $"{saveName}.yaml");
            if (modules.character.CharacterStore.HasUnwrittenChanges(saveId, saveName)) {
                StallWatch wait = StallWatch.Start("Character login (waiting for a pending save write)");
                try {
                    // This character's write only, not the whole queue: see HasUnwrittenChanges.
                    if (!modules.character.CharacterStore.FlushCharacter(saveId, saveName, LoginFlushBound, pollMs: 5)) {
                        Logger.LogWarning($"A save was still being written when {saveName} ({saveId}) connected; the character sent to them may be one update behind.");
                    }
                } finally {
                    wait.Stop();
                }
            }

            if (!File.Exists(fullpath)) {
                // TryResolveSave said the save was there, so this is a race with a delete rather than a new
                // character. Do not arm first-save enforcement on it.
                Logger.LogWarning($"path: {fullpath} vanished between lookup and read, no character data will be sent.");
                return CharacterPayload("", CharPayloadNone);
            }
            // The whole file as one string is unavoidable here - it becomes the payload - but this runs once
            // per connect rather than on the save path, and the stripping below (see SendCharacterToClientAsZpackage)
            // costs a parse + re-serialize that is accepted for the same reason.
            string filecontents = File.ReadAllText(fullpath);
            DateTime diskMtime = File.GetLastWriteTimeUtc(fullpath);
            // Tell the store what is on disk, so a copy it parsed before an offline edit is re-read rather than
            // written back over the edit. Never replaces a copy with an unwritten change.
            modules.character.CharacterStore.Seed(saveId, saveName, diskMtime);
            return CharacterPayload(StripServerOwnedFromYaml(filecontents), payloadKind);
        }

        // Coarse DoS guards on inbound client payloads. None of these are tight - they exist so a single
        // packet cannot exhaust memory or stall the main thread, not to constrain a legitimate one. A full
        // character save with a large modded inventory is generously bounded; a delta is small by design.
        // How long a connect may wait for the character store to finish a write already in flight, so the
        // save sent to a fast rejoin is the one their previous session ended on. See SendSavedCharacter.
        internal static readonly TimeSpan LoginFlushBound = TimeSpan.FromMilliseconds(750);

        internal const int MaxCharacterPayloadBytes = 8 * 1024 * 1024;
        // A minimap blob is 8.4 MB of mostly-identical bytes before compression and vanilla always stores it
        // compressed, so a real one is tens of kilobytes to a megabyte. 4 MB is far above anything an honest
        // client sends and far below what would hurt to receive.
        internal const int MaxMapPayloadBytes = 4 * 1024 * 1024;
        // A map request is an empty package; nothing legitimate in one is large.
        internal const int MaxMapRequestBytes = 1024;
        internal const int MaxCheatReportBytes = 64 * 1024;
        // Parsed before the password and the ban list are checked, so this is the one ceiling here that is
        // about a stranger rather than a player. A client's declaration runs to roughly 240 bytes a mod with
        // its hash, so half a megabyte is two thousand mods - several times the largest pack anybody ships -
        // while being a quarter of what a connecting peer could previously make the main thread parse.
        internal const int MaxModListBytes = 512 * 1024;
        // The same ceiling expressed as a count, applied once the list is an object.
        internal const int MaxDeclaredModEntries = 4096;
        internal const int MaxCommandArgs = 32;
        // An audit request names a player and two dates; nothing legitimate in one is large. The download
        // ceiling doubles as the decompression bound on the receiving client.
        internal const int MaxAuditRequestBytes = 4 * 1024;
        internal const int MaxAuditDownloadBytes = 16 * 1024 * 1024;

        /// <summary>True when a received package is within a size limit; logs and returns false when it is not.</summary>
        internal static bool WithinLimit(ZPackage package, int limitBytes, long sender, string what) {
            int size = package?.Size() ?? 0;
            if (size > limitBytes) {
                Logger.LogWarning($"Dropping an oversize {what} from {sender}: {size} bytes exceeds the {limitBytes} byte limit.");
                return false;
            }
            return true;
        }

        /// <summary>MaxDeltaUpdateKB in bytes. Synced, so the client reads the server's value; a client talking
        /// to an older server gets the local default, which is the limit that server enforces.</summary>
        internal static int MaxDeltaBytes => (MaxDeltaUpdateKB?.Value ?? 1024) * 1024;

        /// <summary>
        /// Custom-data values larger than this are kept out of deltas (CharacterDeltaTracker) and named in the
        /// server log on full saves. Capped rather than scaled with the limit, so raising the limit to let a
        /// rare large delta through does not put a mod's constantly rewritten state back on every one.
        /// </summary>
        internal static int LargeCustomDataBytes => Math.Min(MaxDeltaBytes / 2, 256 * 1024);

        // The client has already moved its baseline by the time an oversize delta arrives, so dropping one
        // loses whatever else it carried until the next full save. Asking for that full save now is the repair.
        private static bool DeltaWithinLimit(ZPackage package, long sender) {
            int size = package?.Size() ?? 0;
            int limit = MaxDeltaBytes;
            if (size <= limit) { return true; }
            if (modules.character.PeerIdentity.TryResolve(sender, out string account, out string name)) {
                Logger.LogWarning($"Dropping an oversize delta update from {name} ({account}): {size} bytes exceeds MaxDeltaUpdateKB ({limit / 1024} KB); asking for a full save instead.");
                RequestFullSyncForDrift(sender, account, name);
            } else {
                Logger.LogWarning($"Dropping an oversize delta update from {sender}: {size} bytes exceeds MaxDeltaUpdateKB ({limit / 1024} KB), and the connection has no character yet.");
            }
            return false;
        }

        // What a VENFORCE_MAP payload means, on the same reasoning - and with the same tag-goes-last layout -
        // as the character payload above: "the server holds no map for you" has to be expressible, or a client
        // cannot tell it apart from an answer that has not arrived and will keep asking.
        internal const string MapPayloadMap = "MAP";
        internal const string MapPayloadNone = "NONE";

        internal static ZPackage MapPayload(byte[] blob, string hash, string kind) {
            ZPackage package = new ZPackage();
            package.Write(blob ?? new byte[0]);
            package.Write(hash ?? "");
            package.Write(kind);
            return package;
        }

        // What a VENFORCE_RECOVERY payload is asking for. Tag last, same as every other payload here.
        internal const string RecoveryPayloadBlob = "BLOB";   // server -> client: hold this
        internal const string RecoveryPayloadWant = "WANT";   // server -> client: hand back what you hold

        internal static ZPackage RecoveryPayload(byte[] blob, string kind) {
            ZPackage package = new ZPackage();
            package.Write(blob ?? new byte[0]);
            package.Write(kind);
            return package;
        }

        internal static ZPackage RecoveryOfferPayload(byte[] blob) {
            ZPackage package = new ZPackage();
            package.Write(blob ?? new byte[0]);
            return package;
        }

        /// <summary>
        /// The server either handing this client a sealed snapshot to keep, or asking for the one it holds.
        ///
        /// Neither branch is a decision this client is making. It cannot read what it stores, and handing one
        /// back is not the same as it being used - the server verifies it and compares it against what it
        /// holds before anything happens.
        /// </summary>
        public static IEnumerator OnClientReceiveRecovery(long sender, ZPackage package) {
            if (!FromServer(sender)) {
                Logger.LogWarning($"Ignoring a recovery message from {sender}, which is not the server.");
                yield break;
            }
            if (!WithinLimit(package, modules.recovery.RecoveryManager.MaxRecoveryPayloadBytes, sender, "recovery snapshot")) { yield break; }

            byte[] blob;
            string kind;
            try {
                blob = package.ReadByteArray();
                kind = package.GetPos() < package.Size() ? package.ReadString() : RecoveryPayloadBlob;
            } catch (Exception e) {
                Logger.LogWarning($"Could not read a recovery message from the server: {e.Message}");
                yield break;
            }

            if (kind == RecoveryPayloadWant) {
                modules.recovery.RecoveryManager.Offer();
                yield break;
            }
            modules.recovery.RecoveryManager.Store(blob);
            yield break;
        }

        /// <summary>A client handing a snapshot back. Size, then identity, then content - the last two in
        /// RecoveryManager.OnOffer, which is also where the decision not to act on an unverified header is
        /// made explicit.</summary>
        public static IEnumerator OnServerReceiveRecoveryOffer(long sender, ZPackage package) {
            if (ZNet.instance == null || ZNet.instance.IsServer() == false) { yield break; }
            if (!WithinLimit(package, modules.recovery.RecoveryManager.MaxRecoveryPayloadBytes, sender, "recovery snapshot")) { yield break; }
            byte[] blob;
            try {
                blob = package.ReadByteArray();
            } catch (Exception e) {
                Logger.LogWarning($"Could not read a recovery snapshot offered by {sender}: {e.Message}");
                yield break;
            }
            modules.recovery.RecoveryManager.OnOffer(sender, blob);
            yield break;
        }

        /// <summary>
        /// A client uploading its map. Size, then identity, then content - and the identity is the server's
        /// own, never the payload's: the blob is written to a path built from the account id and character
        /// name, so a client that could name those could write a file wherever it liked.
        /// </summary>
        public static IEnumerator OnServerReceiveMap(long sender, ZPackage package) {
            if (ZNet.instance == null || ZNet.instance.IsServer() == false) { yield break; }
            if (!WithinLimit(package, MaxMapPayloadBytes, sender, "map")) { yield break; }

            byte[] blob;
            string hash;
            try {
                blob = package.ReadByteArray();
                hash = package.GetPos() < package.Size() ? package.ReadString() : null;
            } catch (Exception e) {
                Logger.LogWarning($"Could not read a map upload from {sender}: {e.Message}");
                yield break;
            }
            if (blob == null || blob.Length == 0) { yield break; }

            // Off means off: a client running an older or modified build may still send these, and a server
            // whose admin has not turned the feature on must not start writing files because of it.
            if (modules.character.MapSync.Enabled == false) {
                Logger.LogDebug($"Ignoring a map upload from {sender}: map exploration is not being synced.");
                yield break;
            }
            if (InternalStorageMode.Value) {
                Logger.LogDebug($"Ignoring a map upload from {sender}: maps are not stored in InternalStorageMode.");
                yield break;
            }

            ZNetPeer peer = ZNet.instance.GetPeer(sender);
            string accountId = modules.character.PeerIdentity.AccountFor(peer);
            string characterName = peer?.m_playerName;
            if (string.IsNullOrEmpty(accountId) || string.IsNullOrEmpty(characterName)) {
                Logger.LogWarning($"Refusing a map upload from {sender}: the server could not resolve who they are.");
                yield break;
            }
            if (!modules.character.PeerIdentity.IsSafeToken(accountId) || !modules.character.PeerIdentity.IsSafeToken(characterName)) {
                Logger.LogWarning($"Refusing a map upload from {characterName} ({accountId}): the account id or character name is not a safe file name.");
                yield break;
            }

            // The .map has to land in the same folder as the .yaml, under the same spelling, or the store
            // finds no character to record its hash against and drops it. The two do not always agree on
            // their own: the save is filed under the account id the CLIENT put in its payload, which has been
            // written as both "Steam_7656..." and the bare "7656..." over this mod's life, while the id
            // resolved from the socket here is whichever form the platform hands us. On a case-sensitive
            // filesystem - which is what most servers run on - that is two different directories.
            //
            // A character with no save yet resolves to nothing, and the peer's own spelling is used instead;
            // the store then drops the upload for having no save to record it against, and the client sends
            // it again on its next cadence once the save exists.
            if (modules.character.CharacterSaves.TryResolveSave(accountId, characterName,
                                                                out string resolvedAccount, out string resolvedName, out _)) {
                accountId = resolvedAccount;
                characterName = resolvedName;
            }

            modules.character.CharacterStore.SubmitMap(accountId, characterName, blob, hash, sender);
            yield break;
        }

        /// <summary>The client adopting the server's copy.</summary>
        public static IEnumerator OnClientReceiveMap(long sender, ZPackage package) {
            if (!FromServer(sender)) {
                Logger.LogWarning($"Ignoring a map payload from {sender}, which is not the server.");
                yield break;
            }
            if (!WithinLimit(package, MaxMapPayloadBytes, sender, "map")) { yield break; }

            byte[] blob;
            string kind;
            try {
                blob = package.ReadByteArray();
                _ = package.GetPos() < package.Size() ? package.ReadString() : null; // hash, server-side bookkeeping
                kind = package.GetPos() < package.Size() ? package.ReadString() : MapPayloadMap;
            } catch (Exception e) {
                Logger.LogWarning($"Could not read the map the server sent: {e.Message}");
                yield break;
            }

            // Answered either way, before the branch: a client that stayed in "waiting for the server" would
            // never upload its own map to a server that holds none, which is exactly how the server acquires
            // one in the first place.
            modules.character.MapSync.NoteServerAnswered();
            if (kind == MapPayloadNone || blob == null || blob.Length == 0) {
                Logger.LogDebug("The server holds no map for this character; keeping the local one.");
                yield break;
            }
            modules.character.MapSync.ApplyFromServer(blob);
            yield break;
        }

        /// <summary>A client asking for its stored map, which is how a join gets one.</summary>
        public static IEnumerator OnServerReceiveMapRequest(long sender, ZPackage package) {
            if (ZNet.instance == null || ZNet.instance.IsServer() == false) { yield break; }
            // A request carries nothing but its own existence - it names no character, because the only
            // character a peer may ask about is its own and the server already knows which that is.
            if (!WithinLimit(package, MaxMapRequestBytes, sender, "map request")) { yield break; }
            if (modules.character.MapSync.Enabled == false || InternalStorageMode.Value) { yield break; }

            ZNetPeer peer = ZNet.instance.GetPeer(sender);
            string accountId = modules.character.PeerIdentity.AccountFor(peer);
            string characterName = peer?.m_playerName;
            if (string.IsNullOrEmpty(accountId) || string.IsNullOrEmpty(characterName)) { yield break; }
            if (!modules.character.PeerIdentity.IsSafeToken(accountId) || !modules.character.PeerIdentity.IsSafeToken(characterName)) { yield break; }

            // The store may still be holding an unwritten map for this character from their previous session.
            // One short wait here beats sending a stale map that the client then adopts over a newer one.
            if (modules.character.CharacterStore.HasUnwrittenChanges(accountId, characterName)) {
                modules.character.CharacterStore.FlushCharacter(accountId, characterName, LoginFlushBound);
            }

            // Resolve the spelling actually on disk before composing a path: on a case-sensitive filesystem
            // the id a peer connects under does not always match the folder their save was written to.
            if (!modules.character.CharacterSaves.TryResolveSave(accountId, characterName, out string resolvedAccount, out string resolvedName, out _)) {
                MapSyncRPC.SendPackage(sender, MapPayload(null, null, MapPayloadNone));
                yield break;
            }

            byte[] blob = modules.character.MapSync.Load(resolvedAccount, resolvedName);
            if (blob == null || blob.Length == 0) {
                MapSyncRPC.SendPackage(sender, MapPayload(null, null, MapPayloadNone));
                yield break;
            }
            Logger.LogDebug($"Sending {characterName} the map this server holds for them ({blob.Length} bytes).");
            MapSyncRPC.SendPackage(sender, MapPayload(blob, null, MapPayloadMap));
            yield break;
        }

        public static IEnumerator OnServerRecieveCharacter(long sender, ZPackage package) {
            if (!WithinLimit(package, MaxCharacterPayloadBytes, sender, "character save")) { yield break; }
            string yaml = package.ReadString(); // must run on the main thread (consumes the ZPackage); cheap
            PersistReceivedCharacterYaml(sender, yaml);
            yield break;
        }

        // Shared server-side persistence for a full character save received from a client. Used by the
        // Jotunn CharacterSaveRPC handler (OnServerRecieveCharacter) and the synchronous end-of-session
        // FinalSaveRpc. The ZPackage must already be consumed on the main thread before calling this.
        internal static void PersistReceivedCharacterYaml(long sender, string yaml) {
            // Resolved here, on the main thread, for two reasons: FirstSaveEnforcement's verdict comes from the
            // server's own connect-time lookup (so it must be read where that lookup's bookkeeping lives), and
            // the policy snapshot has to be taken off the config before it is handed to the worker thread,
            // which must never read a ConfigEntry itself.
            NewCharacterRules.Policy newCharacterPolicy = null;
            if (modules.character.FirstSaveEnforcement.ShouldSanitize(sender, out _)) {
                NewCharacterRules.Policy candidate = NewCharacterRules.Current();
                if (candidate.AnyEnabled) { newCharacterPolicy = candidate; }
            }

            // The returning-character counterpart: when this peer connected WITH a stored character and
            // ServerSideJoinEnforcement is on, the first full save of the session is re-validated against that
            // stored character. Mutually exclusive with newCharacterPolicy - a peer either had a save or did not.
            modules.character.ReturningCharacterRules.Policy returningPolicy = null;
            if (ValConfig.ServerSideJoinEnforcement != null && ValConfig.ServerSideJoinEnforcement.Value
                && modules.character.FirstSaveEnforcement.ShouldReconcileReturning(sender)) {
                if (!modules.character.CharacterEnforcement.Enabled) {
                    // Connected while enforcement was on, and it was switched off before this first save arrived
                    // (with it off at connect the peer is on the catch-up track and never armed here). The save is
                    // taken as it stands, and the arming is dropped with it: otherwise it would outlive the join, and
                    // switching enforcement back on later in the session would reconcile some mid-session save as
                    // if it were the join - confiscating whatever was picked up since the last update.
                    modules.character.FirstSaveEnforcement.ClearReturning(sender);
                } else {
                    modules.character.ReturningCharacterRules.Policy candidate = modules.character.ReturningCharacterRules.Current();
                    if (candidate.AnyEnabled) { returningPolicy = candidate; }
                }
            }

            // Who the server says this peer is. The payload names its own HostID and Name, but those are
            // written by the client: without an independent identity a client can file its save under another
            // account's character - overwriting that character, and skipping the first-save check at the same
            // time, because the check asks "does a save already exist?" about the name the payload supplied.
            ZNetPeer senderPeer = ZNet.instance?.GetPeer(sender);
            string senderAccountId = modules.character.PeerIdentity.AccountFor(senderPeer);
            string senderCharacterName = senderPeer?.m_playerName;

            if (ValConfig.InternalStorageMode.Value) {
                // Internal storage writes touch a registry ZDO and must stay on the main thread.
                try {
                    DataObjects.Character chara = DataObjects.yamldeserializer.Deserialize<DataObjects.Character>(yaml);
                    Logger.LogInfo($"Recieved Player data update for {sender} - {chara.Name}|{chara.HostID}");
                    if (!SaveBelongsToSender(chara, sender, senderAccountId, senderCharacterName)) { return; }
                    // Shed pass-through compat keys before this save is merged or written - also scrubs the
                    // stale copies saves written before pass-through handling still carry.
                    modules.compat.CompatCustomData.StripPassthroughKeys(chara.PlayerCustomData);
                    modules.compat.CompatKnownTexts.StripPassthroughKeys(chara.Progress?.KnownTexts);
                    modules.character.CharacterStore.WarnLargeCustomData(chara, LargeCustomDataBytes);
                    // The client's confiscated list is a report of what it confiscated this session, never a
                    // replacement for ours - see Character.MergeConfiscatedItems.
                    DataObjects.Character existing = InternalDataStore.GetAccountCharacter(chara.HostID, chara.Name);
                    List<PackedItem> reported = chara.ConfiscatedItems;
                    chara.ConfiscatedItems = existing?.ConfiscatedItems ?? new List<PackedItem>();
                    List<PackedItem> appended = chara.MergeConfiscatedItems(reported);
                    if (appended.Count > 0) {
                        Logger.LogWarning($"{chara.Name} ({chara.HostID}) had {appended.Count} item(s) confiscated: {DataObjects.Character.DescribeConfiscations(appended)}");
                    }
                    // Skill reductions and pending restores are server-owned the same way - see CharacterStore.
                    List<SkillReduction> reportedReductions = chara.SkillReductions;
                    chara.SkillReductions = existing?.SkillReductions;
                    int reductions = chara.MergeSkillReductions(reportedReductions);
                    if (reductions > 0) {
                        Logger.LogInfo($"Recorded {reductions} skill reduction(s) reported by {chara.Name}.");
                    }
                    chara.PendingSkillRestores = existing?.PendingSkillRestores;
                    // Server-owned, exactly as in CharacterStore.Apply: the client is told these and must not
                    // be able to hand back a value of its own choosing for either.
                    chara.SaveSequence = (existing?.SaveSequence ?? 0L) + 1L;
                    if (chara.Progress != null) { chara.Progress.MapHash = existing?.Progress?.MapHash; }

                    // Both stores have to be empty before this counts as a first save. WritePlayerCharacterToSave
                    // deliberately double-writes (registry AND disk) so that switching storage modes does not
                    // lose data, which means a character can be absent from one and present in the other.
                    bool isFirstSave = existing == null && !modules.character.CharacterSaves.ExistsOnDisk(chara.HostID, chara.Name);
                    if (newCharacterPolicy != null && isFirstSave) {
                        NewCharacterRules.Result sanitized = NewCharacterRules.Apply(chara, newCharacterPolicy, record: true);
                        if (sanitized.Changed) {
                            Logger.LogWarning($"First save for {chara.Name} ({chara.HostID}) held to the new-character rules: {sanitized.Describe()}");
                            WritePlayerCharacterToSave(chara.HostID, chara);
                            // Already on the main thread here, so no queue hop is needed.
                            SendSanitizedCharacterToClient(sender, chara, sanitized.GrantedLoadout(newCharacterPolicy));
                            return;
                        }
                    }
                    // Returning-character reconciliation, first save of the session only.
                    else if (returningPolicy != null && existing != null) {
                        modules.character.ReturningCharacterRules.Result reconciled = modules.character.ReturningCharacterRules.Apply(chara, existing, returningPolicy);
                        modules.character.FirstSaveEnforcement.ClearReturning(sender);
                        if (reconciled.Changed) {
                            Logger.LogWarning($"Returning save for {chara.Name} ({chara.HostID}) reconciled to the stored character: {reconciled.Describe()}");
                            modules.character.SkillClamp.Apply(chara.SkillLevels, chara.Name);
                            chara.ConsumePendingSkillRestores();
                            WritePlayerCharacterToSave(chara.HostID, chara);
                            SendSanitizedCharacterToClient(sender, chara);
                            return;
                        }
                    }
                    modules.character.SkillClamp.Apply(chara.SkillLevels, chara.Name);
                    chara.ConsumePendingSkillRestores();
                    WritePlayerCharacterToSave(chara.HostID, chara);
                } catch (Exception e) {
                    Logger.LogWarning($"Failed to deserialize character data from {sender}: {e.Message}");
                }
                return;
            }

            // Disk mode: hand the raw YAML to the background store. All parsing, serialization and disk I/O
            // happen off the main thread, so a burst of saves (e.g. every client saving at once on a
            // "save player profiles" broadcast) cannot stall the server and time peers out.
            modules.character.CharacterStore.SubmitFullSave(yaml, sender, senderAccountId, senderCharacterName, newCharacterPolicy, returningPolicy);
        }

        /// <summary>
        /// Whether an uploaded character actually belongs to the peer that uploaded it.
        ///
        /// Account ids are compared with <see cref="PlatformIds.Matches"/> because one account legitimately
        /// reaches us under more than one spelling; the character name must be the one the peer connected as.
        /// When the server could not resolve an identity for the sender at all the save is accepted rather
        /// than refused - an unrecognised socket type must not stop every save on the server from being
        /// written.
        /// </summary>
        private static bool SaveBelongsToSender(DataObjects.Character chara, long sender, string senderAccountId, string senderCharacterName) {
            if (chara == null) { return false; }
            // Fail CLOSED when the connection carries no identity. This used to accept the save "unchecked",
            // which is exactly the pre-handshake state VE_FINAL_CHAR_SAVE could smuggle a save in during. On
            // every supported backend a ready peer has both an account id and a name, so an empty one is a
            // reason to refuse, not to trust.
            if (string.IsNullOrEmpty(senderAccountId) || string.IsNullOrEmpty(senderCharacterName)) {
                Logger.LogWarning($"Refusing a character save from sender {sender}: the server could not resolve who they are.");
                return false;
            }
            // The name and id are about to be used as filesystem path segments; a traversal-shaped one is
            // refused before it reaches Path.Combine.
            if (!modules.character.PeerIdentity.IsSafeToken(chara.HostID) || !modules.character.PeerIdentity.IsSafeToken(chara.Name)) {
                Logger.LogWarning($"Refusing a character save from {senderCharacterName} ({senderAccountId}): the account id or character name is not a safe file name.");
                return false;
            }
            if (!PlatformIds.Matches(senderAccountId, chara.HostID)) {
                Logger.LogWarning($"Refusing a character save from {senderCharacterName} ({senderAccountId}): it claims to belong to account {chara.HostID}.");
                return false;
            }
            if (!string.Equals(senderCharacterName, chara.Name, StringComparison.OrdinalIgnoreCase)) {
                Logger.LogWarning($"Refusing a character save from {senderAccountId}: they connected as '{senderCharacterName}' but uploaded a save for '{chara.Name}'.");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Server -> client, main thread: here is the character as the server now holds it, reconcile yourself
        /// to it.
        ///
        /// Sanitizing the stored save is only half a fix on its own - the player is still standing there
        /// holding the items. Without this the client's next delta or full save would simply put them back.
        /// </summary>
        internal static void SendSanitizedCharacterToClient(long sender, DataObjects.Character chara, DataObjects.Loadout grantedLoadout = null) {
            if (chara == null) { return; }
            // Same withholding as every other server -> client character payload, but tagged SANITIZED so the
            // client reconciles its live inventory rather than just adopting the record.
            List<PackedItem> held = chara.ConfiscatedItems;
            List<SkillReduction> heldReductions = chara.SkillReductions;
            ZPackage payload;
            try {
                chara.ConfiscatedItems = null;
                chara.SkillReductions = null;
                payload = CharacterPayload(CharacterYaml.ToYaml(chara), CharPayloadSanitized, grantedLoadout);
            } finally {
                // The caller's object is server-side authoritative state; never leave it stripped.
                chara.ConfiscatedItems = held;
                chara.SkillReductions = heldReductions;
            }
            SendSanitizedPayload(sender, chara.Name, payload);
        }

        /// <summary>Counterpart for the async store, whose worker has already serialized the character with the
        /// server-owned lists withheld (CharacterStore.SanitizedPush). Nothing is read back out of the store:
        /// by the time the main thread drains the push the entry may have moved on, or been dropped.</summary>
        internal static void SendSanitizedYamlToClient(long sender, string name, string strippedYaml, DataObjects.Loadout grantedLoadout = null) {
            if (string.IsNullOrEmpty(strippedYaml)) { return; }
            SendSanitizedPayload(sender, name, CharacterPayload(strippedYaml, CharPayloadSanitized, grantedLoadout));
        }

        private static void SendSanitizedPayload(long sender, string name, ZPackage payload) {
            // The peer may be gone: a first save can arrive over the end-of-session FinalSaveRpc, in which case
            // the connection is already tearing down. The stored save is correct either way, and the next join
            // validates against it.
            ZNetPeer peer = ZNet.instance?.GetPeer(sender);
            if (peer == null) {
                Logger.LogInfo($"Not pushing the sanitized character for {name}: that peer has already disconnected.");
                return;
            }
            Logger.LogInfo($"Pushing the sanitized character back to {name} so their inventory matches the server.");
            CharacterSaveRPC.SendPackage(sender, payload);
        }

        /// <summary>
        /// Whether a routed message a CLIENT received genuinely came from the server it is connected to.
        ///
        /// Every OnClientReceive* handler in this mod acts on the sender's behalf - adopting a character,
        /// planting items, clearing confiscations, uploading a full save on request. The server relays a
        /// routed RPC to whatever target the sender named (ZRoutedRpc.RouteRPC), so without this check one
        /// client can address another and drive these handlers directly. `sender` is trustworthy here because
        /// the server-side RoutedRpcGuard corrects it before the packet leaves the server; a client cannot
        /// forge the server's own uid past that.
        /// </summary>
        internal static bool FromServer(long sender) {
            if (ZNet.instance == null) { return false; }
            if (ZNet.instance.IsServer()) { return true; } // integrated host: a local send is from us
            ZNetPeer server = ZNet.instance.GetServerPeer();
            return server != null && sender == server.m_uid;
        }

        // Client handler: an admin cleared confiscated entries for this player. The character save on the
        // server is already authoritative; this drops the same entries from the copy this session is
        // tracking, which is what would otherwise re-append them on the next full push.
        public static IEnumerator OnClientReceiveClearConfiscated(long sender, ZPackage package) {
            if (!FromServer(sender)) { Logger.LogWarning($"Ignoring a clear-confiscated message not from the server (sender {sender})."); yield break; }
            string filter = package.ReadString();
            int cleared = modules.character.ConfiscatedItems.ClearTrackedLocally(
                modules.character.ConfiscatedItems.ParseFilter(filter));
            Logger.LogDebug($"Cleared {cleared} tracked confiscated item(s) locally for filter '{filter}'.");
            yield break;
        }

        // Client handler: an admin restored or cleared skill reductions for this player. The save on the server
        // is already authoritative; this raises the live skills the admin restored, drops the matching records
        // from the copy this session is tracking (which would otherwise re-report them on the next full push),
        // and pushes a full save so the server sees the restored levels and can confirm them.
        public static IEnumerator OnClientReceiveSkillRestore(long sender, ZPackage package) {
            if (!FromServer(sender)) { Logger.LogWarning($"Ignoring a skill restore not from the server (sender {sender})."); yield break; }
            string filter = package.ReadString();
            Dictionary<Skills.SkillType, float> levels = ReadSkillLevels(package);

            int dropped = modules.character.SkillReductions.ClearTrackedLocally(modules.character.SkillReductions.ParseFilter(filter));
            Logger.LogDebug($"Dropped {dropped} tracked skill reduction record(s) locally for filter '{filter}'.");

            int raised = modules.character.SkillReductions.ApplyToLivePlayer(Player.m_localPlayer, levels, "Admin restore");
            if (raised > 0 && Player.m_localPlayer != null) {
                CharacterManager.SavePlayerCharacter(Player.m_localPlayer);
            }
            yield break;
        }

        // Split out because an iterator cannot yield inside a try/catch, and this read has to be in one: the
        // payload arrives over the network and a malformed one must not throw out of the Jotunn coroutine.
        private static Dictionary<Skills.SkillType, float> ReadSkillLevels(ZPackage package) {
            try {
                string yaml = package.GetPos() < package.Size() ? package.ReadString() : null;
                if (string.IsNullOrWhiteSpace(yaml)) { return null; }
                return DataObjects.yamldeserializer.Deserialize<Dictionary<Skills.SkillType, float>>(yaml);
            } catch (Exception e) {
                Logger.LogWarning($"Could not read the skill levels in a restore from the server: {e.Message}");
                return null;
            }
        }

        public static IEnumerator OnClientReceiveCharacter(long sender, ZPackage package) {
            if (!FromServer(sender)) { Logger.LogWarning($"Ignoring a character payload not from the server (sender {sender})."); yield break; }
            IncomingCharacter incoming = ReadIncomingCharacter(package);

            switch (incoming.Outcome) {
                // The server explicitly said it holds no character. This is the definite answer that used to be
                // missing: without it the client stayed in "haven't heard yet" and went off to read its own
                // local save file, which on a first join is whatever the player did in a solo world.
                case CharacterPayloadOutcome.NoCharacter:
                    CharacterManager.SetServerHasNoCharacter();
                    yield break;

                // The server sent a character and we could not read it. Emphatically NOT the same answer: this
                // player is a returning one, so treating it as "no character" would confiscate their entire
                // inventory because a save on the server went bad.
                case CharacterPayloadOutcome.Unreadable:
                    CharacterManager.SetServerCharacterUnreadable();
                    yield break;

                case CharacterPayloadOutcome.Sanitized:
                    CharacterManager.ApplyServerSanitizedCharacter(incoming.Character, incoming.GrantedLoadout);
                    yield break;

                // The server holds this character but has been told its copy is stale (CatchupOverwriteOnJoin),
                // or that nothing is to be enforced (EnableCharacterEnforcement off). The join adopts the live
                // player instead of reconciling to it.
                case CharacterPayloadOutcome.CatchUp:
                    CharacterManager.SetPlayerCharacter(incoming.Character, catchUp: true);
                    yield break;

                default:
                    Logger.LogDebug("Recieved Player character data from server.");
                    CharacterManager.SetPlayerCharacter(incoming.Character);
                    yield break;
            }
        }

        private enum CharacterPayloadOutcome {
            /// <summary>A stored character arrived intact.</summary>
            Character,
            /// <summary>A stored character arrived that the server had just sanitized; the live player has to
            /// be reconciled to it, not merely told about it.</summary>
            Sanitized,
            /// <summary>A stored character arrived that the server knows is stale; the live player is adopted in
            /// its place rather than reconciled to it.</summary>
            CatchUp,
            /// <summary>The server holds nothing for this account and character name.</summary>
            NoCharacter,
            /// <summary>The server holds something and we could not read it.</summary>
            Unreadable,
        }

        private struct IncomingCharacter {
            internal CharacterPayloadOutcome Outcome;
            internal DataObjects.Character Character;
            /// <summary>The starter loadout the server granted, on a SANITIZED push that carried one.</summary>
            internal DataObjects.Loadout GrantedLoadout;
        }

        // Split out of the handler because a C# iterator cannot yield out of a try/catch, and this read has to
        // be inside one: the payload arrives over the network and a malformed one must not throw out of the
        // Jotunn coroutine.
        private static IncomingCharacter ReadIncomingCharacter(ZPackage package) {
            // An empty package is how a server running an older build says "I have nothing for you" - it
            // predates the explicit NONE tag. Read it as that answer, not as a damaged payload.
            if (package == null || package.Size() == 0) {
                return new IncomingCharacter { Outcome = CharacterPayloadOutcome.NoCharacter };
            }

            string yaml;
            string kind = CharPayloadCharacter;
            string loadoutYaml = null;
            try {
                yaml = package.ReadString();
                // Older servers send the YAML with no tag after it.
                if (package.GetPos() < package.Size()) {
                    kind = package.ReadString();
                }
                // And older ones still send nothing after the tag, which leaves this session on YAML deltas.
                if (package.GetPos() < package.Size()) {
                    DeltaWire.NoteServerCapabilities(package.ReadInt());
                }
                // A first-save push that granted a starter loadout carries it last. See CharacterPayload.
                if (kind == CharPayloadSanitized && package.GetPos() < package.Size()) {
                    loadoutYaml = package.ReadString();
                }
            } catch (Exception e) {
                Logger.LogWarning($"Could not read the character payload from the server: {e.Message}");
                return new IncomingCharacter { Outcome = CharacterPayloadOutcome.Unreadable };
            }

            if (kind == CharPayloadNone || string.IsNullOrWhiteSpace(yaml)) {
                return new IncomingCharacter { Outcome = CharacterPayloadOutcome.NoCharacter };
            }

            try {
                DataObjects.Character chara = DataObjects.yamldeserializer.Deserialize<DataObjects.Character>(yaml);
                if (chara == null) {
                    Logger.LogWarning("The server sent a character payload that deserialized to nothing.");
                    return new IncomingCharacter { Outcome = CharacterPayloadOutcome.Unreadable };
                }
                CharacterPayloadOutcome outcome = CharacterPayloadOutcome.Character;
                if (kind == CharPayloadSanitized) {
                    outcome = CharacterPayloadOutcome.Sanitized;
                } else if (kind == CharPayloadCatchUp) {
                    outcome = CharacterPayloadOutcome.CatchUp;
                }
                return new IncomingCharacter { Outcome = outcome, Character = chara, GrantedLoadout = ReadGrantedLoadout(loadoutYaml) };
            } catch (Exception e) {
                Logger.LogWarning($"Could not parse the character the server sent: {e.Message}");
                return new IncomingCharacter { Outcome = CharacterPayloadOutcome.Unreadable };
            }
        }

        // Parsed apart from the character, so a loadout this client cannot read costs the player their kit and
        // nothing else. Throwing it into the character's catch would have turned a good record into Unreadable.
        private static DataObjects.Loadout ReadGrantedLoadout(string loadoutYaml) {
            if (string.IsNullOrWhiteSpace(loadoutYaml)) { return null; }
            try {
                return DataObjects.yamldeserializer.Deserialize<DataObjects.Loadout>(loadoutYaml);
            } catch (Exception e) {
                Logger.LogWarning($"Could not read the starter loadout the server granted, so it will not be handed over: {e.Message}");
                return null;
            }
        }

        public static IEnumerator OnServerReceiveCheatReport(long sender, ZPackage package) {
            if (!WithinLimit(package, MaxCheatReportBytes, sender, "cheat report")) { yield break; }
            string yaml = package.ReadString();
            DataObjects.CheatSummaryReport summary;
            try {
                summary = DataObjects.yamldeserializer.Deserialize<DataObjects.CheatSummaryReport>(yaml);
            } catch (Exception e) {
                Logger.LogWarning($"Failed to deserialize cheat report from {sender}: {e.Message}");
                yield break;
            }

            if (summary == null) { yield break; }

            // Before anything else is done with it: the heartbeat compares the highest number received against
            // the number the client says it has sent, so a report that is refused below still counts as arrived.
            CheatHeartbeat.NoteReportSeq(sender, summary.Seq);

            ZNetPeer peer = ZNet.instance.GetPeer(sender);
            if (peer == null) {
                Logger.LogWarning($"Received a cheat report from {sender} but could not find the corresponding peer. No action will be taken.");
                yield break;
            }
            // The report's PlayerName is client-supplied and used only for display; log/notify with the name the
            // SERVER knows for this connection instead, and bound anything free-text the report carries so a
            // hostile one cannot flood the log or a Discord embed.
            string playerName = string.IsNullOrEmpty(peer.m_playerName) ? summary.PlayerName : peer.m_playerName;
            CapDetections(summary);

            // Enforcement targets the reporting peer's socket host id (SteamID/PlatformUserID),
            // never the client-supplied character name: names are spoofable and collide, so a
            // crafted report could otherwise kick or ban a different online player.
            string hostId = peer.m_socket.GetHostName();
            string endpoint = peer.m_socket.GetEndPointString();

            // Unaccounted code travels in reports of its own and is judged quietly: one log line per build per
            // session, and a ban only on a match against the server's own catalog or ban lists.
            if (summary.UnaccountedCode != null && summary.UnaccountedCode.Count > 0) {
                if (JudgeUnaccountedCode(peer, playerName, endpoint, summary)) { yield break; }
            }
            if (!summary.cheatsDetected()) { yield break; }

            Logger.LogWarning($"Cheat detection from {playerName} ({endpoint}): valheim-tooler: {summary.ValheimToolerStatus} tools: {DescribeDetectedTools(summary)}");

            // ValheimTooler is unambiguous cheat software; always ban regardless of ActionOnDetection.
            if (summary.ValheimToolerStatus) {
                Logger.LogWarning($"Banning {playerName} for ValheimTooler usage.");
                BanCheater(peer, playerName, summary);
                yield break;
            }

            // Proxy DLLs are judged by their hashes against the server's own tables, whatever confidence the
            // client gave them: a build this server knows is banned even when the client did not know it.
            if (JudgeProxyDetections(peer, playerName, summary)) { yield break; }
            if (!summary.cheatsDetected()) {
                Logger.LogDebug($"Every proxy detection from {playerName} was an allowed build; nothing left to act on.");
                yield break;
            }

            // Weak sightings (generic window classes shared by legitimate software) are visibility
            // only, and medium ones are logged and posted to the moderation channel. Both flags are only
            // ever trusted downward: a tampered client marking a tool weak or medium gains nothing over not
            // reporting it at all.
            List<DataObjects.CheatToolDetection> enforceable = new List<DataObjects.CheatToolDetection>();
            if (summary.DetectedTools != null) {
                foreach (DataObjects.CheatToolDetection detection in summary.DetectedTools) {
                    if (detection == null) { continue; }
                    if (detection.Medium && !detection.Weak) {
                        CheatHeartbeat.NoteFindingReported(sender, detection.Detail);
                        string reason = detection.Tool == CheatSelfCheck.TamperLabel
                            ? "reported by the client's anti-cheat self-check"
                            : "reported by the client at medium confidence";
                        CheatSuspicion.Report(peer, detection.Tool, detection.Detail, reason);
                        continue;
                    }
                    if (!detection.Weak) { enforceable.Add(detection); }
                }
            }

            // Tools with no purpose other than cheating also ban on sight. AutoBan is resolved from
            // the server's own catalog by label, never taken from the payload, so a tampered client
            // cannot escalate a report into a ban.
            foreach (DataObjects.CheatToolDetection detection in enforceable) {
                if (CheatToolCatalog.IsAutoBan(detection.Tool)) {
                    Logger.LogWarning($"Banning {playerName} for {detection.Tool} usage.");
                    BanCheater(peer, playerName, summary);
                    yield break;
                }
            }

            if (enforceable.Count == 0) {
                bool anyWeak = summary.DetectedTools != null && summary.DetectedTools.Exists(d => d != null && d.Weak);
                if (anyWeak) {
                    Logger.LogWarning($"Low-confidence sighting from {playerName} ({endpoint}), logged without action: {DescribeDetectedTools(summary)}");
                }
                yield break;
            }

            // An unidentified proxy DLL is the one enforceable detection whose likeliest cause is a
            // legitimate program this server has not been told about - a mod manager's loader, a controller
            // shim - so the log says what to do about it rather than leaving an admin to work out why a
            // player keeps getting kicked. The label is client-supplied and decides nothing but whether
            // this line prints, so a crafted report earns an advisory and no enforcement.
            foreach (DataObjects.CheatToolDetection detection in enforceable) {
                if (detection.Tool == null
                    || !detection.Tool.StartsWith(CheatToolCatalog.ProxyLoaderLabel, StringComparison.Ordinal)) { continue; }
                Logger.LogWarning($"  ^ an unidentified proxy DLL - not a build known to be a cheat: {detection.Detail}");
                Logger.LogWarning("    If you recognise it as legitimate, add that sha256 to AllowedProxyLoaderHashes and have the player rejoin. That exempts the one file and leaves the check working against anything else that turns up under the same name, unlike IgnoredCheatProcesses, which blinds the name. If it is a cheat, add either hash to BannedProxyLoaderHashes and every later report of that build is a ban.");
            }

            // Everything else honors the configured action.
            string action = CheatDetectionAction.Value ?? "Log";
            switch (action) {
                case "Kick":
                    Logger.LogWarning($"Kicking {playerName} for cheat usage.");
                    ZNet.instance.Kick(hostId);
                    break;
                case "Ban":
                    Logger.LogWarning($"Banning {playerName} for cheat usage.");
                    BanCheater(peer, playerName, summary);
                    break;
                case "Log":
                default:
                    break;
            }
            yield break;
        }

        // Persists the ban to the KnownCheaters list (the durable rejoin barrier), applies the
        // vanilla ban, and posts a Discord notification when enabled.
        /// <summary>
        /// Persists a ban to the KnownCheaters list (the durable rejoin barrier) and applies the vanilla one.
        ///
        /// Ban by host id: vanilla InternalBan only uses a name to look up the host id of an online peer, so
        /// passing the id directly bans that account and only that account. The notification is deliberately
        /// left to the caller, since what gets posted depends on what triggered the ban.
        /// </summary>
        internal static void BanHost(string hostId, string reason) {
            if (string.IsNullOrEmpty(hostId)) { return; }
            KnownCheaterTracker.AddCheater(hostId, reason);
            ZNet.instance.Ban(hostId);
        }

        private static void BanCheater(ZNetPeer peer, string playerName, DataObjects.CheatSummaryReport summary) {
            string hostId = peer.m_socket.GetHostName();
            string reason = BuildCheatReason(summary);
            BanHost(hostId, reason);

            if (ValConfig.DiscordNotifyCheaterBanned.Value) {
                DiscordNotifier.Notify(NotificationEvent.CheaterBanned, new Dictionary<string, string> {
                    { "player", playerName },
                    { "playerId", hostId },
                    { "reason", reason },
                    { "detections", DescribeDetectedTools(summary) },
                    { "action", "Ban" },
                });
            }
        }

        private static string BuildCheatReason(DataObjects.CheatSummaryReport summary) {
            List<string> detections = new List<string>();
            if (summary.ValheimToolerStatus) { detections.Add("ValheimTooler"); }
            if (summary.DetectedTools != null) {
                foreach (CheatToolDetection detection in summary.DetectedTools) {
                    if (detection == null) { continue; }
                    detections.Add($"{detection.Tool} ({detection.Vector}: {detection.Detail}){ConfidenceTag(detection)}");
                }
            }
            string detail = detections.Count > 0 ? string.Join(", ", detections) : "cheat detected";
            return $"Cheat detection: {detail}";
        }

        // Bounds a client-supplied cheat report so a hostile one cannot flood the log or a Discord embed: caps
        // the number of detections and truncates each free-text field. The Tool label is still resolved against
        // the server's own catalog for any enforcement decision, so truncating it here only affects display.
        private const int MaxCheatDetections = 32;
        private const int MaxCheatFieldLength = 256;
        private const int MaxUnaccountedEntries = 16;
        private static void CapDetections(DataObjects.CheatSummaryReport summary) {
            if (summary == null) { return; }
            if (summary.UnaccountedCode != null) {
                if (summary.UnaccountedCode.Count > MaxUnaccountedEntries) {
                    summary.UnaccountedCode = summary.UnaccountedCode.GetRange(0, MaxUnaccountedEntries);
                }
                foreach (DataObjects.UnaccountedAssembly code in summary.UnaccountedCode) {
                    if (code == null) { continue; }
                    code.Name = Truncate(code.Name);
                    code.Mvid = Truncate(code.Mvid);
                    code.FileName = Truncate(code.FileName);
                    code.Namespaces = CapList(code.Namespaces, CodeProvenance.MaxNamespaces);
                    code.PatchOwners = CapList(code.PatchOwners, CodeProvenance.MaxNamespaces);
                    code.PatchedTargets = CapList(code.PatchedTargets, CodeProvenance.MaxNamespaces);
                }
            }
            if (summary.DetectedTools == null) { return; }
            if (summary.DetectedTools.Count > MaxCheatDetections) {
                summary.DetectedTools = summary.DetectedTools.GetRange(0, MaxCheatDetections);
            }
            foreach (DataObjects.CheatToolDetection d in summary.DetectedTools) {
                if (d == null) { continue; }
                d.Tool = Truncate(d.Tool);
                d.Vector = Truncate(d.Vector);
                d.Detail = Truncate(d.Detail);
            }
        }

        private static List<string> CapList(List<string> values, int max) {
            if (values == null) { return null; }
            List<string> capped = new List<string>(Math.Min(values.Count, max));
            foreach (string value in values) {
                if (capped.Count >= max) { break; }
                capped.Add(Truncate(value));
            }
            return capped;
        }

        private static string ConfidenceTag(DataObjects.CheatToolDetection d) {
            if (d.Weak) { return " (weak)"; }
            return d.Medium ? " (medium)" : "";
        }

        /// <summary>
        /// Judges every proxy detection in a report by its hashes, against the server's own tables. Bans and
        /// returns true on a build the server knows; drops detections of builds the admin has allowed.
        /// </summary>
        private static bool JudgeProxyDetections(ZNetPeer peer, string playerName, DataObjects.CheatSummaryReport summary) {
            if (summary.DetectedTools == null) { return false; }
            for (int i = summary.DetectedTools.Count - 1; i >= 0; i--) {
                DataObjects.CheatToolDetection d = summary.DetectedTools[i];
                if (d == null) {
                    summary.DetectedTools.RemoveAt(i);
                    continue;
                }
                if (!string.Equals(d.Vector, "proxy", StringComparison.Ordinal)) { continue; }
                CheatToolCatalog.ServerProxyOutcome outcome = CheatToolCatalog.ServerProxyVerdict(d.Detail, out string tool, out string hash);
                if (outcome == CheatToolCatalog.ServerProxyOutcome.Banned) {
                    // The server's own label, so the ban reason and the Discord post name what it is.
                    d.Tool = tool;
                    d.Weak = false;
                    d.Medium = false;
                    Logger.LogWarning($"Banning {playerName} for {tool}: a proxy DLL this server knows by its hash ({hash}).");
                    BanCheater(peer, playerName, summary);
                    return true;
                }
                if (outcome == CheatToolCatalog.ServerProxyOutcome.Allowed) {
                    Logger.LogDebug($"Proxy DLL reported by {playerName} is allowed by AllowedProxyLoaderHashes ({hash}).");
                    summary.DetectedTools.RemoveAt(i);
                }
            }
            return false;
        }

        // Unaccounted builds already written to the log this session, by what was said about them, so a
        // build shared by many players is logged once and again only when something new is learned about it.
        private static readonly HashSet<string> loggedUnaccounted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private const int MaxLoggedUnaccounted = 4096;

        /// <summary>
        /// Judges the unaccounted code in a report. Bans and returns true on a match the server's own catalog
        /// or ban lists say to ban on; otherwise logs each build once.
        /// </summary>
        private static bool JudgeUnaccountedCode(ZNetPeer peer, string playerName, string endpoint, DataObjects.CheatSummaryReport summary) {
            foreach (DataObjects.UnaccountedAssembly code in summary.UnaccountedCode) {
                if (code == null) { continue; }
                string tool = CheatToolCatalog.ServerCodeVerdict(code, out bool ban);
                string described = DescribeUnaccounted(code);
                if (tool != null && ban) {
                    Logger.LogWarning($"Banning {playerName} for {tool}: unaccounted code {described}.");
                    // Stated as a detection so the ban reason and the Discord post say what it was.
                    summary.DetectedTools = new List<DataObjects.CheatToolDetection> {
                        new DataObjects.CheatToolDetection { Tool = tool, Vector = "code", Detail = Truncate(described) }
                    };
                    BanCheater(peer, playerName, summary);
                    return true;
                }
                if (loggedUnaccounted.Count >= MaxLoggedUnaccounted) { loggedUnaccounted.Clear(); }
                if (!loggedUnaccounted.Add(described)) { continue; }
                Logger.LogWarning($"Unaccounted code on {playerName} ({endpoint}), logged without action: {described}{(tool != null ? $" - resembles {tool}" : "")}. " +
                                  "If it is a cheat, put its MVID in BannedAssemblyMvids or a namespace in BannedAssemblyNamespaces.");
            }
            return false;
        }

        private static string DescribeUnaccounted(DataObjects.UnaccountedAssembly code) {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(code.Name ?? "?").Append(" mvid=").Append(code.Mvid ?? "?");
            sb.Append(code.FromBytes ? " loaded from memory" : $" file={code.FileName ?? "?"}");
            if (code.Namespaces != null && code.Namespaces.Count > 0) { sb.Append(" namespaces=").Append(string.Join(",", code.Namespaces)); }
            if (code.PatchOwners != null && code.PatchOwners.Count > 0) { sb.Append(" harmony=").Append(string.Join(",", code.PatchOwners)); }
            if (code.PatchedTargets != null && code.PatchedTargets.Count > 0) { sb.Append(" patches=").Append(string.Join(",", code.PatchedTargets)); }
            if (code.DrawsGui) { sb.Append(" draws-gui"); }
            return sb.ToString();
        }

        /// <summary>Drops the per-session cheat report state. Called when the server shuts down.</summary>
        internal static void ResetCheatReportState() {
            loggedUnaccounted.Clear();
        }

        internal static string TruncateCheatField(string s) {
            return Truncate(s);
        }

        private static string Truncate(string s) {
            if (string.IsNullOrEmpty(s) || s.Length <= MaxCheatFieldLength) { return s; }
            return s.Substring(0, MaxCheatFieldLength);
        }

        // Compact one-line rendering of the reported tools for the server log.
        private static string DescribeDetectedTools(DataObjects.CheatSummaryReport summary) {
            if (summary.DetectedTools == null || summary.DetectedTools.Count == 0) { return "none"; }
            return string.Join(", ", summary.DetectedTools.Where(d => d != null).Select(d => $"{d.Tool} [{d.Vector}: {d.Detail}]{ConfidenceTag(d)}"));
        }

        public static IEnumerator OnClientReceiveCheatReport(long sender, ZPackage package) {
            // Client -> server only; clients do not act on this RPC.
            yield break;
        }

        // A Jotunn CustomRPC needs a handler for both directions even when only one is ever used. These two
        // are the unused halves: a command request only ever travels client to server, and its output only
        // ever travels back.
        private static IEnumerator NoServerHandler(long sender, ZPackage package) { yield break; }
        private static IEnumerator NoClientHandler(long sender, ZPackage package) { yield break; }

        /// <summary>
        /// Server handler: an admin's client asked to run a server-authoritative console command.
        ///
        /// Every one of these commands reads or writes something only the server has - character saves, the
        /// webhook URL, the world's objects - and a dedicated server has no console to type them into, so the
        /// request is routed here. Gate on admin because any peer could craft this RPC; the client-side check
        /// exists only to give a clearer message.
        /// </summary>
        public static IEnumerator OnServerReceiveCommandRequest(long sender, ZPackage package) {
            if (ZNet.instance == null || ZNet.instance.IsServer() == false) { yield break; }

            string command = package.ReadString();
            // A handful of commands answer only about the caller's own standing and are open to anybody the
            // operator has not closed them off from - see TerminalManager.OpenToEveryone. Everything else is
            // admin-only, and this is the check that decides it: the client-side one is only for wording.
            if (SenderIsAdmin(sender) == false && TerminalManager.OpenToEveryone(command) == false) {
                Logger.LogWarning($"Rejecting '{command}' from non-admin peer {sender}.");
                // Answer rather than going quiet, so the sender sees a refusal instead of nothing at all.
                TerminalOutput refusal = TerminalOutput.Remote(sender);
                refusal.Error($"Only server admins can run {command}.", log: false);
                refusal.Flush();
                yield break;
            }

            int argCount = package.ReadInt();
            // Bound the count before allocating: even an admin (or a uid-spoofer, before RoutedRpcGuard is on)
            // must not be able to request an array of int.MaxValue strings. No enforcer command takes anywhere
            // near this many arguments.
            if (argCount < 0 || argCount > MaxCommandArgs) {
                Logger.LogWarning($"Rejecting '{command}' from {PeerHostId(sender)}: implausible argument count ({argCount}).");
                yield break;
            }
            string[] args = new string[argCount];
            for (int i = 0; i < argCount; i++) { args[i] = package.ReadString(); }

            Logger.LogInfo($"Running '{command}' for {PeerHostId(sender)}.");
            TerminalManager.ExecuteFromNetwork(command, args, TerminalOutput.Remote(sender), sender);
            yield break;
        }

        /// <summary>
        /// Client handler: a batch of output lines from a command this client asked the server to run.
        /// Severity travels as a byte and the colour is applied here, so the server's log never contains
        /// markup and each client honours its own EnableTerminalColors setting.
        /// </summary>
        public static IEnumerator OnClientReceiveCommandOutput(long sender, ZPackage package) {
            if (!FromServer(sender)) { Logger.LogWarning($"Ignoring command output not from the server (sender {sender})."); yield break; }
            int count = package.ReadInt();
            // The server batches at most TerminalOutput.BatchLines per packet; a huge count is a malformed or
            // hostile payload, so bound the loop rather than letting it drive an unbounded print into the console.
            if (count < 0 || count > MaxCommandOutputLines) {
                Logger.LogWarning($"Ignoring a command-output batch with an implausible line count ({count}).");
                yield break;
            }
            for (int i = 0; i < count; i++) {
                OutputLevel level = (OutputLevel)package.ReadByte();
                TerminalManager.PrintResponse(level, package.ReadString());
            }
            yield break;
        }

        private const int MaxCommandOutputLines = 256;

        /// <summary>
        /// Server handler: an admin is asking what audit history exists for a player, or for a copy of it.
        ///
        /// This is the one place in the mod where data leaves the server for an admin's own machine, so the
        /// gate order matters and is the same one the command relay uses: size, then identity, then content.
        /// Everything that validates the request body - the account, the character, the dates - lives in
        /// AuditTransfer.Serve, which composes its own filenames from parsed dates and never takes one from
        /// the wire.
        /// </summary>
        public static IEnumerator OnServerReceiveAuditRequest(long sender, ZPackage package) {
            if (ZNet.instance == null || ZNet.instance.IsServer() == false) { yield break; }
            if (!WithinLimit(package, MaxAuditRequestBytes, sender, "audit request")) { yield break; }

            if (SenderIsAdmin(sender) == false) {
                // Named and logged rather than silently dropped: somebody asking for another player's
                // history without being an admin is exactly the thing a moderator wants to know happened.
                Logger.LogWarning($"Rejecting an audit history request from non-admin peer {PeerHostId(sender)}.");
                yield break;
            }

            modules.audit.AuditTransfer.Serve(sender, package);
            yield break;
        }

        /// <summary>
        /// Client handler: the server's answer to this machine's audit request. Bounded on the way in and
        /// again when it is decompressed - see AuditTransfer.
        /// </summary>
        public static IEnumerator OnClientReceiveAuditData(long sender, ZPackage package) {
            if (!FromServer(sender)) { Logger.LogWarning($"Ignoring audit data not from the server (sender {sender})."); yield break; }
            if (!WithinLimit(package, MaxAuditDownloadBytes, sender, "audit history")) { yield break; }
            modules.audit.AuditTransfer.Receive(package);
            yield break;
        }

        private static string PeerHostId(long sender) {
            ZNetPeer peer = ZNet.instance?.GetPeer(sender);
            return peer?.m_socket?.GetHostName() ?? sender.ToString();
        }

        /// <summary>
        /// True when the given peer uid belongs to a connected admin. The single gate for every client-issued
        /// server-side command; the integrated host never routes through an RPC so is not considered here.
        /// </summary>
        private static bool SenderIsAdmin(long sender) {
            ZNetPeer peer = ZNet.instance?.GetPeer(sender);
            if (peer == null || peer.m_socket == null) { return false; }
            return ZNet.instance.IsAdmin(peer.m_socket.GetHostName());
        }

        public static IEnumerator OnClientReceiveConfiscatedItems(long sender, ZPackage package) {
            if (!FromServer(sender)) { Logger.LogWarning($"Ignoring a confiscated-item return not from the server (sender {sender})."); yield break; }
            List<DataObjects.PackedItem> items = DataObjects.yamldeserializer.Deserialize<List<DataObjects.PackedItem>>(package.ReadString());
            Logger.LogInfo($"Received {items.Count} confiscated item(s) returned from server.");
            if (Player.m_localPlayer == null) { Logger.LogWarning("Returned items arrived with no local player to give them to."); yield break; }
            using (modules.compat.CompatAdventureBackpacks.BypassMoveProtection()) {
                foreach (DataObjects.PackedItem item in items) {
                    Logger.LogInfo($"Adding returned confiscated item: {item.prefabName} x{item.m_stack}");
                    item.TryAddToInventory(Player.m_localPlayer, DataObjects.PackedItem.NoRoom.DropAtPlayer);
                }
            }
            yield break;
        }

        /// <summary>
        /// The YAML form of a delta. Kept for clients that predate <see cref="ItemDeltaBinaryRPC"/>, and for any
        /// client talking to a server that has BinaryDeltaUpdates switched off - both still send this one.
        /// </summary>
        internal static IEnumerator OnServerRecieveDeltaItemUpdate(long sender, ZPackage package) {
            if (!DeltaWithinLimit(package, sender)) { yield break; }
            string yaml = package.ReadString(); // must run on the main thread (consumes the ZPackage); cheap

            // Timed, because this is the most frequent piece of main-thread work the mod does on a server: one
            // per player per rate-limit window, and the payload carries the whole skill list and every active
            // status effect as well as the item deltas, all of it parsed here by YamlDotNet. The client's own
            // flush and the character save have been measured for a long time; the receiving half was the gap,
            // and it is the half whose cost rises with the player count.
            StallWatch timer = StallWatch.Start("Delta update (server receive)");
            try {
                DeltaSummaryUpdate deltaUpdate;
                try {
                    deltaUpdate = DataObjects.yamldeserializer.Deserialize<DeltaSummaryUpdate>(yaml);
                } catch (Exception e) {
                    Logger.LogWarning($"Failed to deserialize delta update from {sender}: {e.Message}");
                    yield break;
                }
                HandleDeltaItemUpdate(sender, deltaUpdate);
            } finally {
                timer.Stop();
            }
            yield break;
        }

        /// <summary>
        /// The same delta, read straight off the package instead of parsed out of YAML.
        ///
        /// Measured on a real character, the YAML form of one delta - twenty-six skills, three status effects and
        /// three items, 2.3 KB on the wire - cost 152 KB of garbage to parse, on the main thread, once per player
        /// per rate-limit window. Both ends of this message are this mod, so none of what YAML buys is needed
        /// here; the fields are read in the order <see cref="DeltaWire.Write"/> wrote them.
        /// </summary>
        internal static IEnumerator OnServerReceiveBinaryDelta(long sender, ZPackage package) {
            if (!DeltaWithinLimit(package, sender)) { yield break; }

            StallWatch timer = StallWatch.Start("Delta update (server receive)");
            try {
                DeltaSummaryUpdate deltaUpdate;
                try {
                    deltaUpdate = DeltaWire.Read(package);
                } catch (Exception e) {
                    Logger.LogWarning($"Failed to read a delta update from {sender}: {e.Message}");
                    yield break;
                }
                HandleDeltaItemUpdate(sender, deltaUpdate);
            } finally {
                timer.Stop();
            }
            yield break;
        }

        /// <summary>
        /// Everything the delta handler does once the payload has been turned into an object, whichever form it
        /// arrived in.
        ///
        /// Split out of the coroutines so it can be timed as a unit - an iterator cannot be wrapped in a
        /// try/finally around its own yields. Every step is synchronous; the coroutines above never suspend.
        /// </summary>
        private static void HandleDeltaItemUpdate(long sender, DeltaSummaryUpdate deltaUpdate) {
            if (deltaUpdate == null) {
                Logger.LogWarning($"Malformed delta update from {sender}: it was empty.");
                return;
            }
            if (string.IsNullOrEmpty(deltaUpdate.Name) || string.IsNullOrEmpty(deltaUpdate.HostID)) {
                Logger.LogWarning($"Malformed delta update from {sender}: missing CharacterName or HostName.");
                return;
            }

            // A delta mutates the save named in its own payload. Bind that to the connection it arrived on -
            // the full-save path has always done this, the delta path historically did not, so any client
            // could edit any stored character. Identity is trustworthy because RoutedRpcGuard has already
            // corrected `sender`. Refuse (not silently drop) so the mismatch is visible in the log.
            if (!modules.character.PeerIdentity.TryResolve(sender, out string deltaAccount, out string deltaName)
                || !modules.character.PeerIdentity.Owns(deltaAccount, deltaName, deltaUpdate.HostID, deltaUpdate.Name)) {
                Logger.LogWarning($"Refusing a delta update from {sender}: it targets character '{deltaUpdate.Name}' ({deltaUpdate.HostID}), which is not the character that connection is playing.");
                return;
            }
            // Defence in depth: the name/id are used as path segments below. Owns already implies the sender's
            // own (safe) identity matches, but check the payload values directly before they reach the disk.
            if (!modules.character.PeerIdentity.IsSafeToken(deltaUpdate.HostID) || !modules.character.PeerIdentity.IsSafeToken(deltaUpdate.Name)) {
                Logger.LogWarning($"Refusing a delta update from {sender}: unsafe account id or character name.");
                return;
            }

            // Runs after the identity binding above, so the report names the character the connection is
            // actually playing rather than whatever the payload claimed, and before the delta is applied, so a
            // flagged item is reported whether or not the save that follows succeeds.
            // The admin question is only asked when something will use the answer. ZNet.IsAdmin builds several
            // strings per call and this runs for every delta from every player, while the detector it feeds is
            // off by default.
            // Both detectors below want the same two answers, and both are expensive enough to be worth not
            // asking for twice: ZNet.IsAdmin builds several strings per call, and this runs for every delta
            // from every player. Resolved once, and only when something will use the result.
            // Cheat tool markers on the items this delta adds. Its own switch rather than the origin check's: it
            // reads a different thing, and only ever logs.
            CheatArtifacts.InspectDelta(deltaUpdate, deltaUpdate.HostID, deltaUpdate.Name);

            bool inspectOrigins = modules.worldintegrity.ItemOriginValidator.Enabled();
            bool inspectGrid = modules.worldintegrity.InventoryBoundsValidator.Enabled();
            if (inspectOrigins || inspectGrid) {
                ZNetPeer senderPeerForInspection = ZNet.instance?.GetPeer(sender);
                bool senderIsAdmin = modules.character.PeerIdentity.IsAdmin(senderPeerForInspection);
                if (inspectOrigins) {
                    modules.worldintegrity.ItemOriginValidator.InspectDelta(
                        deltaUpdate, deltaUpdate.HostID, deltaUpdate.Name, senderIsAdmin);
                }
                // Same placement and the same reasons as the origin check above: after the identity binding,
                // so the report names the character this connection is really playing, and before the merge,
                // so an impossible grid position is written down whether or not the save that follows works.
                if (inspectGrid) {
                    modules.worldintegrity.InventoryBoundsValidator.InspectDelta(
                        deltaUpdate, senderPeerForInspection, deltaUpdate.HostID, deltaUpdate.Name, senderIsAdmin);
                }
            }

            // Same placement, and for the same two reasons: after the identity binding above, so a recorded
            // event names the character this connection is really playing rather than whatever the payload
            // claimed; and before the merge below, so what a player gained is written down whether or not the
            // save that follows succeeds.
            modules.audit.ItemAudit.Record(sender, deltaUpdate);

            if (ValConfig.InternalStorageMode.Value) {
                // Internal storage reads/writes touch a registry ZDO and must stay on the main thread.
                DataObjects.Character character = InternalDataStore.GetAccountCharacter(deltaUpdate.HostID, deltaUpdate.Name);
                if (character == null) {
                    RequestFullSync(sender, deltaUpdate);
                    return;
                }
                LogDeltaReceived(deltaUpdate);
                if (UpdatePlayerSaveWithDeltaData(deltaUpdate, character)) {
                    // Our copy no longer matches the client's baseline, so no later delta can repair it.
                    RequestFullSyncForDrift(sender, deltaUpdate.HostID, deltaUpdate.Name);
                }
                return;
            }

            // Disk mode: apply and persist on the background store. We can only decide "no save exists"
            // (which requires a full-sync request from the main thread) up front; if we hold no authoritative
            // state cached and none on disk, ask the client for a full save. Otherwise the worker loads,
            // applies and writes off the main thread. A present-but-corrupt save is handled by the worker,
            // which drops the delta rather than overwrite it.
            if (!modules.character.CharacterStore.IsCached(deltaUpdate.HostID, deltaUpdate.Name)) {
                string fullpath = Path.Combine(Paths.ConfigPath, ValheimEnforcer, CharacterFolder, deltaUpdate.HostID, $"{deltaUpdate.Name}.yaml");
                if (!File.Exists(fullpath)) {
                    RequestFullSync(sender, deltaUpdate);
                    return;
                }
            }

            LogDeltaReceived(deltaUpdate);
            modules.character.CharacterStore.SubmitDelta(deltaUpdate, sender);
        }

        // Debug, and built only when debug is on. This used to be an Info line, which on a full server is one
        // line per player per rate-limit window - several a second, all day - for something that is the normal
        // running of the mod rather than news. WritePlayerCharacterToSave demotes its routine saves for the same
        // reason.
        private static void LogDeltaReceived(DeltaSummaryUpdate deltaUpdate) {
            if (!Logger.DebugEnabled) { return; }
            Logger.LogDebug($"Received delta update from {deltaUpdate.Name} ({deltaUpdate.HostID}): {deltaUpdate.ItemModifications?.Count ?? 0} item delta(s).");
        }

        // No authoritative save exists yet (e.g. the connect-time full push was skipped or a delta beat it
        // to the server). Ask the client for a full character save instead of dropping into a partial state;
        // the incoming full save establishes the file and the next delta applies.
        private static void RequestFullSync(long sender, DeltaSummaryUpdate deltaUpdate) {
            Logger.LogInfo($"No saved data for {deltaUpdate.Name} ({deltaUpdate.HostID}); requesting a full character sync from the client. This delta is dropped and will be superseded by the full save.");
            ZPackage req = new ZPackage();
            req.Write(deltaUpdate.Name);
            ValConfig.FullSyncRequestRPC.SendPackage(sender, req);
        }

        // A full save takes a moment to arrive and the client keeps streaming deltas in the meantime, every one of
        // which can re-detect the same drift. Without a cooldown a single divergence would pull a full save on
        // every flush for as long as it lasted. Not exposed as config, matching FullSyncScheduler.WaveStaggerSeconds.
        private const double DriftResyncCooldownSeconds = 60d;
        private static readonly ConcurrentDictionary<string, DateTime> lastDriftResync = new ConcurrentDictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Main thread. Drops cooldown entries old enough that they can no longer suppress anything,
        /// so the table tracks characters recently asked for a resync rather than every character ever asked.
        /// Called from the scheduler's housekeeping tick.</summary>
        internal static void PruneDriftResyncTracking() {
            DateTime cutoff = DateTime.UtcNow.AddSeconds(-2 * DriftResyncCooldownSeconds);
            foreach (KeyValuePair<string, DateTime> entry in lastDriftResync) {
                if (entry.Value < cutoff) { lastDriftResync.TryRemove(entry.Key, out _); }
            }
        }

        internal static int DriftResyncTrackedCount => lastDriftResync.Count;

        /// <summary>
        /// Main thread only. Ask a client for a full character save because a delta merge found our copy had
        /// drifted, rate limited per character. Callers on the CharacterStore worker must not call this directly -
        /// they queue the request for the main thread instead (see CharacterStore.TryDequeueDriftResync).
        /// </summary>
        internal static void RequestFullSyncForDrift(long sender, string hostId, string name) {
            // Canonical, because the oversize-delta path names the account as the connection spells it and the
            // drift path as the payload does, and both must share one cooldown.
            string key = modules.character.CharacterStore.CanonicalKey(hostId, name) ?? modules.character.CharacterStore.KeyFor(hostId, name);
            DateTime now = DateTime.UtcNow;
            if (lastDriftResync.TryGetValue(key, out DateTime last)
                && (now - last).TotalSeconds < DriftResyncCooldownSeconds) {
                Logger.LogDebug($"Drift resync for {name} already requested recently; skipping.");
                return;
            }
            lastDriftResync[key] = now;

            // The peer may have gone since the delta was received (disk mode queues this across frames).
            if (ZNet.instance == null || ZNet.instance.GetPeer(sender) == null) {
                Logger.LogDebug($"Not requesting a drift resync for {name}: peer {sender} is no longer connected.");
                return;
            }

            Logger.LogInfo($"Requesting a full character sync from {name} ({hostId}) to repair drifted server state.");
            ZPackage req = new ZPackage();
            req.Write(name);
            ValConfig.FullSyncRequestRPC.SendPackage(sender, req);
        }

        public static IEnumerator OnClientReceiveDeltaItemUpdate(long sender, ZPackage package) {
            yield break;
        }

        // Server never receives this RPC; it only sends it to clients to ask for a full character save.
        public static IEnumerator OnServerReceiveFullSyncRequest(long sender, ZPackage package) {
            yield break;
        }

        // Client side: the server is asking for a full character save. Sent both on the periodic server pull
        // (FullSyncScheduler) and as recovery when a delta arrives with no authoritative save to apply onto.
        public static IEnumerator OnClientReceiveFullSyncRequest(long sender, ZPackage package) {
            if (!FromServer(sender)) { Logger.LogWarning($"Ignoring a full-sync request not from the server (sender {sender})."); yield break; }
            if (Player.m_localPlayer == null) {
                Logger.LogWarning("Server requested a full character sync but the local player is null; cannot respond.");
                yield break;
            }
            Logger.LogInfo("Server requested a full character sync. Sending full character save.");
            CharacterManager.SavePlayerCharacter(Player.m_localPlayer);
            yield break;
        }

        /// <summary>
        /// Pure in-memory merge of a delta update into a character. Performs no I/O so it can run on the
        /// background <see cref="modules.character.CharacterStore"/> worker; it is also reused by the
        /// internal-storage path in <see cref="UpdatePlayerSaveWithDeltaData"/>.
        /// </summary>
        /// <returns>
        /// True when the merge detected drift - a Removed delta that matched nothing at all, not even
        /// <see cref="DataObjects.Character.RemoveFromPlayerItems"/>'s fuzzy fallback. That means our copy no
        /// longer reflects the client's baseline, so no further delta can reconcile it and the caller should ask
        /// the client for a full save. Callers, not this method, issue that request: this runs off the main
        /// thread in disk mode and must not touch ZNet.
        /// </returns>
        internal static bool MergeDelta(DeltaSummaryUpdate deltaSummary, DataObjects.Character character) {
            bool drifted = false;
            // Apply item deltas
            foreach (ItemDelta delta in deltaSummary.ItemModifications) {
                switch (delta.Op) {
                    case ItemDeltaChangeType.Added:
                        character.PlayerItems.Add(delta.Item);
                        Logger.LogDebug($"Delta: added {delta.Item.prefabName} x{delta.Item.m_stack}.");
                        break;
                    case ItemDeltaChangeType.Removed:
                        if (!character.RemoveFromPlayerItems(delta.Item)) {
                            drifted = true;
                            Logger.LogWarning($"Delta removal for {character.Name} found no match for {delta.Item?.prefabName} x{delta.Item?.m_stack}; our copy has drifted from the client's baseline. Asked for {DescribeForDrift(delta.Item)}; holding {DescribeHeldForDrift(character, delta.Item?.prefabName)}.");
                        }
                        break;
                }
            }
            Logger.LogDebug($"Applied {deltaSummary.ItemModifications.Count} item delta(s) for {character.Name}.");

            // Update custom data
            foreach (string key in deltaSummary.RemovedCustomDataKeys) {
                character.PlayerCustomData.Remove(key);
            }
            foreach (var kvp in deltaSummary.PlayerCustomDataModifications) {
                // A pass-through compat key never legitimately appears in a delta (the client's diff skips
                // it); drop rather than store one arriving from a modified client. Removals are deliberately
                // still applied - removing such a key only helps an older save shed it.
                if (modules.compat.CompatCustomData.IsPassthroughPlayerKey(kvp.Key)) { continue; }
                character.PlayerCustomData[kvp.Key] = kvp.Value;
            }
            Logger.LogDebug($"Updated custom data for {character.Name}.");

            // Update skills and active status effects. Clamp a fabricated jump against the levels we already
            // held for this character before overwriting them - the client reports its own skills, so a
            // modified one can claim any value.
            modules.character.SkillClamp.Apply(deltaSummary.SkillLevels, character.Name);
            character.SkillLevels = deltaSummary.SkillLevels;
            // The reported levels are the only confirmation a restore ever gets - see PendingSkillRestores.
            character.ConsumePendingSkillRestores();
            character.ActiveCharacterEffects = deltaSummary.ActiveCharacterEffects;
            // Null means the sender is not reporting a power (tracking is off, or it predates it) and must leave the
            // stored value alone. Not validated: selecting a power is purely client side, with no RPC to check it
            // against, so the stored value is only ever as good as the client that reported it.
            if (deltaSummary.GuardianPower != null) {
                character.GuardianPower = deltaSummary.GuardianPower;
            }
            // Same null rule. Not validated either: what a player eats is decided entirely on their own machine, and a
            // client that can lie here can eat whatever it likes anyway. What the record buys is the join restore.
            if (deltaSummary.Foods != null) {
                character.Foods = deltaSummary.Foods;
            }

            // Set the connection state (applied before any persistence so internal-storage and disk copies agree)
            character.LastDisconnect = deltaSummary.DisconnectionState;

            return drifted;
        }

        // Every field a removal is matched on, spelled so that the differences which are invisible in a save file
        // are visible here: a null crafter and an empty one print differently, because that exact pair once made
        // every uncrafted stack unmatchable and the log said only "found no match for IronScrap x5". Only ever
        // built on the failure path.
        private static string DescribeForDrift(PackedItem item) {
            if (item == null) { return "<null item>"; }
            string crafter = item.m_crafterName == null ? "null" : $"\"{item.m_crafterName}\"";
            return $"{item.prefabName} x{item.m_stack} (quality {item.m_quality}, variant {item.m_variant}, world level {item.m_worldlevel}, crafter {crafter}/{item.m_crafterID}, {item.m_customdata?.Count ?? 0} custom data key(s))";
        }

        // What we hold under the same prefab name - the near misses, which are what explain a failed match.
        // Capped, because a character can carry a dozen stacks of wood.
        private static string DescribeHeldForDrift(DataObjects.Character character, string prefabName) {
            const int MaxListed = 4;
            List<string> held = new List<string>();
            int total = 0;
            if (character?.PlayerItems != null) {
                foreach (PackedItem item in character.PlayerItems) {
                    if (item == null || item.prefabName != prefabName) { continue; }
                    total++;
                    if (held.Count < MaxListed) { held.Add(DescribeForDrift(item)); }
                }
            }
            if (total == 0) { return "nothing under that name"; }
            return string.Join("; ", held.ToArray()) + (total > MaxListed ? $"; and {total - MaxListed} more" : "");
        }

        // Internal-storage delta persistence — runs on the main thread because it writes the registry ZDO.
        // Disk mode routes deltas through the async CharacterStore instead.
        // Returns true when the merge detected drift and the client should be asked for a full save.
        internal static bool UpdatePlayerSaveWithDeltaData(DeltaSummaryUpdate deltaSummary, DataObjects.Character character) {
            bool drifted = MergeDelta(deltaSummary, character);

            // The registry write and the file copy beside it, which this used to open-code with a synchronous
            // file write. Through WritePlayerCharacterToSave the registry half still happens here, on the main
            // thread as it must, and the file half goes to the background writer like every other save.
            // Routine, like the delta it follows - see LogDeltaReceived.
            WritePlayerCharacterToSave(deltaSummary.HostID, character, routine: true);
            if (Logger.DebugEnabled) { Logger.LogDebug($"Saved delta update for {character.Name}."); }

            return drifted;
        }

        internal static ZPackage SendCharacterAsZpackage(DataObjects.Character chara) {
            string serialChara = CharacterYaml.ToYaml(chara);
            ZPackage package = new ZPackage();
            package.Write(serialChara);
            return package;
        }

        // What a VENFORCE_CHAR payload from the server means. Previously the server said "I have no character
        // for you" by sending an empty ZPackage - which is to say, by saying nothing the client could act on:
        // OnClientReceiveCharacter read straight past the end of it, and SetPlayerCharacter dropped the null.
        // The client could not tell "the server has nothing" from "the answer has not arrived", so it fell back
        // to its own local save file, which on a first join is whatever the player did in a solo world. Naming
        // the three cases explicitly is what makes that distinction expressible.
        internal const string CharPayloadCharacter = "CHAR";
        internal const string CharPayloadNone = "NONE";
        internal const string CharPayloadSanitized = "SANITIZED";
        // The stored character, sent while CatchupOverwriteOnJoin is on or EnableCharacterEnforcement is off:
        // adopt the live player rather than reconciling to it. An older client does not know the tag and reads it
        // as CHAR, which is today's join.
        internal const string CharPayloadCatchUp = "CATCHUP";

        /// <summary>
        /// Builds a tagged server -> client character payload.
        ///
        /// The YAML goes first and the tag last, on purpose: a client running an older build reads only the
        /// first string and gets exactly what it used to get (a character, or "" which deserializes to null and
        /// leaves it behaving as before), while a new client talking to an older server finds no tag and
        /// defaults to CHAR. Neither combination breaks, which matters because the payload rides the connect
        /// handshake.
        /// </summary>
        internal static ZPackage CharacterPayload(string yaml, string kind, DataObjects.Loadout grantedLoadout = null) {
            ZPackage package = new ZPackage();
            package.Write(yaml ?? "");
            package.Write(kind);
            // What this server can be sent, appended last for the same reason the tag is: an older client reads
            // the two strings it knows and never looks further. This is how a client learns it may send deltas
            // in the binary form - see DeltaWire - and it rides every character payload rather than only the
            // connect one, so there is one layout to read instead of two.
            package.Write(DeltaWire.ServerCapabilities());
            // The starter loadout the server has just written into this record, on a SANITIZED push only. After
            // the capabilities for the same reason again. The record alone cannot say which of its items are the
            // kit, and handing over "whatever the record has that the player does not" would also hand back
            // anything moved out of the inventory while the first save was in flight.
            if (grantedLoadout != null) {
                package.Write(DataObjects.yamlserializer.Serialize(grantedLoadout));
            }
            return package;
        }

        /// <summary>
        /// Server -> client character payload, with ConfiscatedItems and SkillReductions withheld.
        ///
        /// The client has no use for the confiscated history (nothing client side reads it) and mirroring it back
        /// on every full push wasted a lot of bandwidth - a real test character carried 239 entries in a 309KB
        /// save, re-sent both directions on join, death, respawn, logout and every full-sync pull. Worse, the
        /// mirror went stale the moment an admin ran /clear or /return, and the client's next push resurrected
        /// what the admin had removed. With the list withheld, a client's ConfiscatedItems only ever holds what it
        /// confiscated this session, which is exactly what MergeConfiscatedItems expects to receive. The
        /// skill-reduction record is withheld for the same reasons; PendingSkillRestores is deliberately NOT,
        /// because the client is what applies it.
        ///
        /// Deliberately NOT folded into SendCharacterAsZpackage: that one also serves client -> server pushes,
        /// which must keep carrying the new confiscations.
        /// </summary>
        internal static ZPackage SendCharacterToClientAsZpackage(DataObjects.Character chara, string kind = CharPayloadCharacter) {
            if (chara == null) { return new ZPackage(); }
            List<PackedItem> held = chara.ConfiscatedItems;
            List<SkillReduction> heldReductions = chara.SkillReductions;
            try {
                chara.ConfiscatedItems = null;
                chara.SkillReductions = null;
                // Tagged so every server -> client character payload carries its kind explicitly. Not tagging
                // would still work (the client defaults an untagged payload to CHAR, for older servers), but
                // leaving one path implicit is how the "silence means no character" ambiguity started.
                return CharacterPayload(CharacterYaml.ToYaml(chara), kind);
            } finally {
                // The caller's object is server-side authoritative state; never leave it stripped.
                chara.ConfiscatedItems = held;
                chara.SkillReductions = heldReductions;
            }
        }

        /// <summary>Same as <see cref="SendCharacterToClientAsZpackage"/> but for a raw YAML string that has not
        /// been parsed yet - used on the connect path, where the store hands back cached/on-disk YAML. Falls back
        /// to the original text if it cannot be parsed, so a corrupt save still reaches the client unchanged
        /// rather than becoming an empty payload.</summary>
        internal static string StripServerOwnedFromYaml(string yaml) {
            if (string.IsNullOrEmpty(yaml)) { return yaml; }
            try {
                DataObjects.Character chara = DataObjects.yamldeserializer.Deserialize<DataObjects.Character>(yaml);
                if (chara == null) { return yaml; }
                chara.ConfiscatedItems = null;
                chara.SkillReductions = null;
                return CharacterYaml.ToYaml(chara);
            } catch (Exception e) {
                Logger.LogWarning($"Could not strip the server-owned lists from a character payload, sending it as-is: {e.Message}");
                return yaml;
            }
        }

        public static ZNetPeer GetPeerByPlatformID(string platformID) {
            foreach (ZNetPeer peer in ZNet.instance.GetPeers()) {
                // PlatformIds.Matches rather than ==: the same account reaches us as both "Steam_7656..." and
                // the bare "7656...", and an admin may type either into a command. An exact compare here silently
                // sent a returned item down the "they are offline" path when the spellings differed.
                if (peer.IsReady() && peer.m_socket != null && PlatformIds.Matches(peer.m_socket.GetHostName(), platformID)) {
                    return peer;
                }
            }

            return null;
        }

        internal static void SetupMainFileWatcher() {
            ConfigFileWatcher.Register(cfg.ConfigFilePath, OnMainConfigFileChanged);
        }

        private static void OnMainConfigFileChanged(string _) {
            if (ZNet.instance == null || ZNet.instance.IsServer() == false) {
                return;
            }
            Logger.LogInfo("Configuration file has been changed, reloading settings.");
            cfg.Reload();
        }

        /// <summary>
        /// Binds a LOCAL (non-synced) string configuration entry. Unlike <see cref="BindServerConfig"/>, this does NOT
        /// set IsAdminOnly, so Jotunn's SynchronizationManager will not push the value to clients. Use for server-only
        /// secrets (e.g. the Discord webhook URL) that must never leave the host.
        /// </summary>
        public static ConfigEntry<string> BindLocalConfig(string catagory, string key, string value, string description, bool advanced = false) {
            return cfg.Bind(catagory, key, value,
                new ConfigDescription(description,
                null,
                new ConfigurationManagerAttributes { IsAdminOnly = false, IsAdvanced = advanced }));
        }

        /// <summary>
        /// Binds a LOCAL (non-synced) bool configuration entry. See the string overload of <see cref="BindLocalConfig"/>.
        /// </summary>
        public static ConfigEntry<bool> BindLocalConfig(string catagory, string key, bool value, string description, bool advanced = false) {
            return cfg.Bind(catagory, key, value,
                new ConfigDescription(description,
                null,
                new ConfigurationManagerAttributes { IsAdminOnly = false, IsAdvanced = advanced }));
        }

        /// <summary>
        /// Binds a server configuration entry for a list of strings with the specified category, key, default value,
        /// and description. This config will be server authoratative, editable by admins.
        /// </summary>
        /// <param name="catagory">The category under which the configuration entry is grouped. Cannot be null or empty.</param>
        /// <param name="key">The unique key identifying the configuration entry within the specified category. Cannot be null or empty.</param>
        /// <param name="value">The default list of strings to use for the configuration entry if no value is set.</param>
        /// <param name="description">A description of the configuration entry, used for documentation and display purposes.</param>
        /// <param name="advanced">Indicates whether the configuration entry is considered advanced. If <see langword="true"/>, the entry may
        /// be hidden from standard configuration views.</param>
        /// <returns>A <see cref="ConfigEntry{List{string}}"/> representing the bound server configuration entry.</returns>
        public static ConfigEntry<List<string>> BindServerConfig(string catagory, string key, List<string> value, string description, bool advanced = false) {
            return cfg.Bind(catagory, key, value,
                new ConfigDescription(description, 
                null,
                new ConfigurationManagerAttributes { IsAdminOnly = true, IsAdvanced = advanced })
                );
        }

        /// <summary>
        /// Helper to bind configs for float types
        /// </summary>
        /// <param name="config_file"></param>
        /// <param name="catagory"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="description"></param>
        /// <param name="advanced"></param>
        /// <param name="valmin"></param>
        /// <param name="valmax"></param>
        /// <returns></returns>
        public static ConfigEntry<float[]> BindServerConfig(string catagory, string key, float[] value, string description, bool advanced = false, float valmin = 0, float valmax = 150) {
            return cfg.Bind(catagory, key, value,
                new ConfigDescription(description,
                new AcceptableValueRange<float>(valmin, valmax),
                new ConfigurationManagerAttributes { IsAdminOnly = true, IsAdvanced = advanced })
                );
        }

        /// <summary>
        ///  Helper to bind configs for bool types
        /// </summary>
        /// <param name="config_file"></param>
        /// <param name="catagory"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="description"></param>
        /// <param name="acceptableValues"></param>>
        /// <param name="advanced"></param>
        /// <returns></returns>
        public static ConfigEntry<bool> BindServerConfig(string catagory, string key, bool value, string description, AcceptableValueBase acceptableValues = null, bool advanced = false) {
            return cfg.Bind(catagory, key, value,
                new ConfigDescription(description,
                    acceptableValues,
                new ConfigurationManagerAttributes { IsAdminOnly = true, IsAdvanced = advanced })
                );
        }

        /// <summary>
        /// Helper to bind configs for int types
        /// </summary>
        /// <param name="config_file"></param>
        /// <param name="catagory"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="description"></param>
        /// <param name="advanced"></param>
        /// <param name="valmin"></param>
        /// <param name="valmax"></param>
        /// <returns></returns>
        public static ConfigEntry<int> BindServerConfig(string catagory, string key, int value, string description, bool advanced = false, int valmin = 0, int valmax = 150) {
            return cfg.Bind(catagory, key, value,
                new ConfigDescription(description,
                new AcceptableValueRange<int>(valmin, valmax),
                new ConfigurationManagerAttributes { IsAdminOnly = true, IsAdvanced = advanced })
                );
        }

        /// <summary>
        /// Helper to bind configs for float types
        /// </summary>
        /// <param name="config_file"></param>
        /// <param name="catagory"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="description"></param>
        /// <param name="advanced"></param>
        /// <param name="valmin"></param>
        /// <param name="valmax"></param>
        /// <returns></returns>
        public static ConfigEntry<float> BindServerConfig(string catagory, string key, float value, string description, bool advanced = false, float valmin = 0, float valmax = 150) {
            return cfg.Bind(catagory, key, value,
                new ConfigDescription(description,
                new AcceptableValueRange<float>(valmin, valmax),
                new ConfigurationManagerAttributes { IsAdminOnly = true, IsAdvanced = advanced })
                );
        }

        /// <summary>
        /// Helper to bind configs for strings
        /// </summary>
        /// <param name="config_file"></param>
        /// <param name="catagory"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="description"></param>
        /// <param name="advanced"></param>
        /// <returns></returns>
        public static ConfigEntry<string> BindServerConfig(string catagory, string key, string value, string description, AcceptableValueList<string> acceptableValues = null, bool advanced = false) {
            return cfg.Bind(catagory, key, value,
                new ConfigDescription(
                    description,
                    acceptableValues,
                new ConfigurationManagerAttributes { IsAdminOnly = true, IsAdvanced = advanced })
                );
        }
    }
}
