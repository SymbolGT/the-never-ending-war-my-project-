using System;
using System.Runtime.InteropServices;
using Cpp2ILInjected;
using Epic.OnlineServices.Achievements;
using Epic.OnlineServices.AntiCheatClient;
using Epic.OnlineServices.AntiCheatCommon;
using Epic.OnlineServices.AntiCheatServer;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.CustomInvites;
using Epic.OnlineServices.Ecom;
using Epic.OnlineServices.Friends;
using Epic.OnlineServices.IntegratedPlatform;
using Epic.OnlineServices.KWS;
using Epic.OnlineServices.Leaderboards;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.Logging;
using Epic.OnlineServices.Metrics;
using Epic.OnlineServices.Mods;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.PlayerDataStorage;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.ProgressionSnapshot;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.RTCAdmin;
using Epic.OnlineServices.RTCAudio;
using Epic.OnlineServices.RTCData;
using Epic.OnlineServices.Reports;
using Epic.OnlineServices.Sanctions;
using Epic.OnlineServices.Sessions;
using Epic.OnlineServices.Stats;
using Epic.OnlineServices.TitleStorage;
using Epic.OnlineServices.UI;
using Epic.OnlineServices.UserInfo;

namespace Epic.OnlineServices;

[Token(Token = "0x200001E")]
public static class Bindings
{
	[PreserveSig]
	[Token(Token = "0x60000C3")]
	[Address(RVA = "0x1B309A0", Offset = "0x1B2C9A0", Length = "0xA4")]
	internal static extern ulong EOS_Achievements_AddNotifyAchievementsUnlocked(IntPtr handle, ref AddNotifyAchievementsUnlockedOptionsInternal options, IntPtr clientData, OnAchievementsUnlockedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60000C4")]
	[Address(RVA = "0x1B30A44", Offset = "0x1B2CA44", Length = "0xA4")]
	internal static extern ulong EOS_Achievements_AddNotifyAchievementsUnlockedV2(IntPtr handle, ref AddNotifyAchievementsUnlockedV2OptionsInternal options, IntPtr clientData, OnAchievementsUnlockedCallbackV2Internal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60000C5")]
	[Address(RVA = "0x1B30AE8", Offset = "0x1B2CAE8", Length = "0x94")]
	internal static extern Result EOS_Achievements_CopyAchievementDefinitionByAchievementId(IntPtr handle, ref CopyAchievementDefinitionByAchievementIdOptionsInternal options, out IntPtr outDefinition);

	[PreserveSig]
	[Token(Token = "0x60000C6")]
	[Address(RVA = "0x1B30B7C", Offset = "0x1B2CB7C", Length = "0x94")]
	internal static extern Result EOS_Achievements_CopyAchievementDefinitionByIndex(IntPtr handle, ref CopyAchievementDefinitionByIndexOptionsInternal options, out IntPtr outDefinition);

	[PreserveSig]
	[Token(Token = "0x60000C7")]
	[Address(RVA = "0x1B30C10", Offset = "0x1B2CC10", Length = "0x94")]
	internal static extern Result EOS_Achievements_CopyAchievementDefinitionV2ByAchievementId(IntPtr handle, ref CopyAchievementDefinitionV2ByAchievementIdOptionsInternal options, out IntPtr outDefinition);

	[PreserveSig]
	[Token(Token = "0x60000C8")]
	[Address(RVA = "0x1B30CA4", Offset = "0x1B2CCA4", Length = "0x94")]
	internal static extern Result EOS_Achievements_CopyAchievementDefinitionV2ByIndex(IntPtr handle, ref CopyAchievementDefinitionV2ByIndexOptionsInternal options, out IntPtr outDefinition);

	[PreserveSig]
	[Token(Token = "0x60000C9")]
	[Address(RVA = "0x1B30D38", Offset = "0x1B2CD38", Length = "0x94")]
	internal static extern Result EOS_Achievements_CopyPlayerAchievementByAchievementId(IntPtr handle, ref CopyPlayerAchievementByAchievementIdOptionsInternal options, out IntPtr outAchievement);

	[PreserveSig]
	[Token(Token = "0x60000CA")]
	[Address(RVA = "0x1B30DCC", Offset = "0x1B2CDCC", Length = "0x94")]
	internal static extern Result EOS_Achievements_CopyPlayerAchievementByIndex(IntPtr handle, ref CopyPlayerAchievementByIndexOptionsInternal options, out IntPtr outAchievement);

	[PreserveSig]
	[Token(Token = "0x60000CB")]
	[Address(RVA = "0x1B30E60", Offset = "0x1B2CE60", Length = "0x94")]
	internal static extern Result EOS_Achievements_CopyUnlockedAchievementByAchievementId(IntPtr handle, ref CopyUnlockedAchievementByAchievementIdOptionsInternal options, out IntPtr outAchievement);

	[PreserveSig]
	[Token(Token = "0x60000CC")]
	[Address(RVA = "0x1B30EF4", Offset = "0x1B2CEF4", Length = "0x94")]
	internal static extern Result EOS_Achievements_CopyUnlockedAchievementByIndex(IntPtr handle, ref CopyUnlockedAchievementByIndexOptionsInternal options, out IntPtr outAchievement);

	[PreserveSig]
	[Token(Token = "0x60000CD")]
	[Address(RVA = "0x1B30F88", Offset = "0x1B2CF88", Length = "0x7C")]
	internal static extern void EOS_Achievements_DefinitionV2_Release(IntPtr achievementDefinition);

	[PreserveSig]
	[Token(Token = "0x60000CE")]
	[Address(RVA = "0x1B31004", Offset = "0x1B2D004", Length = "0x7C")]
	internal static extern void EOS_Achievements_Definition_Release(IntPtr achievementDefinition);

	[PreserveSig]
	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x1B31080", Offset = "0x1B2D080", Length = "0x84")]
	internal static extern uint EOS_Achievements_GetAchievementDefinitionCount(IntPtr handle, ref GetAchievementDefinitionCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x1B31104", Offset = "0x1B2D104", Length = "0x84")]
	internal static extern uint EOS_Achievements_GetPlayerAchievementCount(IntPtr handle, ref GetPlayerAchievementCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x1B31188", Offset = "0x1B2D188", Length = "0x84")]
	internal static extern uint EOS_Achievements_GetUnlockedAchievementCount(IntPtr handle, ref GetUnlockedAchievementCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x1B3120C", Offset = "0x1B2D20C", Length = "0x7C")]
	internal static extern void EOS_Achievements_PlayerAchievement_Release(IntPtr achievement);

	[PreserveSig]
	[Token(Token = "0x60000D3")]
	[Address(RVA = "0x1B31288", Offset = "0x1B2D288", Length = "0xA4")]
	internal static extern void EOS_Achievements_QueryDefinitions(IntPtr handle, ref QueryDefinitionsOptionsInternal options, IntPtr clientData, OnQueryDefinitionsCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60000D4")]
	[Address(RVA = "0x1B3132C", Offset = "0x1B2D32C", Length = "0xA4")]
	internal static extern void EOS_Achievements_QueryPlayerAchievements(IntPtr handle, ref QueryPlayerAchievementsOptionsInternal options, IntPtr clientData, OnQueryPlayerAchievementsCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60000D5")]
	[Address(RVA = "0x1B313D0", Offset = "0x1B2D3D0", Length = "0x84")]
	internal static extern void EOS_Achievements_RemoveNotifyAchievementsUnlocked(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x60000D6")]
	[Address(RVA = "0x1B31454", Offset = "0x1B2D454", Length = "0xA4")]
	internal static extern void EOS_Achievements_UnlockAchievements(IntPtr handle, ref UnlockAchievementsOptionsInternal options, IntPtr clientData, OnUnlockAchievementsCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60000D7")]
	[Address(RVA = "0x1B314F8", Offset = "0x1B2D4F8", Length = "0x7C")]
	internal static extern void EOS_Achievements_UnlockedAchievement_Release(IntPtr achievement);

	[PreserveSig]
	[Token(Token = "0x60000D8")]
	[Address(RVA = "0x1B31574", Offset = "0x1B2D574", Length = "0x94")]
	internal static extern Result EOS_ActiveSession_CopyInfo(IntPtr handle, ref ActiveSessionCopyInfoOptionsInternal options, out IntPtr outActiveSessionInfo);

	[PreserveSig]
	[Token(Token = "0x60000D9")]
	[Address(RVA = "0x1B31608", Offset = "0x1B2D608", Length = "0x84")]
	internal static extern IntPtr EOS_ActiveSession_GetRegisteredPlayerByIndex(IntPtr handle, ref ActiveSessionGetRegisteredPlayerByIndexOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000DA")]
	[Address(RVA = "0x1B3168C", Offset = "0x1B2D68C", Length = "0x84")]
	internal static extern uint EOS_ActiveSession_GetRegisteredPlayerCount(IntPtr handle, ref ActiveSessionGetRegisteredPlayerCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000DB")]
	[Address(RVA = "0x1B31710", Offset = "0x1B2D710", Length = "0x7C")]
	internal static extern void EOS_ActiveSession_Info_Release(IntPtr activeSessionInfo);

	[PreserveSig]
	[Token(Token = "0x60000DC")]
	[Address(RVA = "0x1B3178C", Offset = "0x1B2D78C", Length = "0x7C")]
	internal static extern void EOS_ActiveSession_Release(IntPtr activeSessionHandle);

	[PreserveSig]
	[Token(Token = "0x60000DD")]
	[Address(RVA = "0x1B31808", Offset = "0x1B2D808", Length = "0x84")]
	internal static extern Result EOS_AntiCheatClient_AddExternalIntegrityCatalog(IntPtr handle, ref AddExternalIntegrityCatalogOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000DE")]
	[Address(RVA = "0x1B3188C", Offset = "0x1B2D88C", Length = "0xA4")]
	internal static extern ulong EOS_AntiCheatClient_AddNotifyClientIntegrityViolated(IntPtr handle, ref AddNotifyClientIntegrityViolatedOptionsInternal options, IntPtr clientData, OnClientIntegrityViolatedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60000DF")]
	[Address(RVA = "0x1B31930", Offset = "0x1B2D930", Length = "0xA4")]
	internal static extern ulong EOS_AntiCheatClient_AddNotifyMessageToPeer(IntPtr handle, ref AddNotifyMessageToPeerOptionsInternal options, IntPtr clientData, OnMessageToPeerCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60000E0")]
	[Address(RVA = "0x1B319D4", Offset = "0x1B2D9D4", Length = "0xA4")]
	internal static extern ulong EOS_AntiCheatClient_AddNotifyMessageToServer(IntPtr handle, ref AddNotifyMessageToServerOptionsInternal options, IntPtr clientData, OnMessageToServerCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60000E1")]
	[Address(RVA = "0x1B31A78", Offset = "0x1B2DA78", Length = "0xA4")]
	internal static extern ulong EOS_AntiCheatClient_AddNotifyPeerActionRequired(IntPtr handle, ref AddNotifyPeerActionRequiredOptionsInternal options, IntPtr clientData, OnPeerActionRequiredCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60000E2")]
	[Address(RVA = "0x1B31B1C", Offset = "0x1B2DB1C", Length = "0xA4")]
	internal static extern ulong EOS_AntiCheatClient_AddNotifyPeerAuthStatusChanged(IntPtr handle, ref AddNotifyPeerAuthStatusChangedOptionsInternal options, IntPtr clientData, OnPeerAuthStatusChangedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60000E3")]
	[Address(RVA = "0x1B31BC0", Offset = "0x1B2DBC0", Length = "0x84")]
	internal static extern Result EOS_AntiCheatClient_BeginSession(IntPtr handle, ref Epic.OnlineServices.AntiCheatClient.BeginSessionOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000E4")]
	[Address(RVA = "0x1B31C44", Offset = "0x1B2DC44", Length = "0x84")]
	internal static extern Result EOS_AntiCheatClient_EndSession(IntPtr handle, ref Epic.OnlineServices.AntiCheatClient.EndSessionOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000E5")]
	[Address(RVA = "0x1B31CC8", Offset = "0x1B2DCC8", Length = "0x94")]
	internal static extern Result EOS_AntiCheatClient_GetModuleBuildId(IntPtr handle, ref GetModuleBuildIdOptionsInternal options, out uint outModuleBuildId);

	[PreserveSig]
	[Token(Token = "0x60000E6")]
	[Address(RVA = "0x1B31D5C", Offset = "0x1B2DD5C", Length = "0x9C")]
	internal static extern Result EOS_AntiCheatClient_GetPersistentSetting(IntPtr handle, ref GetPersistentSettingOptionsInternal options, out PersistentSettingValueInternal outValue, IntPtr outValueStringBuffer);

	[PreserveSig]
	[Token(Token = "0x60000E7")]
	[Address(RVA = "0x1B31DF8", Offset = "0x1B2DDF8", Length = "0x94")]
	internal static extern Result EOS_AntiCheatClient_GetProtectMessageOutputLength(IntPtr handle, ref Epic.OnlineServices.AntiCheatClient.GetProtectMessageOutputLengthOptionsInternal options, out uint outBufferSizeBytes);

	[PreserveSig]
	[Token(Token = "0x60000E8")]
	[Address(RVA = "0x1B31E8C", Offset = "0x1B2DE8C", Length = "0x94")]
	internal static extern Result EOS_AntiCheatClient_GetSystemConfig(IntPtr handle, ref GetSystemConfigOptionsInternal options, out AntiCheatCommonClientSystemConfig outSystemConfig);

	[PreserveSig]
	[Token(Token = "0x60000E9")]
	[Address(RVA = "0x1B31F20", Offset = "0x1B2DF20", Length = "0x9C")]
	internal static extern Result EOS_AntiCheatClient_GetSystemRequirementStatus(IntPtr handle, ref GetSystemRequirementStatusOptionsInternal options, out AntiCheatClientSystemRequirementStatus outRequirementStatus, IntPtr outReason);

	[PreserveSig]
	[Token(Token = "0x60000EA")]
	[Address(RVA = "0x1B31FBC", Offset = "0x1B2DFBC", Length = "0x9C")]
	internal static extern Result EOS_AntiCheatClient_PollStatus(IntPtr handle, ref PollStatusOptionsInternal options, out AntiCheatClientViolationType outViolationType, IntPtr outMessage);

	[PreserveSig]
	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x1B32058", Offset = "0x1B2E058", Length = "0x9C")]
	internal static extern Result EOS_AntiCheatClient_ProtectMessage(IntPtr handle, ref Epic.OnlineServices.AntiCheatClient.ProtectMessageOptionsInternal options, IntPtr outBuffer, out uint outBytesWritten);

	[PreserveSig]
	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x1B320F4", Offset = "0x1B2E0F4", Length = "0x84")]
	internal static extern Result EOS_AntiCheatClient_ReceiveMessageFromPeer(IntPtr handle, ref ReceiveMessageFromPeerOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000ED")]
	[Address(RVA = "0x1B32178", Offset = "0x1B2E178", Length = "0x84")]
	internal static extern Result EOS_AntiCheatClient_ReceiveMessageFromServer(IntPtr handle, ref ReceiveMessageFromServerOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000EE")]
	[Address(RVA = "0x1B321FC", Offset = "0x1B2E1FC", Length = "0x84")]
	internal static extern Result EOS_AntiCheatClient_RegisterPeer(IntPtr handle, ref RegisterPeerOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000EF")]
	[Address(RVA = "0x1B32280", Offset = "0x1B2E280", Length = "0x84")]
	internal static extern void EOS_AntiCheatClient_RemoveNotifyClientIntegrityViolated(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60000F0")]
	[Address(RVA = "0x1B32304", Offset = "0x1B2E304", Length = "0x84")]
	internal static extern void EOS_AntiCheatClient_RemoveNotifyMessageToPeer(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60000F1")]
	[Address(RVA = "0x1B32388", Offset = "0x1B2E388", Length = "0x84")]
	internal static extern void EOS_AntiCheatClient_RemoveNotifyMessageToServer(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60000F2")]
	[Address(RVA = "0x1B3240C", Offset = "0x1B2E40C", Length = "0x84")]
	internal static extern void EOS_AntiCheatClient_RemoveNotifyPeerActionRequired(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60000F3")]
	[Address(RVA = "0x1B32490", Offset = "0x1B2E490", Length = "0x84")]
	internal static extern void EOS_AntiCheatClient_RemoveNotifyPeerAuthStatusChanged(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60000F4")]
	[Address(RVA = "0x1B32514", Offset = "0x1B2E514", Length = "0x84")]
	internal static extern Result EOS_AntiCheatClient_Reserved02(IntPtr handle, ref Reserved02OptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000F5")]
	[Address(RVA = "0x1B32598", Offset = "0x1B2E598", Length = "0x84")]
	internal static extern Result EOS_AntiCheatClient_SetPersistentSetting(IntPtr handle, ref SetPersistentSettingOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000F6")]
	[Address(RVA = "0x1B3261C", Offset = "0x1B2E61C", Length = "0x9C")]
	internal static extern Result EOS_AntiCheatClient_UnprotectMessage(IntPtr handle, ref Epic.OnlineServices.AntiCheatClient.UnprotectMessageOptionsInternal options, IntPtr outBuffer, out uint outBytesWritten);

	[PreserveSig]
	[Token(Token = "0x60000F7")]
	[Address(RVA = "0x1B326B8", Offset = "0x1B2E6B8", Length = "0x84")]
	internal static extern Result EOS_AntiCheatClient_UnregisterPeer(IntPtr handle, ref UnregisterPeerOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000F8")]
	[Address(RVA = "0x1B3273C", Offset = "0x1B2E73C", Length = "0xA4")]
	internal static extern ulong EOS_AntiCheatServer_AddNotifyClientActionRequired(IntPtr handle, ref AddNotifyClientActionRequiredOptionsInternal options, IntPtr clientData, OnClientActionRequiredCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60000F9")]
	[Address(RVA = "0x1B327E0", Offset = "0x1B2E7E0", Length = "0xA4")]
	internal static extern ulong EOS_AntiCheatServer_AddNotifyClientAuthStatusChanged(IntPtr handle, ref AddNotifyClientAuthStatusChangedOptionsInternal options, IntPtr clientData, OnClientAuthStatusChangedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60000FA")]
	[Address(RVA = "0x1B32884", Offset = "0x1B2E884", Length = "0xA4")]
	internal static extern ulong EOS_AntiCheatServer_AddNotifyMessageToClient(IntPtr handle, ref AddNotifyMessageToClientOptionsInternal options, IntPtr clientData, OnMessageToClientCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x1B32928", Offset = "0x1B2E928", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_BeginSession(IntPtr handle, ref Epic.OnlineServices.AntiCheatServer.BeginSessionOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x1B329AC", Offset = "0x1B2E9AC", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_EndSession(IntPtr handle, ref Epic.OnlineServices.AntiCheatServer.EndSessionOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000FD")]
	[Address(RVA = "0x1B32A30", Offset = "0x1B2EA30", Length = "0x94")]
	internal static extern Result EOS_AntiCheatServer_GetProtectMessageOutputLength(IntPtr handle, ref Epic.OnlineServices.AntiCheatServer.GetProtectMessageOutputLengthOptionsInternal options, out uint outBufferSizeBytes);

	[PreserveSig]
	[Token(Token = "0x60000FE")]
	[Address(RVA = "0x1B32AC4", Offset = "0x1B2EAC4", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_LogEvent(IntPtr handle, ref LogEventOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60000FF")]
	[Address(RVA = "0x1B32B48", Offset = "0x1B2EB48", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_LogGameRoundEnd(IntPtr handle, ref LogGameRoundEndOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000100")]
	[Address(RVA = "0x1B32BCC", Offset = "0x1B2EBCC", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_LogGameRoundStart(IntPtr handle, ref LogGameRoundStartOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000101")]
	[Address(RVA = "0x1B32C50", Offset = "0x1B2EC50", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_LogPlayerDespawn(IntPtr handle, ref LogPlayerDespawnOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000102")]
	[Address(RVA = "0x1B32CD4", Offset = "0x1B2ECD4", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_LogPlayerRevive(IntPtr handle, ref LogPlayerReviveOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000103")]
	[Address(RVA = "0x1B32D58", Offset = "0x1B2ED58", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_LogPlayerSpawn(IntPtr handle, ref LogPlayerSpawnOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000104")]
	[Address(RVA = "0x1B32DDC", Offset = "0x1B2EDDC", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_LogPlayerTakeDamage(IntPtr handle, ref LogPlayerTakeDamageOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000105")]
	[Address(RVA = "0x1B32E60", Offset = "0x1B2EE60", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_LogPlayerTick(IntPtr handle, ref LogPlayerTickOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000106")]
	[Address(RVA = "0x1B32EE4", Offset = "0x1B2EEE4", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_LogPlayerUseAbility(IntPtr handle, ref LogPlayerUseAbilityOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000107")]
	[Address(RVA = "0x1B32F68", Offset = "0x1B2EF68", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_LogPlayerUseWeapon(IntPtr handle, ref LogPlayerUseWeaponOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000108")]
	[Address(RVA = "0x1B32FEC", Offset = "0x1B2EFEC", Length = "0x9C")]
	internal static extern Result EOS_AntiCheatServer_ProtectMessage(IntPtr handle, ref Epic.OnlineServices.AntiCheatServer.ProtectMessageOptionsInternal options, IntPtr outBuffer, out uint outBytesWritten);

	[PreserveSig]
	[Token(Token = "0x6000109")]
	[Address(RVA = "0x1B33088", Offset = "0x1B2F088", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_ReceiveMessageFromClient(IntPtr handle, ref ReceiveMessageFromClientOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600010A")]
	[Address(RVA = "0x1B3310C", Offset = "0x1B2F10C", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_RegisterClient(IntPtr handle, ref RegisterClientOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600010B")]
	[Address(RVA = "0x1B33190", Offset = "0x1B2F190", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_RegisterEvent(IntPtr handle, ref RegisterEventOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600010C")]
	[Address(RVA = "0x1B33214", Offset = "0x1B2F214", Length = "0x84")]
	internal static extern void EOS_AntiCheatServer_RemoveNotifyClientActionRequired(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x600010D")]
	[Address(RVA = "0x1B33298", Offset = "0x1B2F298", Length = "0x84")]
	internal static extern void EOS_AntiCheatServer_RemoveNotifyClientAuthStatusChanged(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x600010E")]
	[Address(RVA = "0x1B3331C", Offset = "0x1B2F31C", Length = "0x84")]
	internal static extern void EOS_AntiCheatServer_RemoveNotifyMessageToClient(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x600010F")]
	[Address(RVA = "0x1B333A0", Offset = "0x1B2F3A0", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_SetClientDetails(IntPtr handle, ref SetClientDetailsOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000110")]
	[Address(RVA = "0x1B33424", Offset = "0x1B2F424", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_SetClientNetworkState(IntPtr handle, ref SetClientNetworkStateOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000111")]
	[Address(RVA = "0x1B334A8", Offset = "0x1B2F4A8", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_SetGameSessionId(IntPtr handle, ref SetGameSessionIdOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000112")]
	[Address(RVA = "0x1B3352C", Offset = "0x1B2F52C", Length = "0x9C")]
	internal static extern Result EOS_AntiCheatServer_UnprotectMessage(IntPtr handle, ref Epic.OnlineServices.AntiCheatServer.UnprotectMessageOptionsInternal options, IntPtr outBuffer, out uint outBytesWritten);

	[PreserveSig]
	[Token(Token = "0x6000113")]
	[Address(RVA = "0x1B335C8", Offset = "0x1B2F5C8", Length = "0x84")]
	internal static extern Result EOS_AntiCheatServer_UnregisterClient(IntPtr handle, ref UnregisterClientOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000114")]
	[Address(RVA = "0x1B3364C", Offset = "0x1B2F64C", Length = "0xA4")]
	internal static extern ulong EOS_Auth_AddNotifyLoginStatusChanged(IntPtr handle, ref Epic.OnlineServices.Auth.AddNotifyLoginStatusChangedOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Auth.OnLoginStatusChangedCallbackInternal notification);

	[PreserveSig]
	[Token(Token = "0x6000115")]
	[Address(RVA = "0x1B336F0", Offset = "0x1B2F6F0", Length = "0xA4")]
	internal static extern void EOS_Auth_CancelLogin(IntPtr handle, ref CancelLoginOptionsInternal options, IntPtr clientData, OnCancelLoginCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000116")]
	[Address(RVA = "0x1B33794", Offset = "0x1B2F794", Length = "0x94")]
	internal static extern Result EOS_Auth_CopyIdToken(IntPtr handle, ref Epic.OnlineServices.Auth.CopyIdTokenOptionsInternal options, out IntPtr outIdToken);

	[PreserveSig]
	[Token(Token = "0x6000117")]
	[Address(RVA = "0x1B33828", Offset = "0x1B2F828", Length = "0x9C")]
	internal static extern Result EOS_Auth_CopyUserAuthToken(IntPtr handle, ref CopyUserAuthTokenOptionsInternal options, IntPtr localUserId, out IntPtr outUserAuthToken);

	[PreserveSig]
	[Token(Token = "0x6000118")]
	[Address(RVA = "0x1B338C4", Offset = "0x1B2F8C4", Length = "0xA4")]
	internal static extern void EOS_Auth_DeletePersistentAuth(IntPtr handle, ref DeletePersistentAuthOptionsInternal options, IntPtr clientData, OnDeletePersistentAuthCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000119")]
	[Address(RVA = "0x1B33968", Offset = "0x1B2F968", Length = "0x84")]
	internal static extern IntPtr EOS_Auth_GetLoggedInAccountByIndex(IntPtr handle, int index);

	[PreserveSig]
	[Token(Token = "0x600011A")]
	[Address(RVA = "0x1B339EC", Offset = "0x1B2F9EC", Length = "0x7C")]
	internal static extern int EOS_Auth_GetLoggedInAccountsCount(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600011B")]
	[Address(RVA = "0x1B33A68", Offset = "0x1B2FA68", Length = "0x84")]
	internal static extern LoginStatus EOS_Auth_GetLoginStatus(IntPtr handle, IntPtr localUserId);

	[PreserveSig]
	[Token(Token = "0x600011C")]
	[Address(RVA = "0x1B33AEC", Offset = "0x1B2FAEC", Length = "0x94")]
	internal static extern IntPtr EOS_Auth_GetMergedAccountByIndex(IntPtr handle, IntPtr localUserId, uint index);

	[PreserveSig]
	[Token(Token = "0x600011D")]
	[Address(RVA = "0x1B33B80", Offset = "0x1B2FB80", Length = "0x84")]
	internal static extern uint EOS_Auth_GetMergedAccountsCount(IntPtr handle, IntPtr localUserId);

	[PreserveSig]
	[Token(Token = "0x600011E")]
	[Address(RVA = "0x1B33C04", Offset = "0x1B2FC04", Length = "0x94")]
	internal static extern Result EOS_Auth_GetSelectedAccountId(IntPtr handle, IntPtr localUserId, out IntPtr outSelectedAccountId);

	[PreserveSig]
	[Token(Token = "0x600011F")]
	[Address(RVA = "0x1B33C98", Offset = "0x1B2FC98", Length = "0x7C")]
	internal static extern void EOS_Auth_IdToken_Release(IntPtr idToken);

	[PreserveSig]
	[Token(Token = "0x6000120")]
	[Address(RVA = "0x1B33D14", Offset = "0x1B2FD14", Length = "0xA4")]
	internal static extern void EOS_Auth_LinkAccount(IntPtr handle, ref Epic.OnlineServices.Auth.LinkAccountOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Auth.OnLinkAccountCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000121")]
	[Address(RVA = "0x1B33DB8", Offset = "0x1B2FDB8", Length = "0xA4")]
	internal static extern void EOS_Auth_Login(IntPtr handle, ref Epic.OnlineServices.Auth.LoginOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Auth.OnLoginCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000122")]
	[Address(RVA = "0x1B33E5C", Offset = "0x1B2FE5C", Length = "0xA4")]
	internal static extern void EOS_Auth_Logout(IntPtr handle, ref Epic.OnlineServices.Auth.LogoutOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Auth.OnLogoutCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000123")]
	[Address(RVA = "0x1B33F00", Offset = "0x1B2FF00", Length = "0xA4")]
	internal static extern void EOS_Auth_QueryIdToken(IntPtr handle, ref QueryIdTokenOptionsInternal options, IntPtr clientData, OnQueryIdTokenCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000124")]
	[Address(RVA = "0x1B33FA4", Offset = "0x1B2FFA4", Length = "0x84")]
	internal static extern void EOS_Auth_RemoveNotifyLoginStatusChanged(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000125")]
	[Address(RVA = "0x1B34028", Offset = "0x1B30028", Length = "0x7C")]
	internal static extern void EOS_Auth_Token_Release(IntPtr authToken);

	[PreserveSig]
	[Token(Token = "0x6000126")]
	[Address(RVA = "0x1B340A4", Offset = "0x1B300A4", Length = "0xA4")]
	internal static extern void EOS_Auth_VerifyIdToken(IntPtr handle, ref Epic.OnlineServices.Auth.VerifyIdTokenOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Auth.OnVerifyIdTokenCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000127")]
	[Address(RVA = "0x1B34148", Offset = "0x1B30148", Length = "0xA4")]
	internal static extern void EOS_Auth_VerifyUserAuth(IntPtr handle, ref VerifyUserAuthOptionsInternal options, IntPtr clientData, OnVerifyUserAuthCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000128")]
	[Address(RVA = "0x1B341EC", Offset = "0x1B301EC", Length = "0x9C")]
	internal static extern Result EOS_ByteArray_ToString(IntPtr byteArray, uint length, IntPtr outBuffer, ref uint inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x6000129")]
	[Address(RVA = "0x1B34288", Offset = "0x1B30288", Length = "0xA4")]
	internal static extern ulong EOS_Connect_AddNotifyAuthExpiration(IntPtr handle, ref AddNotifyAuthExpirationOptionsInternal options, IntPtr clientData, OnAuthExpirationCallbackInternal notification);

	[PreserveSig]
	[Token(Token = "0x600012A")]
	[Address(RVA = "0x1B3432C", Offset = "0x1B3032C", Length = "0xA4")]
	internal static extern ulong EOS_Connect_AddNotifyLoginStatusChanged(IntPtr handle, ref Epic.OnlineServices.Connect.AddNotifyLoginStatusChangedOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Connect.OnLoginStatusChangedCallbackInternal notification);

	[PreserveSig]
	[Token(Token = "0x600012B")]
	[Address(RVA = "0x1B343D0", Offset = "0x1B303D0", Length = "0x94")]
	internal static extern Result EOS_Connect_CopyIdToken(IntPtr handle, ref Epic.OnlineServices.Connect.CopyIdTokenOptionsInternal options, out IntPtr outIdToken);

	[PreserveSig]
	[Token(Token = "0x600012C")]
	[Address(RVA = "0x1B34464", Offset = "0x1B30464", Length = "0x94")]
	internal static extern Result EOS_Connect_CopyProductUserExternalAccountByAccountId(IntPtr handle, ref CopyProductUserExternalAccountByAccountIdOptionsInternal options, out IntPtr outExternalAccountInfo);

	[PreserveSig]
	[Token(Token = "0x600012D")]
	[Address(RVA = "0x1B344F8", Offset = "0x1B304F8", Length = "0x94")]
	internal static extern Result EOS_Connect_CopyProductUserExternalAccountByAccountType(IntPtr handle, ref CopyProductUserExternalAccountByAccountTypeOptionsInternal options, out IntPtr outExternalAccountInfo);

	[PreserveSig]
	[Token(Token = "0x600012E")]
	[Address(RVA = "0x1B3458C", Offset = "0x1B3058C", Length = "0x94")]
	internal static extern Result EOS_Connect_CopyProductUserExternalAccountByIndex(IntPtr handle, ref CopyProductUserExternalAccountByIndexOptionsInternal options, out IntPtr outExternalAccountInfo);

	[PreserveSig]
	[Token(Token = "0x600012F")]
	[Address(RVA = "0x1B34620", Offset = "0x1B30620", Length = "0x94")]
	internal static extern Result EOS_Connect_CopyProductUserInfo(IntPtr handle, ref CopyProductUserInfoOptionsInternal options, out IntPtr outExternalAccountInfo);

	[PreserveSig]
	[Token(Token = "0x6000130")]
	[Address(RVA = "0x1B346B4", Offset = "0x1B306B4", Length = "0xA4")]
	internal static extern void EOS_Connect_CreateDeviceId(IntPtr handle, ref CreateDeviceIdOptionsInternal options, IntPtr clientData, OnCreateDeviceIdCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000131")]
	[Address(RVA = "0x1B34758", Offset = "0x1B30758", Length = "0xA4")]
	internal static extern void EOS_Connect_CreateUser(IntPtr handle, ref Epic.OnlineServices.Connect.CreateUserOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Connect.OnCreateUserCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000132")]
	[Address(RVA = "0x1B347FC", Offset = "0x1B307FC", Length = "0xA4")]
	internal static extern void EOS_Connect_DeleteDeviceId(IntPtr handle, ref DeleteDeviceIdOptionsInternal options, IntPtr clientData, OnDeleteDeviceIdCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000133")]
	[Address(RVA = "0x1B348A0", Offset = "0x1B308A0", Length = "0x7C")]
	internal static extern void EOS_Connect_ExternalAccountInfo_Release(IntPtr externalAccountInfo);

	[PreserveSig]
	[Token(Token = "0x6000134")]
	[Address(RVA = "0x1B3491C", Offset = "0x1B3091C", Length = "0x84")]
	internal static extern IntPtr EOS_Connect_GetExternalAccountMapping(IntPtr handle, ref GetExternalAccountMappingsOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000135")]
	[Address(RVA = "0x1B349A0", Offset = "0x1B309A0", Length = "0x84")]
	internal static extern IntPtr EOS_Connect_GetLoggedInUserByIndex(IntPtr handle, int index);

	[PreserveSig]
	[Token(Token = "0x6000136")]
	[Address(RVA = "0x1B34A24", Offset = "0x1B30A24", Length = "0x7C")]
	internal static extern int EOS_Connect_GetLoggedInUsersCount(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000137")]
	[Address(RVA = "0x1B34AA0", Offset = "0x1B30AA0", Length = "0x84")]
	internal static extern LoginStatus EOS_Connect_GetLoginStatus(IntPtr handle, IntPtr localUserId);

	[PreserveSig]
	[Token(Token = "0x6000138")]
	[Address(RVA = "0x1B34B24", Offset = "0x1B30B24", Length = "0x84")]
	internal static extern uint EOS_Connect_GetProductUserExternalAccountCount(IntPtr handle, ref GetProductUserExternalAccountCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000139")]
	[Address(RVA = "0x1B34BA8", Offset = "0x1B30BA8", Length = "0x9C")]
	internal static extern Result EOS_Connect_GetProductUserIdMapping(IntPtr handle, ref GetProductUserIdMappingOptionsInternal options, IntPtr outBuffer, ref int inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x600013A")]
	[Address(RVA = "0x1B34C44", Offset = "0x1B30C44", Length = "0x7C")]
	internal static extern void EOS_Connect_IdToken_Release(IntPtr idToken);

	[PreserveSig]
	[Token(Token = "0x600013B")]
	[Address(RVA = "0x1B34CC0", Offset = "0x1B30CC0", Length = "0xA4")]
	internal static extern void EOS_Connect_LinkAccount(IntPtr handle, ref Epic.OnlineServices.Connect.LinkAccountOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Connect.OnLinkAccountCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600013C")]
	[Address(RVA = "0x1B34D64", Offset = "0x1B30D64", Length = "0xA4")]
	internal static extern void EOS_Connect_Login(IntPtr handle, ref Epic.OnlineServices.Connect.LoginOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Connect.OnLoginCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600013D")]
	[Address(RVA = "0x1B34E08", Offset = "0x1B30E08", Length = "0xA4")]
	internal static extern void EOS_Connect_Logout(IntPtr handle, ref Epic.OnlineServices.Connect.LogoutOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Connect.OnLogoutCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600013E")]
	[Address(RVA = "0x1B34EAC", Offset = "0x1B30EAC", Length = "0xA4")]
	internal static extern void EOS_Connect_QueryExternalAccountMappings(IntPtr handle, ref QueryExternalAccountMappingsOptionsInternal options, IntPtr clientData, OnQueryExternalAccountMappingsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600013F")]
	[Address(RVA = "0x1B34F50", Offset = "0x1B30F50", Length = "0xA4")]
	internal static extern void EOS_Connect_QueryProductUserIdMappings(IntPtr handle, ref QueryProductUserIdMappingsOptionsInternal options, IntPtr clientData, OnQueryProductUserIdMappingsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000140")]
	[Address(RVA = "0x1B34FF4", Offset = "0x1B30FF4", Length = "0x84")]
	internal static extern void EOS_Connect_RemoveNotifyAuthExpiration(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000141")]
	[Address(RVA = "0x1B35078", Offset = "0x1B31078", Length = "0x84")]
	internal static extern void EOS_Connect_RemoveNotifyLoginStatusChanged(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000142")]
	[Address(RVA = "0x1B350FC", Offset = "0x1B310FC", Length = "0xA4")]
	internal static extern void EOS_Connect_TransferDeviceIdAccount(IntPtr handle, ref TransferDeviceIdAccountOptionsInternal options, IntPtr clientData, OnTransferDeviceIdAccountCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000143")]
	[Address(RVA = "0x1B351A0", Offset = "0x1B311A0", Length = "0xA4")]
	internal static extern void EOS_Connect_UnlinkAccount(IntPtr handle, ref UnlinkAccountOptionsInternal options, IntPtr clientData, OnUnlinkAccountCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000144")]
	[Address(RVA = "0x1B35244", Offset = "0x1B31244", Length = "0xA4")]
	internal static extern void EOS_Connect_VerifyIdToken(IntPtr handle, ref Epic.OnlineServices.Connect.VerifyIdTokenOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Connect.OnVerifyIdTokenCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000145")]
	[Address(RVA = "0x1B352E8", Offset = "0x1B312E8", Length = "0x94")]
	internal static extern Result EOS_ContinuanceToken_ToString(IntPtr continuanceToken, IntPtr outBuffer, ref int inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x6000146")]
	[Address(RVA = "0x1B3537C", Offset = "0x1B3137C", Length = "0xA4")]
	internal static extern void EOS_CustomInvites_AcceptRequestToJoin(IntPtr handle, ref AcceptRequestToJoinOptionsInternal options, IntPtr clientData, OnAcceptRequestToJoinCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000147")]
	[Address(RVA = "0x1B35420", Offset = "0x1B31420", Length = "0xA4")]
	internal static extern ulong EOS_CustomInvites_AddNotifyCustomInviteAccepted(IntPtr handle, ref AddNotifyCustomInviteAcceptedOptionsInternal options, IntPtr clientData, OnCustomInviteAcceptedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x6000148")]
	[Address(RVA = "0x1B354C4", Offset = "0x1B314C4", Length = "0xA4")]
	internal static extern ulong EOS_CustomInvites_AddNotifyCustomInviteReceived(IntPtr handle, ref AddNotifyCustomInviteReceivedOptionsInternal options, IntPtr clientData, OnCustomInviteReceivedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x6000149")]
	[Address(RVA = "0x1B35568", Offset = "0x1B31568", Length = "0xA4")]
	internal static extern ulong EOS_CustomInvites_AddNotifyCustomInviteRejected(IntPtr handle, ref AddNotifyCustomInviteRejectedOptionsInternal options, IntPtr clientData, OnCustomInviteRejectedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x600014A")]
	[Address(RVA = "0x1B3560C", Offset = "0x1B3160C", Length = "0xA4")]
	internal static extern ulong EOS_CustomInvites_AddNotifyRequestToJoinAccepted(IntPtr handle, ref AddNotifyRequestToJoinAcceptedOptionsInternal options, IntPtr clientData, OnRequestToJoinAcceptedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x600014B")]
	[Address(RVA = "0x1B356B0", Offset = "0x1B316B0", Length = "0xA4")]
	internal static extern ulong EOS_CustomInvites_AddNotifyRequestToJoinReceived(IntPtr handle, ref AddNotifyRequestToJoinReceivedOptionsInternal options, IntPtr clientData, OnRequestToJoinReceivedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x600014C")]
	[Address(RVA = "0x1B35754", Offset = "0x1B31754", Length = "0xA4")]
	internal static extern ulong EOS_CustomInvites_AddNotifyRequestToJoinRejected(IntPtr handle, ref AddNotifyRequestToJoinRejectedOptionsInternal options, IntPtr clientData, OnRequestToJoinRejectedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x600014D")]
	[Address(RVA = "0x1B357F8", Offset = "0x1B317F8", Length = "0xA4")]
	internal static extern ulong EOS_CustomInvites_AddNotifyRequestToJoinResponseReceived(IntPtr handle, ref AddNotifyRequestToJoinResponseReceivedOptionsInternal options, IntPtr clientData, OnRequestToJoinResponseReceivedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x600014E")]
	[Address(RVA = "0x1B3589C", Offset = "0x1B3189C", Length = "0xA4")]
	internal static extern ulong EOS_CustomInvites_AddNotifySendCustomNativeInviteRequested(IntPtr handle, ref AddNotifySendCustomNativeInviteRequestedOptionsInternal options, IntPtr clientData, OnSendCustomNativeInviteRequestedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x600014F")]
	[Address(RVA = "0x1B35940", Offset = "0x1B31940", Length = "0x84")]
	internal static extern Result EOS_CustomInvites_DisableRequestToJoin(IntPtr handle, ref DisableRequestToJoinOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000150")]
	[Address(RVA = "0x1B359C4", Offset = "0x1B319C4", Length = "0x84")]
	internal static extern Result EOS_CustomInvites_FinalizeInvite(IntPtr handle, ref FinalizeInviteOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000151")]
	[Address(RVA = "0x1B35A48", Offset = "0x1B31A48", Length = "0xA4")]
	internal static extern void EOS_CustomInvites_RejectRequestToJoin(IntPtr handle, ref RejectRequestToJoinOptionsInternal options, IntPtr clientData, OnRejectRequestToJoinCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000152")]
	[Address(RVA = "0x1B35AEC", Offset = "0x1B31AEC", Length = "0x84")]
	internal static extern void EOS_CustomInvites_RemoveNotifyCustomInviteAccepted(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000153")]
	[Address(RVA = "0x1B35B70", Offset = "0x1B31B70", Length = "0x84")]
	internal static extern void EOS_CustomInvites_RemoveNotifyCustomInviteReceived(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000154")]
	[Address(RVA = "0x1B35BF4", Offset = "0x1B31BF4", Length = "0x84")]
	internal static extern void EOS_CustomInvites_RemoveNotifyCustomInviteRejected(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000155")]
	[Address(RVA = "0x1B35C78", Offset = "0x1B31C78", Length = "0x84")]
	internal static extern void EOS_CustomInvites_RemoveNotifyRequestToJoinAccepted(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000156")]
	[Address(RVA = "0x1B35CFC", Offset = "0x1B31CFC", Length = "0x84")]
	internal static extern void EOS_CustomInvites_RemoveNotifyRequestToJoinReceived(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000157")]
	[Address(RVA = "0x1B35D80", Offset = "0x1B31D80", Length = "0x84")]
	internal static extern void EOS_CustomInvites_RemoveNotifyRequestToJoinRejected(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000158")]
	[Address(RVA = "0x1B35E04", Offset = "0x1B31E04", Length = "0x84")]
	internal static extern void EOS_CustomInvites_RemoveNotifyRequestToJoinResponseReceived(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000159")]
	[Address(RVA = "0x1B35E88", Offset = "0x1B31E88", Length = "0x84")]
	internal static extern void EOS_CustomInvites_RemoveNotifySendCustomNativeInviteRequested(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x600015A")]
	[Address(RVA = "0x1B35F0C", Offset = "0x1B31F0C", Length = "0xA4")]
	internal static extern void EOS_CustomInvites_SendCustomInvite(IntPtr handle, ref SendCustomInviteOptionsInternal options, IntPtr clientData, OnSendCustomInviteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600015B")]
	[Address(RVA = "0x1B35FB0", Offset = "0x1B31FB0", Length = "0xA4")]
	internal static extern void EOS_CustomInvites_SendRequestToJoin(IntPtr handle, ref SendRequestToJoinOptionsInternal options, IntPtr clientData, OnSendRequestToJoinCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600015C")]
	[Address(RVA = "0x1B36054", Offset = "0x1B32054", Length = "0x84")]
	internal static extern Result EOS_CustomInvites_SetCustomInvite(IntPtr handle, ref SetCustomInviteOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600015D")]
	[Address(RVA = "0x1B360D8", Offset = "0x1B320D8", Length = "0x7C")]
	internal static extern IntPtr EOS_EApplicationStatus_ToString(ApplicationStatus applicationStatus);

	[PreserveSig]
	[Token(Token = "0x600015E")]
	[Address(RVA = "0x1B36154", Offset = "0x1B32154", Length = "0x7C")]
	internal static extern IntPtr EOS_ENetworkStatus_ToString(NetworkStatus networkStatus);

	[PreserveSig]
	[Token(Token = "0x600015F")]
	[Address(RVA = "0x1B361D0", Offset = "0x1B321D0", Length = "0x7C")]
	internal static extern int EOS_EResult_IsOperationComplete(Result result);

	[PreserveSig]
	[Token(Token = "0x6000160")]
	[Address(RVA = "0x1B3624C", Offset = "0x1B3224C", Length = "0x7C")]
	internal static extern IntPtr EOS_EResult_ToString(Result result);

	[PreserveSig]
	[Token(Token = "0x6000161")]
	[Address(RVA = "0x1B362C8", Offset = "0x1B322C8", Length = "0x7C")]
	internal static extern void EOS_Ecom_CatalogItem_Release(IntPtr catalogItem);

	[PreserveSig]
	[Token(Token = "0x6000162")]
	[Address(RVA = "0x1B36344", Offset = "0x1B32344", Length = "0x7C")]
	internal static extern void EOS_Ecom_CatalogOffer_Release(IntPtr catalogOffer);

	[PreserveSig]
	[Token(Token = "0x6000163")]
	[Address(RVA = "0x1B363C0", Offset = "0x1B323C0", Length = "0x7C")]
	internal static extern void EOS_Ecom_CatalogRelease_Release(IntPtr catalogRelease);

	[PreserveSig]
	[Token(Token = "0x6000164")]
	[Address(RVA = "0x1B3643C", Offset = "0x1B3243C", Length = "0xA4")]
	internal static extern void EOS_Ecom_Checkout(IntPtr handle, ref CheckoutOptionsInternal options, IntPtr clientData, OnCheckoutCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000165")]
	[Address(RVA = "0x1B364E0", Offset = "0x1B324E0", Length = "0x94")]
	internal static extern Result EOS_Ecom_CopyEntitlementById(IntPtr handle, ref CopyEntitlementByIdOptionsInternal options, out IntPtr outEntitlement);

	[PreserveSig]
	[Token(Token = "0x6000166")]
	[Address(RVA = "0x1B36574", Offset = "0x1B32574", Length = "0x94")]
	internal static extern Result EOS_Ecom_CopyEntitlementByIndex(IntPtr handle, ref CopyEntitlementByIndexOptionsInternal options, out IntPtr outEntitlement);

	[PreserveSig]
	[Token(Token = "0x6000167")]
	[Address(RVA = "0x1B36608", Offset = "0x1B32608", Length = "0x94")]
	internal static extern Result EOS_Ecom_CopyEntitlementByNameAndIndex(IntPtr handle, ref CopyEntitlementByNameAndIndexOptionsInternal options, out IntPtr outEntitlement);

	[PreserveSig]
	[Token(Token = "0x6000168")]
	[Address(RVA = "0x1B3669C", Offset = "0x1B3269C", Length = "0x94")]
	internal static extern Result EOS_Ecom_CopyItemById(IntPtr handle, ref CopyItemByIdOptionsInternal options, out IntPtr outItem);

	[PreserveSig]
	[Token(Token = "0x6000169")]
	[Address(RVA = "0x1B36730", Offset = "0x1B32730", Length = "0x94")]
	internal static extern Result EOS_Ecom_CopyItemImageInfoByIndex(IntPtr handle, ref CopyItemImageInfoByIndexOptionsInternal options, out IntPtr outImageInfo);

	[PreserveSig]
	[Token(Token = "0x600016A")]
	[Address(RVA = "0x1B367C4", Offset = "0x1B327C4", Length = "0x94")]
	internal static extern Result EOS_Ecom_CopyItemReleaseByIndex(IntPtr handle, ref CopyItemReleaseByIndexOptionsInternal options, out IntPtr outRelease);

	[PreserveSig]
	[Token(Token = "0x600016B")]
	[Address(RVA = "0x1B36858", Offset = "0x1B32858", Length = "0x9C")]
	internal static extern Result EOS_Ecom_CopyLastRedeemEntitlementsResultByIndex(IntPtr handle, ref CopyLastRedeemEntitlementsResultByIndexOptionsInternal options, IntPtr outEntitlementId, ref int inOutEntitlementIdLength);

	[PreserveSig]
	[Token(Token = "0x600016C")]
	[Address(RVA = "0x1B368F4", Offset = "0x1B328F4", Length = "0x9C")]
	internal static extern Result EOS_Ecom_CopyLastRedeemedEntitlementByIndex(IntPtr handle, ref CopyLastRedeemedEntitlementByIndexOptionsInternal options, IntPtr outRedeemedEntitlementId, ref int inOutRedeemedEntitlementIdLength);

	[PreserveSig]
	[Token(Token = "0x600016D")]
	[Address(RVA = "0x1B36990", Offset = "0x1B32990", Length = "0x94")]
	internal static extern Result EOS_Ecom_CopyOfferById(IntPtr handle, ref CopyOfferByIdOptionsInternal options, out IntPtr outOffer);

	[PreserveSig]
	[Token(Token = "0x600016E")]
	[Address(RVA = "0x1B36A24", Offset = "0x1B32A24", Length = "0x94")]
	internal static extern Result EOS_Ecom_CopyOfferByIndex(IntPtr handle, ref CopyOfferByIndexOptionsInternal options, out IntPtr outOffer);

	[PreserveSig]
	[Token(Token = "0x600016F")]
	[Address(RVA = "0x1B36AB8", Offset = "0x1B32AB8", Length = "0x94")]
	internal static extern Result EOS_Ecom_CopyOfferImageInfoByIndex(IntPtr handle, ref CopyOfferImageInfoByIndexOptionsInternal options, out IntPtr outImageInfo);

	[PreserveSig]
	[Token(Token = "0x6000170")]
	[Address(RVA = "0x1B36B4C", Offset = "0x1B32B4C", Length = "0x94")]
	internal static extern Result EOS_Ecom_CopyOfferItemByIndex(IntPtr handle, ref CopyOfferItemByIndexOptionsInternal options, out IntPtr outItem);

	[PreserveSig]
	[Token(Token = "0x6000171")]
	[Address(RVA = "0x1B36BE0", Offset = "0x1B32BE0", Length = "0x94")]
	internal static extern Result EOS_Ecom_CopyTransactionById(IntPtr handle, ref CopyTransactionByIdOptionsInternal options, out IntPtr outTransaction);

	[PreserveSig]
	[Token(Token = "0x6000172")]
	[Address(RVA = "0x1B36C74", Offset = "0x1B32C74", Length = "0x94")]
	internal static extern Result EOS_Ecom_CopyTransactionByIndex(IntPtr handle, ref CopyTransactionByIndexOptionsInternal options, out IntPtr outTransaction);

	[PreserveSig]
	[Token(Token = "0x6000173")]
	[Address(RVA = "0x1B36D08", Offset = "0x1B32D08", Length = "0x7C")]
	internal static extern void EOS_Ecom_Entitlement_Release(IntPtr entitlement);

	[PreserveSig]
	[Token(Token = "0x6000174")]
	[Address(RVA = "0x1B36D84", Offset = "0x1B32D84", Length = "0x84")]
	internal static extern uint EOS_Ecom_GetEntitlementsByNameCount(IntPtr handle, ref GetEntitlementsByNameCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000175")]
	[Address(RVA = "0x1B36E08", Offset = "0x1B32E08", Length = "0x84")]
	internal static extern uint EOS_Ecom_GetEntitlementsCount(IntPtr handle, ref GetEntitlementsCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000176")]
	[Address(RVA = "0x1B36E8C", Offset = "0x1B32E8C", Length = "0x84")]
	internal static extern uint EOS_Ecom_GetItemImageInfoCount(IntPtr handle, ref GetItemImageInfoCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000177")]
	[Address(RVA = "0x1B36F10", Offset = "0x1B32F10", Length = "0x84")]
	internal static extern uint EOS_Ecom_GetItemReleaseCount(IntPtr handle, ref GetItemReleaseCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000178")]
	[Address(RVA = "0x1B36F94", Offset = "0x1B32F94", Length = "0x84")]
	internal static extern uint EOS_Ecom_GetLastRedeemEntitlementsResultCount(IntPtr handle, ref GetLastRedeemEntitlementsResultCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000179")]
	[Address(RVA = "0x1B37018", Offset = "0x1B33018", Length = "0x84")]
	internal static extern uint EOS_Ecom_GetLastRedeemedEntitlementsCount(IntPtr handle, ref GetLastRedeemedEntitlementsCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600017A")]
	[Address(RVA = "0x1B3709C", Offset = "0x1B3309C", Length = "0x84")]
	internal static extern uint EOS_Ecom_GetOfferCount(IntPtr handle, ref GetOfferCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600017B")]
	[Address(RVA = "0x1B37120", Offset = "0x1B33120", Length = "0x84")]
	internal static extern uint EOS_Ecom_GetOfferImageInfoCount(IntPtr handle, ref GetOfferImageInfoCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600017C")]
	[Address(RVA = "0x1B371A4", Offset = "0x1B331A4", Length = "0x84")]
	internal static extern uint EOS_Ecom_GetOfferItemCount(IntPtr handle, ref GetOfferItemCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600017D")]
	[Address(RVA = "0x1B37228", Offset = "0x1B33228", Length = "0x84")]
	internal static extern uint EOS_Ecom_GetTransactionCount(IntPtr handle, ref GetTransactionCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600017E")]
	[Address(RVA = "0x1B372AC", Offset = "0x1B332AC", Length = "0x7C")]
	internal static extern void EOS_Ecom_KeyImageInfo_Release(IntPtr keyImageInfo);

	[PreserveSig]
	[Token(Token = "0x600017F")]
	[Address(RVA = "0x1B37328", Offset = "0x1B33328", Length = "0xA4")]
	internal static extern void EOS_Ecom_QueryEntitlementToken(IntPtr handle, ref QueryEntitlementTokenOptionsInternal options, IntPtr clientData, OnQueryEntitlementTokenCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000180")]
	[Address(RVA = "0x1B373CC", Offset = "0x1B333CC", Length = "0xA4")]
	internal static extern void EOS_Ecom_QueryEntitlements(IntPtr handle, ref QueryEntitlementsOptionsInternal options, IntPtr clientData, OnQueryEntitlementsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000181")]
	[Address(RVA = "0x1B37470", Offset = "0x1B33470", Length = "0xA4")]
	internal static extern void EOS_Ecom_QueryOffers(IntPtr handle, ref QueryOffersOptionsInternal options, IntPtr clientData, OnQueryOffersCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000182")]
	[Address(RVA = "0x1B37514", Offset = "0x1B33514", Length = "0xA4")]
	internal static extern void EOS_Ecom_QueryOwnership(IntPtr handle, ref QueryOwnershipOptionsInternal options, IntPtr clientData, OnQueryOwnershipCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000183")]
	[Address(RVA = "0x1B375B8", Offset = "0x1B335B8", Length = "0xA4")]
	internal static extern void EOS_Ecom_QueryOwnershipBySandboxIds(IntPtr handle, ref QueryOwnershipBySandboxIdsOptionsInternal options, IntPtr clientData, OnQueryOwnershipBySandboxIdsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000184")]
	[Address(RVA = "0x1B3765C", Offset = "0x1B3365C", Length = "0xA4")]
	internal static extern void EOS_Ecom_QueryOwnershipToken(IntPtr handle, ref QueryOwnershipTokenOptionsInternal options, IntPtr clientData, OnQueryOwnershipTokenCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000185")]
	[Address(RVA = "0x1B37700", Offset = "0x1B33700", Length = "0xA4")]
	internal static extern void EOS_Ecom_RedeemEntitlements(IntPtr handle, ref RedeemEntitlementsOptionsInternal options, IntPtr clientData, OnRedeemEntitlementsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000186")]
	[Address(RVA = "0x1B377A4", Offset = "0x1B337A4", Length = "0x94")]
	internal static extern Result EOS_Ecom_Transaction_CopyEntitlementByIndex(IntPtr handle, ref TransactionCopyEntitlementByIndexOptionsInternal options, out IntPtr outEntitlement);

	[PreserveSig]
	[Token(Token = "0x6000187")]
	[Address(RVA = "0x1B37838", Offset = "0x1B33838", Length = "0x84")]
	internal static extern uint EOS_Ecom_Transaction_GetEntitlementsCount(IntPtr handle, ref TransactionGetEntitlementsCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000188")]
	[Address(RVA = "0x1B378BC", Offset = "0x1B338BC", Length = "0x94")]
	internal static extern Result EOS_Ecom_Transaction_GetTransactionId(IntPtr handle, IntPtr outBuffer, ref int inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x6000189")]
	[Address(RVA = "0x1B37950", Offset = "0x1B33950", Length = "0x7C")]
	internal static extern void EOS_Ecom_Transaction_Release(IntPtr transaction);

	[PreserveSig]
	[Token(Token = "0x600018A")]
	[Address(RVA = "0x1B379CC", Offset = "0x1B339CC", Length = "0x7C")]
	internal static extern IntPtr EOS_EpicAccountId_FromString(IntPtr accountIdString);

	[PreserveSig]
	[Token(Token = "0x600018B")]
	[Address(RVA = "0x1B37A48", Offset = "0x1B33A48", Length = "0x7C")]
	internal static extern int EOS_EpicAccountId_IsValid(IntPtr accountId);

	[PreserveSig]
	[Token(Token = "0x600018C")]
	[Address(RVA = "0x1B37AC4", Offset = "0x1B33AC4", Length = "0x94")]
	internal static extern Result EOS_EpicAccountId_ToString(IntPtr accountId, IntPtr outBuffer, ref int inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x600018D")]
	[Address(RVA = "0x1B37B58", Offset = "0x1B33B58", Length = "0xA4")]
	internal static extern void EOS_Friends_AcceptInvite(IntPtr handle, ref AcceptInviteOptionsInternal options, IntPtr clientData, OnAcceptInviteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600018E")]
	[Address(RVA = "0x1B37BFC", Offset = "0x1B33BFC", Length = "0xA4")]
	internal static extern ulong EOS_Friends_AddNotifyBlockedUsersUpdate(IntPtr handle, ref AddNotifyBlockedUsersUpdateOptionsInternal options, IntPtr clientData, OnBlockedUsersUpdateCallbackInternal blockedUsersUpdateHandler);

	[PreserveSig]
	[Token(Token = "0x600018F")]
	[Address(RVA = "0x1B37CA0", Offset = "0x1B33CA0", Length = "0xA4")]
	internal static extern ulong EOS_Friends_AddNotifyFriendsUpdate(IntPtr handle, ref AddNotifyFriendsUpdateOptionsInternal options, IntPtr clientData, OnFriendsUpdateCallbackInternal friendsUpdateHandler);

	[PreserveSig]
	[Token(Token = "0x6000190")]
	[Address(RVA = "0x1B37D44", Offset = "0x1B33D44", Length = "0x84")]
	internal static extern IntPtr EOS_Friends_GetBlockedUserAtIndex(IntPtr handle, ref GetBlockedUserAtIndexOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000191")]
	[Address(RVA = "0x1B37DC8", Offset = "0x1B33DC8", Length = "0x84")]
	internal static extern int EOS_Friends_GetBlockedUsersCount(IntPtr handle, ref GetBlockedUsersCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000192")]
	[Address(RVA = "0x1B37E4C", Offset = "0x1B33E4C", Length = "0x84")]
	internal static extern IntPtr EOS_Friends_GetFriendAtIndex(IntPtr handle, ref GetFriendAtIndexOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000193")]
	[Address(RVA = "0x1B37ED0", Offset = "0x1B33ED0", Length = "0x84")]
	internal static extern int EOS_Friends_GetFriendsCount(IntPtr handle, ref GetFriendsCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000194")]
	[Address(RVA = "0x1B37F54", Offset = "0x1B33F54", Length = "0x84")]
	internal static extern FriendsStatus EOS_Friends_GetStatus(IntPtr handle, ref GetStatusOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000195")]
	[Address(RVA = "0x1B37FD8", Offset = "0x1B33FD8", Length = "0xA4")]
	internal static extern void EOS_Friends_QueryFriends(IntPtr handle, ref QueryFriendsOptionsInternal options, IntPtr clientData, OnQueryFriendsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000196")]
	[Address(RVA = "0x1B3807C", Offset = "0x1B3407C", Length = "0xA4")]
	internal static extern void EOS_Friends_RejectInvite(IntPtr handle, ref Epic.OnlineServices.Friends.RejectInviteOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Friends.OnRejectInviteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000197")]
	[Address(RVA = "0x1B38120", Offset = "0x1B34120", Length = "0x84")]
	internal static extern void EOS_Friends_RemoveNotifyBlockedUsersUpdate(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x6000198")]
	[Address(RVA = "0x1B381A4", Offset = "0x1B341A4", Length = "0x84")]
	internal static extern void EOS_Friends_RemoveNotifyFriendsUpdate(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x6000199")]
	[Address(RVA = "0x1B38228", Offset = "0x1B34228", Length = "0xA4")]
	internal static extern void EOS_Friends_SendInvite(IntPtr handle, ref Epic.OnlineServices.Friends.SendInviteOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Friends.OnSendInviteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600019A")]
	[Address(RVA = "0x1B382CC", Offset = "0x1B342CC", Length = "0x64")]
	internal static extern IntPtr EOS_GetVersion();

	[PreserveSig]
	[Token(Token = "0x600019B")]
	[Address(RVA = "0x1B38330", Offset = "0x1B34330", Length = "0x7C")]
	internal static extern Result EOS_Initialize(ref InitializeOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600019C")]
	[Address(RVA = "0x1B383AC", Offset = "0x1B343AC", Length = "0x84")]
	internal static extern Result EOS_IntegratedPlatformOptionsContainer_Add(IntPtr handle, ref IntegratedPlatformOptionsContainerAddOptionsInternal inOptions);

	[PreserveSig]
	[Token(Token = "0x600019D")]
	[Address(RVA = "0x1B38430", Offset = "0x1B34430", Length = "0x7C")]
	internal static extern void EOS_IntegratedPlatformOptionsContainer_Release(IntPtr integratedPlatformOptionsContainerHandle);

	[PreserveSig]
	[Token(Token = "0x600019E")]
	[Address(RVA = "0x1B384AC", Offset = "0x1B344AC", Length = "0xA4")]
	internal static extern ulong EOS_IntegratedPlatform_AddNotifyUserLoginStatusChanged(IntPtr handle, ref AddNotifyUserLoginStatusChangedOptionsInternal options, IntPtr clientData, OnUserLoginStatusChangedCallbackInternal callbackFunction);

	[PreserveSig]
	[Token(Token = "0x600019F")]
	[Address(RVA = "0x1B38550", Offset = "0x1B34550", Length = "0x84")]
	internal static extern void EOS_IntegratedPlatform_ClearUserPreLogoutCallback(IntPtr handle, ref ClearUserPreLogoutCallbackOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001A0")]
	[Address(RVA = "0x1B385D4", Offset = "0x1B345D4", Length = "0x84")]
	internal static extern Result EOS_IntegratedPlatform_CreateIntegratedPlatformOptionsContainer(ref CreateIntegratedPlatformOptionsContainerOptionsInternal options, out IntPtr outIntegratedPlatformOptionsContainerHandle);

	[PreserveSig]
	[Token(Token = "0x60001A1")]
	[Address(RVA = "0x1B38658", Offset = "0x1B34658", Length = "0x84")]
	internal static extern Result EOS_IntegratedPlatform_FinalizeDeferredUserLogout(IntPtr handle, ref FinalizeDeferredUserLogoutOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001A2")]
	[Address(RVA = "0x1B386DC", Offset = "0x1B346DC", Length = "0x84")]
	internal static extern void EOS_IntegratedPlatform_RemoveNotifyUserLoginStatusChanged(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60001A3")]
	[Address(RVA = "0x1B38760", Offset = "0x1B34760", Length = "0x84")]
	internal static extern Result EOS_IntegratedPlatform_SetUserLoginStatus(IntPtr handle, ref SetUserLoginStatusOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001A4")]
	[Address(RVA = "0x1B387E4", Offset = "0x1B347E4", Length = "0xA4")]
	internal static extern Result EOS_IntegratedPlatform_SetUserPreLogoutCallback(IntPtr handle, ref SetUserPreLogoutCallbackOptionsInternal options, IntPtr clientData, OnUserPreLogoutCallbackInternal callbackFunction);

	[PreserveSig]
	[Token(Token = "0x60001A5")]
	[Address(RVA = "0x1B38888", Offset = "0x1B34888", Length = "0xA4")]
	internal static extern ulong EOS_KWS_AddNotifyPermissionsUpdateReceived(IntPtr handle, ref AddNotifyPermissionsUpdateReceivedOptionsInternal options, IntPtr clientData, OnPermissionsUpdateReceivedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60001A6")]
	[Address(RVA = "0x1B3892C", Offset = "0x1B3492C", Length = "0x94")]
	internal static extern Result EOS_KWS_CopyPermissionByIndex(IntPtr handle, ref CopyPermissionByIndexOptionsInternal options, out IntPtr outPermission);

	[PreserveSig]
	[Token(Token = "0x60001A7")]
	[Address(RVA = "0x1B389C0", Offset = "0x1B349C0", Length = "0xA4")]
	internal static extern void EOS_KWS_CreateUser(IntPtr handle, ref Epic.OnlineServices.KWS.CreateUserOptionsInternal options, IntPtr clientData, Epic.OnlineServices.KWS.OnCreateUserCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001A8")]
	[Address(RVA = "0x1B38A64", Offset = "0x1B34A64", Length = "0x94")]
	internal static extern Result EOS_KWS_GetPermissionByKey(IntPtr handle, ref GetPermissionByKeyOptionsInternal options, out KWSPermissionStatus outPermission);

	[PreserveSig]
	[Token(Token = "0x60001A9")]
	[Address(RVA = "0x1B38AF8", Offset = "0x1B34AF8", Length = "0x84")]
	internal static extern int EOS_KWS_GetPermissionsCount(IntPtr handle, ref GetPermissionsCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001AA")]
	[Address(RVA = "0x1B38B7C", Offset = "0x1B34B7C", Length = "0x7C")]
	internal static extern void EOS_KWS_PermissionStatus_Release(IntPtr permissionStatus);

	[PreserveSig]
	[Token(Token = "0x60001AB")]
	[Address(RVA = "0x1B38BF8", Offset = "0x1B34BF8", Length = "0xA4")]
	internal static extern void EOS_KWS_QueryAgeGate(IntPtr handle, ref QueryAgeGateOptionsInternal options, IntPtr clientData, OnQueryAgeGateCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001AC")]
	[Address(RVA = "0x1B38C9C", Offset = "0x1B34C9C", Length = "0xA4")]
	internal static extern void EOS_KWS_QueryPermissions(IntPtr handle, ref QueryPermissionsOptionsInternal options, IntPtr clientData, OnQueryPermissionsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001AD")]
	[Address(RVA = "0x1B38D40", Offset = "0x1B34D40", Length = "0x84")]
	internal static extern void EOS_KWS_RemoveNotifyPermissionsUpdateReceived(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x60001AE")]
	[Address(RVA = "0x1B38DC4", Offset = "0x1B34DC4", Length = "0xA4")]
	internal static extern void EOS_KWS_RequestPermissions(IntPtr handle, ref RequestPermissionsOptionsInternal options, IntPtr clientData, OnRequestPermissionsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001AF")]
	[Address(RVA = "0x1B38E68", Offset = "0x1B34E68", Length = "0xA4")]
	internal static extern void EOS_KWS_UpdateParentEmail(IntPtr handle, ref UpdateParentEmailOptionsInternal options, IntPtr clientData, OnUpdateParentEmailCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001B0")]
	[Address(RVA = "0x1B38F0C", Offset = "0x1B34F0C", Length = "0x94")]
	internal static extern Result EOS_Leaderboards_CopyLeaderboardDefinitionByIndex(IntPtr handle, ref CopyLeaderboardDefinitionByIndexOptionsInternal options, out IntPtr outLeaderboardDefinition);

	[PreserveSig]
	[Token(Token = "0x60001B1")]
	[Address(RVA = "0x1B38FA0", Offset = "0x1B34FA0", Length = "0x94")]
	internal static extern Result EOS_Leaderboards_CopyLeaderboardDefinitionByLeaderboardId(IntPtr handle, ref CopyLeaderboardDefinitionByLeaderboardIdOptionsInternal options, out IntPtr outLeaderboardDefinition);

	[PreserveSig]
	[Token(Token = "0x60001B2")]
	[Address(RVA = "0x1B39034", Offset = "0x1B35034", Length = "0x94")]
	internal static extern Result EOS_Leaderboards_CopyLeaderboardRecordByIndex(IntPtr handle, ref CopyLeaderboardRecordByIndexOptionsInternal options, out IntPtr outLeaderboardRecord);

	[PreserveSig]
	[Token(Token = "0x60001B3")]
	[Address(RVA = "0x1B390C8", Offset = "0x1B350C8", Length = "0x94")]
	internal static extern Result EOS_Leaderboards_CopyLeaderboardRecordByUserId(IntPtr handle, ref CopyLeaderboardRecordByUserIdOptionsInternal options, out IntPtr outLeaderboardRecord);

	[PreserveSig]
	[Token(Token = "0x60001B4")]
	[Address(RVA = "0x1B3915C", Offset = "0x1B3515C", Length = "0x94")]
	internal static extern Result EOS_Leaderboards_CopyLeaderboardUserScoreByIndex(IntPtr handle, ref CopyLeaderboardUserScoreByIndexOptionsInternal options, out IntPtr outLeaderboardUserScore);

	[PreserveSig]
	[Token(Token = "0x60001B5")]
	[Address(RVA = "0x1B391F0", Offset = "0x1B351F0", Length = "0x94")]
	internal static extern Result EOS_Leaderboards_CopyLeaderboardUserScoreByUserId(IntPtr handle, ref CopyLeaderboardUserScoreByUserIdOptionsInternal options, out IntPtr outLeaderboardUserScore);

	[PreserveSig]
	[Token(Token = "0x60001B6")]
	[Address(RVA = "0x1B39284", Offset = "0x1B35284", Length = "0x7C")]
	internal static extern void EOS_Leaderboards_Definition_Release(IntPtr leaderboardDefinition);

	[PreserveSig]
	[Token(Token = "0x60001B7")]
	[Address(RVA = "0x1B39300", Offset = "0x1B35300", Length = "0x84")]
	internal static extern uint EOS_Leaderboards_GetLeaderboardDefinitionCount(IntPtr handle, ref GetLeaderboardDefinitionCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001B8")]
	[Address(RVA = "0x1B39384", Offset = "0x1B35384", Length = "0x84")]
	internal static extern uint EOS_Leaderboards_GetLeaderboardRecordCount(IntPtr handle, ref GetLeaderboardRecordCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001B9")]
	[Address(RVA = "0x1B39408", Offset = "0x1B35408", Length = "0x84")]
	internal static extern uint EOS_Leaderboards_GetLeaderboardUserScoreCount(IntPtr handle, ref GetLeaderboardUserScoreCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001BA")]
	[Address(RVA = "0x1B3948C", Offset = "0x1B3548C", Length = "0x7C")]
	internal static extern void EOS_Leaderboards_LeaderboardRecord_Release(IntPtr leaderboardRecord);

	[PreserveSig]
	[Token(Token = "0x60001BB")]
	[Address(RVA = "0x1B39508", Offset = "0x1B35508", Length = "0x7C")]
	internal static extern void EOS_Leaderboards_LeaderboardUserScore_Release(IntPtr leaderboardUserScore);

	[PreserveSig]
	[Token(Token = "0x60001BC")]
	[Address(RVA = "0x1B39584", Offset = "0x1B35584", Length = "0xA4")]
	internal static extern void EOS_Leaderboards_QueryLeaderboardDefinitions(IntPtr handle, ref QueryLeaderboardDefinitionsOptionsInternal options, IntPtr clientData, OnQueryLeaderboardDefinitionsCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001BD")]
	[Address(RVA = "0x1B39628", Offset = "0x1B35628", Length = "0xA4")]
	internal static extern void EOS_Leaderboards_QueryLeaderboardRanks(IntPtr handle, ref QueryLeaderboardRanksOptionsInternal options, IntPtr clientData, OnQueryLeaderboardRanksCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001BE")]
	[Address(RVA = "0x1B396CC", Offset = "0x1B356CC", Length = "0xA4")]
	internal static extern void EOS_Leaderboards_QueryLeaderboardUserScores(IntPtr handle, ref QueryLeaderboardUserScoresOptionsInternal options, IntPtr clientData, OnQueryLeaderboardUserScoresCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001BF")]
	[Address(RVA = "0x1B39770", Offset = "0x1B35770", Length = "0x94")]
	internal static extern Result EOS_LobbyDetails_CopyAttributeByIndex(IntPtr handle, ref LobbyDetailsCopyAttributeByIndexOptionsInternal options, out IntPtr outAttribute);

	[PreserveSig]
	[Token(Token = "0x60001C0")]
	[Address(RVA = "0x1B39804", Offset = "0x1B35804", Length = "0x94")]
	internal static extern Result EOS_LobbyDetails_CopyAttributeByKey(IntPtr handle, ref LobbyDetailsCopyAttributeByKeyOptionsInternal options, out IntPtr outAttribute);

	[PreserveSig]
	[Token(Token = "0x60001C1")]
	[Address(RVA = "0x1B39898", Offset = "0x1B35898", Length = "0x94")]
	internal static extern Result EOS_LobbyDetails_CopyInfo(IntPtr handle, ref LobbyDetailsCopyInfoOptionsInternal options, out IntPtr outLobbyDetailsInfo);

	[PreserveSig]
	[Token(Token = "0x60001C2")]
	[Address(RVA = "0x1B3992C", Offset = "0x1B3592C", Length = "0x94")]
	internal static extern Result EOS_LobbyDetails_CopyMemberAttributeByIndex(IntPtr handle, ref LobbyDetailsCopyMemberAttributeByIndexOptionsInternal options, out IntPtr outAttribute);

	[PreserveSig]
	[Token(Token = "0x60001C3")]
	[Address(RVA = "0x1B399C0", Offset = "0x1B359C0", Length = "0x94")]
	internal static extern Result EOS_LobbyDetails_CopyMemberAttributeByKey(IntPtr handle, ref LobbyDetailsCopyMemberAttributeByKeyOptionsInternal options, out IntPtr outAttribute);

	[PreserveSig]
	[Token(Token = "0x60001C4")]
	[Address(RVA = "0x1B39A54", Offset = "0x1B35A54", Length = "0x94")]
	internal static extern Result EOS_LobbyDetails_CopyMemberInfo(IntPtr handle, ref LobbyDetailsCopyMemberInfoOptionsInternal options, out IntPtr outLobbyDetailsMemberInfo);

	[PreserveSig]
	[Token(Token = "0x60001C5")]
	[Address(RVA = "0x1B39AE8", Offset = "0x1B35AE8", Length = "0x84")]
	internal static extern uint EOS_LobbyDetails_GetAttributeCount(IntPtr handle, ref LobbyDetailsGetAttributeCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001C6")]
	[Address(RVA = "0x1B39B6C", Offset = "0x1B35B6C", Length = "0x84")]
	internal static extern IntPtr EOS_LobbyDetails_GetLobbyOwner(IntPtr handle, ref LobbyDetailsGetLobbyOwnerOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001C7")]
	[Address(RVA = "0x1B39BF0", Offset = "0x1B35BF0", Length = "0x84")]
	internal static extern uint EOS_LobbyDetails_GetMemberAttributeCount(IntPtr handle, ref LobbyDetailsGetMemberAttributeCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001C8")]
	[Address(RVA = "0x1B39C74", Offset = "0x1B35C74", Length = "0x84")]
	internal static extern IntPtr EOS_LobbyDetails_GetMemberByIndex(IntPtr handle, ref LobbyDetailsGetMemberByIndexOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001C9")]
	[Address(RVA = "0x1B39CF8", Offset = "0x1B35CF8", Length = "0x84")]
	internal static extern uint EOS_LobbyDetails_GetMemberCount(IntPtr handle, ref LobbyDetailsGetMemberCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001CA")]
	[Address(RVA = "0x1B39D7C", Offset = "0x1B35D7C", Length = "0x7C")]
	internal static extern void EOS_LobbyDetails_Info_Release(IntPtr lobbyDetailsInfo);

	[PreserveSig]
	[Token(Token = "0x60001CB")]
	[Address(RVA = "0x1B39DF8", Offset = "0x1B35DF8", Length = "0x7C")]
	internal static extern void EOS_LobbyDetails_MemberInfo_Release(IntPtr lobbyDetailsMemberInfo);

	[PreserveSig]
	[Token(Token = "0x60001CC")]
	[Address(RVA = "0x1B39E74", Offset = "0x1B35E74", Length = "0x7C")]
	internal static extern void EOS_LobbyDetails_Release(IntPtr lobbyHandle);

	[PreserveSig]
	[Token(Token = "0x60001CD")]
	[Address(RVA = "0x1B39EF0", Offset = "0x1B35EF0", Length = "0x84")]
	internal static extern Result EOS_LobbyModification_AddAttribute(IntPtr handle, ref LobbyModificationAddAttributeOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001CE")]
	[Address(RVA = "0x1B39F74", Offset = "0x1B35F74", Length = "0x84")]
	internal static extern Result EOS_LobbyModification_AddMemberAttribute(IntPtr handle, ref LobbyModificationAddMemberAttributeOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001CF")]
	[Address(RVA = "0x1B39FF8", Offset = "0x1B35FF8", Length = "0x7C")]
	internal static extern void EOS_LobbyModification_Release(IntPtr lobbyModificationHandle);

	[PreserveSig]
	[Token(Token = "0x60001D0")]
	[Address(RVA = "0x1B3A074", Offset = "0x1B36074", Length = "0x84")]
	internal static extern Result EOS_LobbyModification_RemoveAttribute(IntPtr handle, ref LobbyModificationRemoveAttributeOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001D1")]
	[Address(RVA = "0x1B3A0F8", Offset = "0x1B360F8", Length = "0x84")]
	internal static extern Result EOS_LobbyModification_RemoveMemberAttribute(IntPtr handle, ref LobbyModificationRemoveMemberAttributeOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001D2")]
	[Address(RVA = "0x1B3A17C", Offset = "0x1B3617C", Length = "0x84")]
	internal static extern Result EOS_LobbyModification_SetAllowedPlatformIds(IntPtr handle, ref LobbyModificationSetAllowedPlatformIdsOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001D3")]
	[Address(RVA = "0x1B3A200", Offset = "0x1B36200", Length = "0x84")]
	internal static extern Result EOS_LobbyModification_SetBucketId(IntPtr handle, ref LobbyModificationSetBucketIdOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001D4")]
	[Address(RVA = "0x1B3A284", Offset = "0x1B36284", Length = "0x84")]
	internal static extern Result EOS_LobbyModification_SetInvitesAllowed(IntPtr handle, ref LobbyModificationSetInvitesAllowedOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001D5")]
	[Address(RVA = "0x1B3A308", Offset = "0x1B36308", Length = "0x84")]
	internal static extern Result EOS_LobbyModification_SetMaxMembers(IntPtr handle, ref LobbyModificationSetMaxMembersOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001D6")]
	[Address(RVA = "0x1B3A38C", Offset = "0x1B3638C", Length = "0x84")]
	internal static extern Result EOS_LobbyModification_SetPermissionLevel(IntPtr handle, ref LobbyModificationSetPermissionLevelOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001D7")]
	[Address(RVA = "0x1B3A410", Offset = "0x1B36410", Length = "0x94")]
	internal static extern Result EOS_LobbySearch_CopySearchResultByIndex(IntPtr handle, ref LobbySearchCopySearchResultByIndexOptionsInternal options, out IntPtr outLobbyDetailsHandle);

	[PreserveSig]
	[Token(Token = "0x60001D8")]
	[Address(RVA = "0x1B3A4A4", Offset = "0x1B364A4", Length = "0xA4")]
	internal static extern void EOS_LobbySearch_Find(IntPtr handle, ref LobbySearchFindOptionsInternal options, IntPtr clientData, LobbySearchOnFindCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001D9")]
	[Address(RVA = "0x1B3A548", Offset = "0x1B36548", Length = "0x84")]
	internal static extern uint EOS_LobbySearch_GetSearchResultCount(IntPtr handle, ref LobbySearchGetSearchResultCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001DA")]
	[Address(RVA = "0x1B3A5CC", Offset = "0x1B365CC", Length = "0x7C")]
	internal static extern void EOS_LobbySearch_Release(IntPtr lobbySearchHandle);

	[PreserveSig]
	[Token(Token = "0x60001DB")]
	[Address(RVA = "0x1B3A648", Offset = "0x1B36648", Length = "0x84")]
	internal static extern Result EOS_LobbySearch_RemoveParameter(IntPtr handle, ref LobbySearchRemoveParameterOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001DC")]
	[Address(RVA = "0x1B3A6CC", Offset = "0x1B366CC", Length = "0x84")]
	internal static extern Result EOS_LobbySearch_SetLobbyId(IntPtr handle, ref LobbySearchSetLobbyIdOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001DD")]
	[Address(RVA = "0x1B3A750", Offset = "0x1B36750", Length = "0x84")]
	internal static extern Result EOS_LobbySearch_SetMaxResults(IntPtr handle, ref LobbySearchSetMaxResultsOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001DE")]
	[Address(RVA = "0x1B3A7D4", Offset = "0x1B367D4", Length = "0x84")]
	internal static extern Result EOS_LobbySearch_SetParameter(IntPtr handle, ref LobbySearchSetParameterOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001DF")]
	[Address(RVA = "0x1B3A858", Offset = "0x1B36858", Length = "0x84")]
	internal static extern Result EOS_LobbySearch_SetTargetUserId(IntPtr handle, ref LobbySearchSetTargetUserIdOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001E0")]
	[Address(RVA = "0x1B3A8DC", Offset = "0x1B368DC", Length = "0xA4")]
	internal static extern ulong EOS_Lobby_AddNotifyJoinLobbyAccepted(IntPtr handle, ref AddNotifyJoinLobbyAcceptedOptionsInternal options, IntPtr clientData, OnJoinLobbyAcceptedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60001E1")]
	[Address(RVA = "0x1B3A980", Offset = "0x1B36980", Length = "0xA4")]
	internal static extern ulong EOS_Lobby_AddNotifyLeaveLobbyRequested(IntPtr handle, ref AddNotifyLeaveLobbyRequestedOptionsInternal options, IntPtr clientData, OnLeaveLobbyRequestedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60001E2")]
	[Address(RVA = "0x1B3AA24", Offset = "0x1B36A24", Length = "0xA4")]
	internal static extern ulong EOS_Lobby_AddNotifyLobbyInviteAccepted(IntPtr handle, ref AddNotifyLobbyInviteAcceptedOptionsInternal options, IntPtr clientData, OnLobbyInviteAcceptedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60001E3")]
	[Address(RVA = "0x1B3AAC8", Offset = "0x1B36AC8", Length = "0xA4")]
	internal static extern ulong EOS_Lobby_AddNotifyLobbyInviteReceived(IntPtr handle, ref AddNotifyLobbyInviteReceivedOptionsInternal options, IntPtr clientData, OnLobbyInviteReceivedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60001E4")]
	[Address(RVA = "0x1B3AB6C", Offset = "0x1B36B6C", Length = "0xA4")]
	internal static extern ulong EOS_Lobby_AddNotifyLobbyInviteRejected(IntPtr handle, ref AddNotifyLobbyInviteRejectedOptionsInternal options, IntPtr clientData, OnLobbyInviteRejectedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60001E5")]
	[Address(RVA = "0x1B3AC10", Offset = "0x1B36C10", Length = "0xA4")]
	internal static extern ulong EOS_Lobby_AddNotifyLobbyMemberStatusReceived(IntPtr handle, ref AddNotifyLobbyMemberStatusReceivedOptionsInternal options, IntPtr clientData, OnLobbyMemberStatusReceivedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60001E6")]
	[Address(RVA = "0x1B3ACB4", Offset = "0x1B36CB4", Length = "0xA4")]
	internal static extern ulong EOS_Lobby_AddNotifyLobbyMemberUpdateReceived(IntPtr handle, ref AddNotifyLobbyMemberUpdateReceivedOptionsInternal options, IntPtr clientData, OnLobbyMemberUpdateReceivedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60001E7")]
	[Address(RVA = "0x1B3AD58", Offset = "0x1B36D58", Length = "0xA4")]
	internal static extern ulong EOS_Lobby_AddNotifyLobbyUpdateReceived(IntPtr handle, ref AddNotifyLobbyUpdateReceivedOptionsInternal options, IntPtr clientData, OnLobbyUpdateReceivedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60001E8")]
	[Address(RVA = "0x1B3ADFC", Offset = "0x1B36DFC", Length = "0xA4")]
	internal static extern ulong EOS_Lobby_AddNotifyRTCRoomConnectionChanged(IntPtr handle, ref AddNotifyRTCRoomConnectionChangedOptionsInternal options, IntPtr clientData, OnRTCRoomConnectionChangedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60001E9")]
	[Address(RVA = "0x1B3AEA0", Offset = "0x1B36EA0", Length = "0xA4")]
	internal static extern ulong EOS_Lobby_AddNotifySendLobbyNativeInviteRequested(IntPtr handle, ref AddNotifySendLobbyNativeInviteRequestedOptionsInternal options, IntPtr clientData, OnSendLobbyNativeInviteRequestedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60001EA")]
	[Address(RVA = "0x1B3AF44", Offset = "0x1B36F44", Length = "0x7C")]
	internal static extern void EOS_Lobby_Attribute_Release(IntPtr lobbyAttribute);

	[PreserveSig]
	[Token(Token = "0x60001EB")]
	[Address(RVA = "0x1B3AFC0", Offset = "0x1B36FC0", Length = "0x94")]
	internal static extern Result EOS_Lobby_CopyLobbyDetailsHandle(IntPtr handle, ref CopyLobbyDetailsHandleOptionsInternal options, out IntPtr outLobbyDetailsHandle);

	[PreserveSig]
	[Token(Token = "0x60001EC")]
	[Address(RVA = "0x1B3B054", Offset = "0x1B37054", Length = "0x94")]
	internal static extern Result EOS_Lobby_CopyLobbyDetailsHandleByInviteId(IntPtr handle, ref CopyLobbyDetailsHandleByInviteIdOptionsInternal options, out IntPtr outLobbyDetailsHandle);

	[PreserveSig]
	[Token(Token = "0x60001ED")]
	[Address(RVA = "0x1B3B0E8", Offset = "0x1B370E8", Length = "0x94")]
	internal static extern Result EOS_Lobby_CopyLobbyDetailsHandleByUiEventId(IntPtr handle, ref CopyLobbyDetailsHandleByUiEventIdOptionsInternal options, out IntPtr outLobbyDetailsHandle);

	[PreserveSig]
	[Token(Token = "0x60001EE")]
	[Address(RVA = "0x1B3B17C", Offset = "0x1B3717C", Length = "0xA4")]
	internal static extern void EOS_Lobby_CreateLobby(IntPtr handle, ref CreateLobbyOptionsInternal options, IntPtr clientData, OnCreateLobbyCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001EF")]
	[Address(RVA = "0x1B3B220", Offset = "0x1B37220", Length = "0x94")]
	internal static extern Result EOS_Lobby_CreateLobbySearch(IntPtr handle, ref CreateLobbySearchOptionsInternal options, out IntPtr outLobbySearchHandle);

	[PreserveSig]
	[Token(Token = "0x60001F0")]
	[Address(RVA = "0x1B3B2B4", Offset = "0x1B372B4", Length = "0xA4")]
	internal static extern void EOS_Lobby_DestroyLobby(IntPtr handle, ref DestroyLobbyOptionsInternal options, IntPtr clientData, OnDestroyLobbyCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001F1")]
	[Address(RVA = "0x1B3B358", Offset = "0x1B37358", Length = "0x9C")]
	internal static extern Result EOS_Lobby_GetConnectString(IntPtr handle, ref GetConnectStringOptionsInternal options, IntPtr outBuffer, ref uint inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x60001F2")]
	[Address(RVA = "0x1B3B3F4", Offset = "0x1B373F4", Length = "0x84")]
	internal static extern uint EOS_Lobby_GetInviteCount(IntPtr handle, ref Epic.OnlineServices.Lobby.GetInviteCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60001F3")]
	[Address(RVA = "0x1B3B478", Offset = "0x1B37478", Length = "0x9C")]
	internal static extern Result EOS_Lobby_GetInviteIdByIndex(IntPtr handle, ref Epic.OnlineServices.Lobby.GetInviteIdByIndexOptionsInternal options, IntPtr outBuffer, ref int inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x60001F4")]
	[Address(RVA = "0x1B3B514", Offset = "0x1B37514", Length = "0x9C")]
	internal static extern Result EOS_Lobby_GetRTCRoomName(IntPtr handle, ref GetRTCRoomNameOptionsInternal options, IntPtr outBuffer, ref uint inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x60001F5")]
	[Address(RVA = "0x1B3B5B0", Offset = "0x1B375B0", Length = "0xA4")]
	internal static extern void EOS_Lobby_HardMuteMember(IntPtr handle, ref HardMuteMemberOptionsInternal options, IntPtr clientData, OnHardMuteMemberCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001F6")]
	[Address(RVA = "0x1B3B654", Offset = "0x1B37654", Length = "0x94")]
	internal static extern Result EOS_Lobby_IsRTCRoomConnected(IntPtr handle, ref IsRTCRoomConnectedOptionsInternal options, out int outIsConnected);

	[PreserveSig]
	[Token(Token = "0x60001F7")]
	[Address(RVA = "0x1B3B6E8", Offset = "0x1B376E8", Length = "0xA4")]
	internal static extern void EOS_Lobby_JoinLobby(IntPtr handle, ref JoinLobbyOptionsInternal options, IntPtr clientData, OnJoinLobbyCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001F8")]
	[Address(RVA = "0x1B3B78C", Offset = "0x1B3778C", Length = "0xA4")]
	internal static extern void EOS_Lobby_JoinLobbyById(IntPtr handle, ref JoinLobbyByIdOptionsInternal options, IntPtr clientData, OnJoinLobbyByIdCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001F9")]
	[Address(RVA = "0x1B3B830", Offset = "0x1B37830", Length = "0xA4")]
	internal static extern void EOS_Lobby_JoinRTCRoom(IntPtr handle, ref JoinRTCRoomOptionsInternal options, IntPtr clientData, OnJoinRTCRoomCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001FA")]
	[Address(RVA = "0x1B3B8D4", Offset = "0x1B378D4", Length = "0xA4")]
	internal static extern void EOS_Lobby_KickMember(IntPtr handle, ref KickMemberOptionsInternal options, IntPtr clientData, OnKickMemberCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001FB")]
	[Address(RVA = "0x1B3B978", Offset = "0x1B37978", Length = "0xA4")]
	internal static extern void EOS_Lobby_LeaveLobby(IntPtr handle, ref LeaveLobbyOptionsInternal options, IntPtr clientData, OnLeaveLobbyCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001FC")]
	[Address(RVA = "0x1B3BA1C", Offset = "0x1B37A1C", Length = "0xA4")]
	internal static extern void EOS_Lobby_LeaveRTCRoom(IntPtr handle, ref LeaveRTCRoomOptionsInternal options, IntPtr clientData, OnLeaveRTCRoomCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001FD")]
	[Address(RVA = "0x1B3BAC0", Offset = "0x1B37AC0", Length = "0x9C")]
	internal static extern Result EOS_Lobby_ParseConnectString(IntPtr handle, ref ParseConnectStringOptionsInternal options, IntPtr outBuffer, ref uint inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x60001FE")]
	[Address(RVA = "0x1B3BB5C", Offset = "0x1B37B5C", Length = "0xA4")]
	internal static extern void EOS_Lobby_PromoteMember(IntPtr handle, ref PromoteMemberOptionsInternal options, IntPtr clientData, OnPromoteMemberCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60001FF")]
	[Address(RVA = "0x1B3BC00", Offset = "0x1B37C00", Length = "0xA4")]
	internal static extern void EOS_Lobby_QueryInvites(IntPtr handle, ref Epic.OnlineServices.Lobby.QueryInvitesOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Lobby.OnQueryInvitesCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000200")]
	[Address(RVA = "0x1B3BCA4", Offset = "0x1B37CA4", Length = "0xA4")]
	internal static extern void EOS_Lobby_RejectInvite(IntPtr handle, ref Epic.OnlineServices.Lobby.RejectInviteOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Lobby.OnRejectInviteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000201")]
	[Address(RVA = "0x1B3BD48", Offset = "0x1B37D48", Length = "0x84")]
	internal static extern void EOS_Lobby_RemoveNotifyJoinLobbyAccepted(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000202")]
	[Address(RVA = "0x1B3BDCC", Offset = "0x1B37DCC", Length = "0x84")]
	internal static extern void EOS_Lobby_RemoveNotifyLeaveLobbyRequested(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000203")]
	[Address(RVA = "0x1B3BE50", Offset = "0x1B37E50", Length = "0x84")]
	internal static extern void EOS_Lobby_RemoveNotifyLobbyInviteAccepted(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000204")]
	[Address(RVA = "0x1B3BED4", Offset = "0x1B37ED4", Length = "0x84")]
	internal static extern void EOS_Lobby_RemoveNotifyLobbyInviteReceived(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000205")]
	[Address(RVA = "0x1B3BF58", Offset = "0x1B37F58", Length = "0x84")]
	internal static extern void EOS_Lobby_RemoveNotifyLobbyInviteRejected(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000206")]
	[Address(RVA = "0x1B3BFDC", Offset = "0x1B37FDC", Length = "0x84")]
	internal static extern void EOS_Lobby_RemoveNotifyLobbyMemberStatusReceived(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000207")]
	[Address(RVA = "0x1B3C060", Offset = "0x1B38060", Length = "0x84")]
	internal static extern void EOS_Lobby_RemoveNotifyLobbyMemberUpdateReceived(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000208")]
	[Address(RVA = "0x1B3C0E4", Offset = "0x1B380E4", Length = "0x84")]
	internal static extern void EOS_Lobby_RemoveNotifyLobbyUpdateReceived(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000209")]
	[Address(RVA = "0x1B3C168", Offset = "0x1B38168", Length = "0x84")]
	internal static extern void EOS_Lobby_RemoveNotifyRTCRoomConnectionChanged(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x600020A")]
	[Address(RVA = "0x1B3C1EC", Offset = "0x1B381EC", Length = "0x84")]
	internal static extern void EOS_Lobby_RemoveNotifySendLobbyNativeInviteRequested(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x600020B")]
	[Address(RVA = "0x1B3C270", Offset = "0x1B38270", Length = "0xA4")]
	internal static extern void EOS_Lobby_SendInvite(IntPtr handle, ref Epic.OnlineServices.Lobby.SendInviteOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Lobby.OnSendInviteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600020C")]
	[Address(RVA = "0x1B3C314", Offset = "0x1B38314", Length = "0xA4")]
	internal static extern void EOS_Lobby_UpdateLobby(IntPtr handle, ref UpdateLobbyOptionsInternal options, IntPtr clientData, OnUpdateLobbyCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600020D")]
	[Address(RVA = "0x1B3C3B8", Offset = "0x1B383B8", Length = "0x94")]
	internal static extern Result EOS_Lobby_UpdateLobbyModification(IntPtr handle, ref UpdateLobbyModificationOptionsInternal options, out IntPtr outLobbyModificationHandle);

	[PreserveSig]
	[Token(Token = "0x600020E")]
	[Address(RVA = "0x1B3C44C", Offset = "0x1B3844C", Length = "0x80")]
	internal static extern Result EOS_Logging_SetCallback(LogMessageFuncInternal callback);

	[PreserveSig]
	[Token(Token = "0x600020F")]
	[Address(RVA = "0x1B3C4CC", Offset = "0x1B384CC", Length = "0x84")]
	internal static extern Result EOS_Logging_SetLogLevel(LogCategory logCategory, LogLevel logLevel);

	[PreserveSig]
	[Token(Token = "0x6000210")]
	[Address(RVA = "0x1B3C550", Offset = "0x1B38550", Length = "0x84")]
	internal static extern Result EOS_Metrics_BeginPlayerSession(IntPtr handle, ref BeginPlayerSessionOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000211")]
	[Address(RVA = "0x1B3C5D4", Offset = "0x1B385D4", Length = "0x84")]
	internal static extern Result EOS_Metrics_EndPlayerSession(IntPtr handle, ref EndPlayerSessionOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000212")]
	[Address(RVA = "0x1B3C658", Offset = "0x1B38658", Length = "0x94")]
	internal static extern Result EOS_Mods_CopyModInfo(IntPtr handle, ref CopyModInfoOptionsInternal options, out IntPtr outEnumeratedMods);

	[PreserveSig]
	[Token(Token = "0x6000213")]
	[Address(RVA = "0x1B3C6EC", Offset = "0x1B386EC", Length = "0xA4")]
	internal static extern void EOS_Mods_EnumerateMods(IntPtr handle, ref EnumerateModsOptionsInternal options, IntPtr clientData, OnEnumerateModsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000214")]
	[Address(RVA = "0x1B3C790", Offset = "0x1B38790", Length = "0xA4")]
	internal static extern void EOS_Mods_InstallMod(IntPtr handle, ref InstallModOptionsInternal options, IntPtr clientData, OnInstallModCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000215")]
	[Address(RVA = "0x1B3C834", Offset = "0x1B38834", Length = "0x7C")]
	internal static extern void EOS_Mods_ModInfo_Release(IntPtr modInfo);

	[PreserveSig]
	[Token(Token = "0x6000216")]
	[Address(RVA = "0x1B3C8B0", Offset = "0x1B388B0", Length = "0xA4")]
	internal static extern void EOS_Mods_UninstallMod(IntPtr handle, ref UninstallModOptionsInternal options, IntPtr clientData, OnUninstallModCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000217")]
	[Address(RVA = "0x1B3C954", Offset = "0x1B38954", Length = "0xA4")]
	internal static extern void EOS_Mods_UpdateMod(IntPtr handle, ref UpdateModOptionsInternal options, IntPtr clientData, OnUpdateModCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000218")]
	[Address(RVA = "0x1B3C9F8", Offset = "0x1B389F8", Length = "0x84")]
	internal static extern Result EOS_P2P_AcceptConnection(IntPtr handle, ref AcceptConnectionOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000219")]
	[Address(RVA = "0x1B3CA7C", Offset = "0x1B38A7C", Length = "0xA4")]
	internal static extern ulong EOS_P2P_AddNotifyIncomingPacketQueueFull(IntPtr handle, ref AddNotifyIncomingPacketQueueFullOptionsInternal options, IntPtr clientData, OnIncomingPacketQueueFullCallbackInternal incomingPacketQueueFullHandler);

	[PreserveSig]
	[Token(Token = "0x600021A")]
	[Address(RVA = "0x1B3CB20", Offset = "0x1B38B20", Length = "0xA4")]
	internal static extern ulong EOS_P2P_AddNotifyPeerConnectionClosed(IntPtr handle, ref AddNotifyPeerConnectionClosedOptionsInternal options, IntPtr clientData, OnRemoteConnectionClosedCallbackInternal connectionClosedHandler);

	[PreserveSig]
	[Token(Token = "0x600021B")]
	[Address(RVA = "0x1B3CBC4", Offset = "0x1B38BC4", Length = "0xA4")]
	internal static extern ulong EOS_P2P_AddNotifyPeerConnectionEstablished(IntPtr handle, ref AddNotifyPeerConnectionEstablishedOptionsInternal options, IntPtr clientData, OnPeerConnectionEstablishedCallbackInternal connectionEstablishedHandler);

	[PreserveSig]
	[Token(Token = "0x600021C")]
	[Address(RVA = "0x1B3CC68", Offset = "0x1B38C68", Length = "0xA4")]
	internal static extern ulong EOS_P2P_AddNotifyPeerConnectionInterrupted(IntPtr handle, ref AddNotifyPeerConnectionInterruptedOptionsInternal options, IntPtr clientData, OnPeerConnectionInterruptedCallbackInternal connectionInterruptedHandler);

	[PreserveSig]
	[Token(Token = "0x600021D")]
	[Address(RVA = "0x1B3CD0C", Offset = "0x1B38D0C", Length = "0xA4")]
	internal static extern ulong EOS_P2P_AddNotifyPeerConnectionRequest(IntPtr handle, ref AddNotifyPeerConnectionRequestOptionsInternal options, IntPtr clientData, OnIncomingConnectionRequestCallbackInternal connectionRequestHandler);

	[PreserveSig]
	[Token(Token = "0x600021E")]
	[Address(RVA = "0x1B3CDB0", Offset = "0x1B38DB0", Length = "0x84")]
	internal static extern Result EOS_P2P_ClearPacketQueue(IntPtr handle, ref ClearPacketQueueOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600021F")]
	[Address(RVA = "0x1B3CE34", Offset = "0x1B38E34", Length = "0x84")]
	internal static extern Result EOS_P2P_CloseConnection(IntPtr handle, ref CloseConnectionOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000220")]
	[Address(RVA = "0x1B3CEB8", Offset = "0x1B38EB8", Length = "0x84")]
	internal static extern Result EOS_P2P_CloseConnections(IntPtr handle, ref CloseConnectionsOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000221")]
	[Address(RVA = "0x1B3CF3C", Offset = "0x1B38F3C", Length = "0x94")]
	internal static extern Result EOS_P2P_GetNATType(IntPtr handle, ref GetNATTypeOptionsInternal options, out NATType outNATType);

	[PreserveSig]
	[Token(Token = "0x6000222")]
	[Address(RVA = "0x1B3CFD0", Offset = "0x1B38FD0", Length = "0x94")]
	internal static extern Result EOS_P2P_GetNextReceivedPacketSize(IntPtr handle, ref GetNextReceivedPacketSizeOptionsInternal options, out uint outPacketSizeBytes);

	[PreserveSig]
	[Token(Token = "0x6000223")]
	[Address(RVA = "0x1B3D064", Offset = "0x1B39064", Length = "0x94")]
	internal static extern Result EOS_P2P_GetPacketQueueInfo(IntPtr handle, ref GetPacketQueueInfoOptionsInternal options, out PacketQueueInfoInternal outPacketQueueInfo);

	[PreserveSig]
	[Token(Token = "0x6000224")]
	[Address(RVA = "0x1B3D0F8", Offset = "0x1B390F8", Length = "0x9C")]
	internal static extern Result EOS_P2P_GetPortRange(IntPtr handle, ref GetPortRangeOptionsInternal options, out ushort outPort, out ushort outNumAdditionalPortsToTry);

	[PreserveSig]
	[Token(Token = "0x6000225")]
	[Address(RVA = "0x1B3D194", Offset = "0x1B39194", Length = "0x94")]
	internal static extern Result EOS_P2P_GetRelayControl(IntPtr handle, ref GetRelayControlOptionsInternal options, out RelayControl outRelayControl);

	[PreserveSig]
	[Token(Token = "0x6000226")]
	[Address(RVA = "0x1B3D228", Offset = "0x1B39228", Length = "0xA4")]
	internal static extern void EOS_P2P_QueryNATType(IntPtr handle, ref QueryNATTypeOptionsInternal options, IntPtr clientData, OnQueryNATTypeCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000227")]
	[Address(RVA = "0x1B3D2CC", Offset = "0x1B392CC", Length = "0xC4")]
	internal static extern Result EOS_P2P_ReceivePacket(IntPtr handle, ref ReceivePacketOptionsInternal options, out IntPtr outPeerId, IntPtr outSocketId, out byte outChannel, IntPtr outData, out uint outBytesWritten);

	[PreserveSig]
	[Token(Token = "0x6000228")]
	[Address(RVA = "0x1B3D390", Offset = "0x1B39390", Length = "0x84")]
	internal static extern void EOS_P2P_RemoveNotifyIncomingPacketQueueFull(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x6000229")]
	[Address(RVA = "0x1B3D414", Offset = "0x1B39414", Length = "0x84")]
	internal static extern void EOS_P2P_RemoveNotifyPeerConnectionClosed(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x600022A")]
	[Address(RVA = "0x1B3D498", Offset = "0x1B39498", Length = "0x84")]
	internal static extern void EOS_P2P_RemoveNotifyPeerConnectionEstablished(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x600022B")]
	[Address(RVA = "0x1B3D51C", Offset = "0x1B3951C", Length = "0x84")]
	internal static extern void EOS_P2P_RemoveNotifyPeerConnectionInterrupted(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x600022C")]
	[Address(RVA = "0x1B3D5A0", Offset = "0x1B395A0", Length = "0x84")]
	internal static extern void EOS_P2P_RemoveNotifyPeerConnectionRequest(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x600022D")]
	[Address(RVA = "0x1B3D624", Offset = "0x1B39624", Length = "0x84")]
	internal static extern Result EOS_P2P_SendPacket(IntPtr handle, ref SendPacketOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600022E")]
	[Address(RVA = "0x1B3D6A8", Offset = "0x1B396A8", Length = "0x84")]
	internal static extern Result EOS_P2P_SetPacketQueueSize(IntPtr handle, ref SetPacketQueueSizeOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600022F")]
	[Address(RVA = "0x1B3D72C", Offset = "0x1B3972C", Length = "0x84")]
	internal static extern Result EOS_P2P_SetPortRange(IntPtr handle, ref SetPortRangeOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000230")]
	[Address(RVA = "0x1B3D7B0", Offset = "0x1B397B0", Length = "0x84")]
	internal static extern Result EOS_P2P_SetRelayControl(IntPtr handle, ref SetRelayControlOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000231")]
	[Address(RVA = "0x1B3D834", Offset = "0x1B39834", Length = "0x7C")]
	internal static extern Result EOS_Platform_CheckForLauncherAndRestart(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000232")]
	[Address(RVA = "0x1B3D8B0", Offset = "0x1B398B0", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_Create(ref Epic.OnlineServices.Platform.OptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000233")]
	[Address(RVA = "0x1B3D92C", Offset = "0x1B3992C", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetAchievementsInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000234")]
	[Address(RVA = "0x1B3D9A8", Offset = "0x1B399A8", Length = "0x9C")]
	internal static extern Result EOS_Platform_GetActiveCountryCode(IntPtr handle, IntPtr localUserId, IntPtr outBuffer, ref int inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x6000235")]
	[Address(RVA = "0x1B3DA44", Offset = "0x1B39A44", Length = "0x98")]
	internal static extern Result EOS_Platform_GetActiveLocaleCode(IntPtr handle, IntPtr localUserId, IntPtr outBuffer, ref int inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x6000236")]
	[Address(RVA = "0x1B3DADC", Offset = "0x1B39ADC", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetAntiCheatClientInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000237")]
	[Address(RVA = "0x1B3DB58", Offset = "0x1B39B58", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetAntiCheatServerInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000238")]
	[Address(RVA = "0x1B3DBD4", Offset = "0x1B39BD4", Length = "0x7C")]
	internal static extern ApplicationStatus EOS_Platform_GetApplicationStatus(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000239")]
	[Address(RVA = "0x1B3DC50", Offset = "0x1B39C50", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetAuthInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600023A")]
	[Address(RVA = "0x1B3DCCC", Offset = "0x1B39CCC", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetConnectInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600023B")]
	[Address(RVA = "0x1B3DD48", Offset = "0x1B39D48", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetCustomInvitesInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600023C")]
	[Address(RVA = "0x1B3DDC4", Offset = "0x1B39DC4", Length = "0x94")]
	internal static extern Result EOS_Platform_GetDesktopCrossplayStatus(IntPtr handle, ref GetDesktopCrossplayStatusOptionsInternal options, out DesktopCrossplayStatusInfoInternal outDesktopCrossplayStatusInfo);

	[PreserveSig]
	[Token(Token = "0x600023D")]
	[Address(RVA = "0x1B3DE58", Offset = "0x1B39E58", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetEcomInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600023E")]
	[Address(RVA = "0x1B3DED4", Offset = "0x1B39ED4", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetFriendsInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600023F")]
	[Address(RVA = "0x1B3DF50", Offset = "0x1B39F50", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetIntegratedPlatformInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000240")]
	[Address(RVA = "0x1B3DFCC", Offset = "0x1B39FCC", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetKWSInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000241")]
	[Address(RVA = "0x1B3E048", Offset = "0x1B3A048", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetLeaderboardsInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000242")]
	[Address(RVA = "0x1B3E0C4", Offset = "0x1B3A0C4", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetLobbyInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000243")]
	[Address(RVA = "0x1B3E140", Offset = "0x1B3A140", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetMetricsInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000244")]
	[Address(RVA = "0x1B3E1BC", Offset = "0x1B3A1BC", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetModsInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000245")]
	[Address(RVA = "0x1B3E238", Offset = "0x1B3A238", Length = "0x7C")]
	internal static extern NetworkStatus EOS_Platform_GetNetworkStatus(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000246")]
	[Address(RVA = "0x1B3E2B4", Offset = "0x1B3A2B4", Length = "0x94")]
	internal static extern Result EOS_Platform_GetOverrideCountryCode(IntPtr handle, IntPtr outBuffer, ref int inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x6000247")]
	[Address(RVA = "0x1B3E348", Offset = "0x1B3A348", Length = "0x94")]
	internal static extern Result EOS_Platform_GetOverrideLocaleCode(IntPtr handle, IntPtr outBuffer, ref int inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x6000248")]
	[Address(RVA = "0x1B3E3DC", Offset = "0x1B3A3DC", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetP2PInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000249")]
	[Address(RVA = "0x1B3E458", Offset = "0x1B3A458", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetPlayerDataStorageInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600024A")]
	[Address(RVA = "0x1B3E4D4", Offset = "0x1B3A4D4", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetPresenceInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600024B")]
	[Address(RVA = "0x1B3E550", Offset = "0x1B3A550", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetProgressionSnapshotInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600024C")]
	[Address(RVA = "0x1B3E5CC", Offset = "0x1B3A5CC", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetRTCAdminInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600024D")]
	[Address(RVA = "0x1B3E648", Offset = "0x1B3A648", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetRTCInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600024E")]
	[Address(RVA = "0x1B3E6C4", Offset = "0x1B3A6C4", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetReportsInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600024F")]
	[Address(RVA = "0x1B3E740", Offset = "0x1B3A740", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetSanctionsInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000250")]
	[Address(RVA = "0x1B3E7BC", Offset = "0x1B3A7BC", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetSessionsInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000251")]
	[Address(RVA = "0x1B3E838", Offset = "0x1B3A838", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetStatsInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000252")]
	[Address(RVA = "0x1B3E8B4", Offset = "0x1B3A8B4", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetTitleStorageInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000253")]
	[Address(RVA = "0x1B3E930", Offset = "0x1B3A930", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetUIInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000254")]
	[Address(RVA = "0x1B3E9AC", Offset = "0x1B3A9AC", Length = "0x7C")]
	internal static extern IntPtr EOS_Platform_GetUserInfoInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000255")]
	[Address(RVA = "0x1B3EA28", Offset = "0x1B3AA28", Length = "0x7C")]
	internal static extern void EOS_Platform_Release(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000256")]
	[Address(RVA = "0x1B3EAA4", Offset = "0x1B3AAA4", Length = "0x84")]
	internal static extern Result EOS_Platform_SetApplicationStatus(IntPtr handle, ApplicationStatus newStatus);

	[PreserveSig]
	[Token(Token = "0x6000257")]
	[Address(RVA = "0x1B3EB28", Offset = "0x1B3AB28", Length = "0x84")]
	internal static extern Result EOS_Platform_SetNetworkStatus(IntPtr handle, NetworkStatus newStatus);

	[PreserveSig]
	[Token(Token = "0x6000258")]
	[Address(RVA = "0x1B3EBAC", Offset = "0x1B3ABAC", Length = "0x84")]
	internal static extern Result EOS_Platform_SetOverrideCountryCode(IntPtr handle, IntPtr newCountryCode);

	[PreserveSig]
	[Token(Token = "0x6000259")]
	[Address(RVA = "0x1B3EC30", Offset = "0x1B3AC30", Length = "0x84")]
	internal static extern Result EOS_Platform_SetOverrideLocaleCode(IntPtr handle, IntPtr newLocaleCode);

	[PreserveSig]
	[Token(Token = "0x600025A")]
	[Address(RVA = "0x1B3ECB4", Offset = "0x1B3ACB4", Length = "0x7C")]
	internal static extern void EOS_Platform_Tick(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600025B")]
	[Address(RVA = "0x1B3ED30", Offset = "0x1B3AD30", Length = "0x7C")]
	internal static extern Result EOS_PlayerDataStorageFileTransferRequest_CancelRequest(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600025C")]
	[Address(RVA = "0x1B3EDAC", Offset = "0x1B3ADAC", Length = "0x7C")]
	internal static extern Result EOS_PlayerDataStorageFileTransferRequest_GetFileRequestState(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x600025D")]
	[Address(RVA = "0x1B3EE28", Offset = "0x1B3AE28", Length = "0x9C")]
	internal static extern Result EOS_PlayerDataStorageFileTransferRequest_GetFilename(IntPtr handle, uint filenameStringBufferSizeBytes, IntPtr outStringBuffer, out int outStringLength);

	[PreserveSig]
	[Token(Token = "0x600025E")]
	[Address(RVA = "0x1B3EEC4", Offset = "0x1B3AEC4", Length = "0x7C")]
	internal static extern void EOS_PlayerDataStorageFileTransferRequest_Release(IntPtr playerDataStorageFileTransferHandle);

	[PreserveSig]
	[Token(Token = "0x600025F")]
	[Address(RVA = "0x1B3EF40", Offset = "0x1B3AF40", Length = "0x94")]
	internal static extern Result EOS_PlayerDataStorage_CopyFileMetadataAtIndex(IntPtr handle, ref Epic.OnlineServices.PlayerDataStorage.CopyFileMetadataAtIndexOptionsInternal copyFileMetadataOptions, out IntPtr outMetadata);

	[PreserveSig]
	[Token(Token = "0x6000260")]
	[Address(RVA = "0x1B3EFD4", Offset = "0x1B3AFD4", Length = "0x94")]
	internal static extern Result EOS_PlayerDataStorage_CopyFileMetadataByFilename(IntPtr handle, ref Epic.OnlineServices.PlayerDataStorage.CopyFileMetadataByFilenameOptionsInternal copyFileMetadataOptions, out IntPtr outMetadata);

	[PreserveSig]
	[Token(Token = "0x6000261")]
	[Address(RVA = "0x1B3F068", Offset = "0x1B3B068", Length = "0xA4")]
	internal static extern Result EOS_PlayerDataStorage_DeleteCache(IntPtr handle, ref Epic.OnlineServices.PlayerDataStorage.DeleteCacheOptionsInternal options, IntPtr clientData, Epic.OnlineServices.PlayerDataStorage.OnDeleteCacheCompleteCallbackInternal completionCallback);

	[PreserveSig]
	[Token(Token = "0x6000262")]
	[Address(RVA = "0x1B3F10C", Offset = "0x1B3B10C", Length = "0xA0")]
	internal static extern void EOS_PlayerDataStorage_DeleteFile(IntPtr handle, ref DeleteFileOptionsInternal deleteOptions, IntPtr clientData, OnDeleteFileCompleteCallbackInternal completionCallback);

	[PreserveSig]
	[Token(Token = "0x6000263")]
	[Address(RVA = "0x1B3F1AC", Offset = "0x1B3B1AC", Length = "0xA4")]
	internal static extern void EOS_PlayerDataStorage_DuplicateFile(IntPtr handle, ref DuplicateFileOptionsInternal duplicateOptions, IntPtr clientData, OnDuplicateFileCompleteCallbackInternal completionCallback);

	[PreserveSig]
	[Token(Token = "0x6000264")]
	[Address(RVA = "0x1B3F250", Offset = "0x1B3B250", Length = "0x7C")]
	internal static extern void EOS_PlayerDataStorage_FileMetadata_Release(IntPtr fileMetadata);

	[PreserveSig]
	[Token(Token = "0x6000265")]
	[Address(RVA = "0x1B3F2CC", Offset = "0x1B3B2CC", Length = "0x94")]
	internal static extern Result EOS_PlayerDataStorage_GetFileMetadataCount(IntPtr handle, ref Epic.OnlineServices.PlayerDataStorage.GetFileMetadataCountOptionsInternal getFileMetadataCountOptions, out int outFileMetadataCount);

	[PreserveSig]
	[Token(Token = "0x6000266")]
	[Address(RVA = "0x1B3F360", Offset = "0x1B3B360", Length = "0xA4")]
	internal static extern void EOS_PlayerDataStorage_QueryFile(IntPtr handle, ref Epic.OnlineServices.PlayerDataStorage.QueryFileOptionsInternal queryFileOptions, IntPtr clientData, Epic.OnlineServices.PlayerDataStorage.OnQueryFileCompleteCallbackInternal completionCallback);

	[PreserveSig]
	[Token(Token = "0x6000267")]
	[Address(RVA = "0x1B3F404", Offset = "0x1B3B404", Length = "0xA4")]
	internal static extern void EOS_PlayerDataStorage_QueryFileList(IntPtr handle, ref Epic.OnlineServices.PlayerDataStorage.QueryFileListOptionsInternal queryFileListOptions, IntPtr clientData, Epic.OnlineServices.PlayerDataStorage.OnQueryFileListCompleteCallbackInternal completionCallback);

	[PreserveSig]
	[Token(Token = "0x6000268")]
	[Address(RVA = "0x1B3F4A8", Offset = "0x1B3B4A8", Length = "0xA4")]
	internal static extern IntPtr EOS_PlayerDataStorage_ReadFile(IntPtr handle, ref Epic.OnlineServices.PlayerDataStorage.ReadFileOptionsInternal readOptions, IntPtr clientData, Epic.OnlineServices.PlayerDataStorage.OnReadFileCompleteCallbackInternal completionCallback);

	[PreserveSig]
	[Token(Token = "0x6000269")]
	[Address(RVA = "0x1B3F54C", Offset = "0x1B3B54C", Length = "0xA4")]
	internal static extern IntPtr EOS_PlayerDataStorage_WriteFile(IntPtr handle, ref WriteFileOptionsInternal writeOptions, IntPtr clientData, OnWriteFileCompleteCallbackInternal completionCallback);

	[PreserveSig]
	[Token(Token = "0x600026A")]
	[Address(RVA = "0x1B3F5F0", Offset = "0x1B3B5F0", Length = "0x84")]
	internal static extern Result EOS_PresenceModification_DeleteData(IntPtr handle, ref PresenceModificationDeleteDataOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600026B")]
	[Address(RVA = "0x1B3F674", Offset = "0x1B3B674", Length = "0x7C")]
	internal static extern void EOS_PresenceModification_Release(IntPtr presenceModificationHandle);

	[PreserveSig]
	[Token(Token = "0x600026C")]
	[Address(RVA = "0x1B3F6F0", Offset = "0x1B3B6F0", Length = "0x84")]
	internal static extern Result EOS_PresenceModification_SetData(IntPtr handle, ref PresenceModificationSetDataOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600026D")]
	[Address(RVA = "0x1B3F774", Offset = "0x1B3B774", Length = "0x84")]
	internal static extern Result EOS_PresenceModification_SetJoinInfo(IntPtr handle, ref PresenceModificationSetJoinInfoOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600026E")]
	[Address(RVA = "0x1B3F7F8", Offset = "0x1B3B7F8", Length = "0x84")]
	internal static extern Result EOS_PresenceModification_SetRawRichText(IntPtr handle, ref PresenceModificationSetRawRichTextOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600026F")]
	[Address(RVA = "0x1B3F87C", Offset = "0x1B3B87C", Length = "0x84")]
	internal static extern Result EOS_PresenceModification_SetStatus(IntPtr handle, ref PresenceModificationSetStatusOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000270")]
	[Address(RVA = "0x1B3F900", Offset = "0x1B3B900", Length = "0x84")]
	internal static extern Result EOS_PresenceModification_SetTemplateData(IntPtr handle, ref PresenceModificationSetTemplateDataOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000271")]
	[Address(RVA = "0x1B3F984", Offset = "0x1B3B984", Length = "0x84")]
	internal static extern Result EOS_PresenceModification_SetTemplateId(IntPtr handle, ref PresenceModificationSetTemplateIdOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000272")]
	[Address(RVA = "0x1B3FA08", Offset = "0x1B3BA08", Length = "0xA4")]
	internal static extern ulong EOS_Presence_AddNotifyJoinGameAccepted(IntPtr handle, ref AddNotifyJoinGameAcceptedOptionsInternal options, IntPtr clientData, OnJoinGameAcceptedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x6000273")]
	[Address(RVA = "0x1B3FAAC", Offset = "0x1B3BAAC", Length = "0xA4")]
	internal static extern ulong EOS_Presence_AddNotifyOnPresenceChanged(IntPtr handle, ref AddNotifyOnPresenceChangedOptionsInternal options, IntPtr clientData, OnPresenceChangedCallbackInternal notificationHandler);

	[PreserveSig]
	[Token(Token = "0x6000274")]
	[Address(RVA = "0x1B3FB50", Offset = "0x1B3BB50", Length = "0x94")]
	internal static extern Result EOS_Presence_CopyPresence(IntPtr handle, ref CopyPresenceOptionsInternal options, out IntPtr outPresence);

	[PreserveSig]
	[Token(Token = "0x6000275")]
	[Address(RVA = "0x1B3FBE4", Offset = "0x1B3BBE4", Length = "0x94")]
	internal static extern Result EOS_Presence_CreatePresenceModification(IntPtr handle, ref CreatePresenceModificationOptionsInternal options, out IntPtr outPresenceModificationHandle);

	[PreserveSig]
	[Token(Token = "0x6000276")]
	[Address(RVA = "0x1B3FC78", Offset = "0x1B3BC78", Length = "0x9C")]
	internal static extern Result EOS_Presence_GetJoinInfo(IntPtr handle, ref GetJoinInfoOptionsInternal options, IntPtr outBuffer, ref int inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x6000277")]
	[Address(RVA = "0x1B3FD14", Offset = "0x1B3BD14", Length = "0x84")]
	internal static extern int EOS_Presence_HasExplicitPresence(IntPtr handle, ref HasExplicitPresenceOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000278")]
	[Address(RVA = "0x1B3FD98", Offset = "0x1B3BD98", Length = "0x84")]
	internal static extern int EOS_Presence_HasPresence(IntPtr handle, ref HasPresenceOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000279")]
	[Address(RVA = "0x1B3FE1C", Offset = "0x1B3BE1C", Length = "0x7C")]
	internal static extern void EOS_Presence_Info_Release(IntPtr presenceInfo);

	[PreserveSig]
	[Token(Token = "0x600027A")]
	[Address(RVA = "0x1B3FE98", Offset = "0x1B3BE98", Length = "0xA4")]
	internal static extern void EOS_Presence_QueryPresence(IntPtr handle, ref QueryPresenceOptionsInternal options, IntPtr clientData, OnQueryPresenceCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600027B")]
	[Address(RVA = "0x1B3FF3C", Offset = "0x1B3BF3C", Length = "0x84")]
	internal static extern void EOS_Presence_RemoveNotifyJoinGameAccepted(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x600027C")]
	[Address(RVA = "0x1B3FFC0", Offset = "0x1B3BFC0", Length = "0x84")]
	internal static extern void EOS_Presence_RemoveNotifyOnPresenceChanged(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x600027D")]
	[Address(RVA = "0x1B40044", Offset = "0x1B3C044", Length = "0xA4")]
	internal static extern void EOS_Presence_SetPresence(IntPtr handle, ref SetPresenceOptionsInternal options, IntPtr clientData, SetPresenceCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600027E")]
	[Address(RVA = "0x1B400E8", Offset = "0x1B3C0E8", Length = "0x7C")]
	internal static extern IntPtr EOS_ProductUserId_FromString(IntPtr productUserIdString);

	[PreserveSig]
	[Token(Token = "0x600027F")]
	[Address(RVA = "0x1B40164", Offset = "0x1B3C164", Length = "0x7C")]
	internal static extern int EOS_ProductUserId_IsValid(IntPtr accountId);

	[PreserveSig]
	[Token(Token = "0x6000280")]
	[Address(RVA = "0x1B401E0", Offset = "0x1B3C1E0", Length = "0x94")]
	internal static extern Result EOS_ProductUserId_ToString(IntPtr accountId, IntPtr outBuffer, ref int inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x6000281")]
	[Address(RVA = "0x1B40274", Offset = "0x1B3C274", Length = "0x84")]
	internal static extern Result EOS_ProgressionSnapshot_AddProgression(IntPtr handle, ref AddProgressionOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000282")]
	[Address(RVA = "0x1B402F8", Offset = "0x1B3C2F8", Length = "0x94")]
	internal static extern Result EOS_ProgressionSnapshot_BeginSnapshot(IntPtr handle, ref BeginSnapshotOptionsInternal options, out uint outSnapshotId);

	[PreserveSig]
	[Token(Token = "0x6000283")]
	[Address(RVA = "0x1B4038C", Offset = "0x1B3C38C", Length = "0xA4")]
	internal static extern void EOS_ProgressionSnapshot_DeleteSnapshot(IntPtr handle, ref DeleteSnapshotOptionsInternal options, IntPtr clientData, OnDeleteSnapshotCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000284")]
	[Address(RVA = "0x1B40430", Offset = "0x1B3C430", Length = "0x84")]
	internal static extern Result EOS_ProgressionSnapshot_EndSnapshot(IntPtr handle, ref EndSnapshotOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000285")]
	[Address(RVA = "0x1B404B4", Offset = "0x1B3C4B4", Length = "0xA4")]
	internal static extern void EOS_ProgressionSnapshot_SubmitSnapshot(IntPtr handle, ref SubmitSnapshotOptionsInternal options, IntPtr clientData, OnSubmitSnapshotCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000286")]
	[Address(RVA = "0x1B40558", Offset = "0x1B3C558", Length = "0x94")]
	internal static extern Result EOS_RTCAdmin_CopyUserTokenByIndex(IntPtr handle, ref CopyUserTokenByIndexOptionsInternal options, out IntPtr outUserToken);

	[PreserveSig]
	[Token(Token = "0x6000287")]
	[Address(RVA = "0x1B405EC", Offset = "0x1B3C5EC", Length = "0x94")]
	internal static extern Result EOS_RTCAdmin_CopyUserTokenByUserId(IntPtr handle, ref CopyUserTokenByUserIdOptionsInternal options, out IntPtr outUserToken);

	[PreserveSig]
	[Token(Token = "0x6000288")]
	[Address(RVA = "0x1B40680", Offset = "0x1B3C680", Length = "0xA4")]
	internal static extern void EOS_RTCAdmin_Kick(IntPtr handle, ref KickOptionsInternal options, IntPtr clientData, OnKickCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000289")]
	[Address(RVA = "0x1B40724", Offset = "0x1B3C724", Length = "0xA4")]
	internal static extern void EOS_RTCAdmin_QueryJoinRoomToken(IntPtr handle, ref QueryJoinRoomTokenOptionsInternal options, IntPtr clientData, OnQueryJoinRoomTokenCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600028A")]
	[Address(RVA = "0x1B407C8", Offset = "0x1B3C7C8", Length = "0xA4")]
	internal static extern void EOS_RTCAdmin_SetParticipantHardMute(IntPtr handle, ref SetParticipantHardMuteOptionsInternal options, IntPtr clientData, OnSetParticipantHardMuteCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600028B")]
	[Address(RVA = "0x1B4086C", Offset = "0x1B3C86C", Length = "0x7C")]
	internal static extern void EOS_RTCAdmin_UserToken_Release(IntPtr userToken);

	[PreserveSig]
	[Token(Token = "0x600028C")]
	[Address(RVA = "0x1B408E8", Offset = "0x1B3C8E8", Length = "0xA4")]
	internal static extern ulong EOS_RTCAudio_AddNotifyAudioBeforeRender(IntPtr handle, ref AddNotifyAudioBeforeRenderOptionsInternal options, IntPtr clientData, OnAudioBeforeRenderCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600028D")]
	[Address(RVA = "0x1B4098C", Offset = "0x1B3C98C", Length = "0xA4")]
	internal static extern ulong EOS_RTCAudio_AddNotifyAudioBeforeSend(IntPtr handle, ref AddNotifyAudioBeforeSendOptionsInternal options, IntPtr clientData, OnAudioBeforeSendCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600028E")]
	[Address(RVA = "0x1B40A30", Offset = "0x1B3CA30", Length = "0xA4")]
	internal static extern ulong EOS_RTCAudio_AddNotifyAudioDevicesChanged(IntPtr handle, ref AddNotifyAudioDevicesChangedOptionsInternal options, IntPtr clientData, OnAudioDevicesChangedCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600028F")]
	[Address(RVA = "0x1B40AD4", Offset = "0x1B3CAD4", Length = "0xA4")]
	internal static extern ulong EOS_RTCAudio_AddNotifyAudioInputState(IntPtr handle, ref AddNotifyAudioInputStateOptionsInternal options, IntPtr clientData, OnAudioInputStateCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000290")]
	[Address(RVA = "0x1B40B78", Offset = "0x1B3CB78", Length = "0xA4")]
	internal static extern ulong EOS_RTCAudio_AddNotifyAudioOutputState(IntPtr handle, ref AddNotifyAudioOutputStateOptionsInternal options, IntPtr clientData, OnAudioOutputStateCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000291")]
	[Address(RVA = "0x1B40C1C", Offset = "0x1B3CC1C", Length = "0xA4")]
	internal static extern ulong EOS_RTCAudio_AddNotifyParticipantUpdated(IntPtr handle, ref Epic.OnlineServices.RTCAudio.AddNotifyParticipantUpdatedOptionsInternal options, IntPtr clientData, Epic.OnlineServices.RTCAudio.OnParticipantUpdatedCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000292")]
	[Address(RVA = "0x1B40CC0", Offset = "0x1B3CCC0", Length = "0x94")]
	internal static extern Result EOS_RTCAudio_CopyInputDeviceInformationByIndex(IntPtr handle, ref CopyInputDeviceInformationByIndexOptionsInternal options, out IntPtr outInputDeviceInformation);

	[PreserveSig]
	[Token(Token = "0x6000293")]
	[Address(RVA = "0x1B40D54", Offset = "0x1B3CD54", Length = "0x94")]
	internal static extern Result EOS_RTCAudio_CopyOutputDeviceInformationByIndex(IntPtr handle, ref CopyOutputDeviceInformationByIndexOptionsInternal options, out IntPtr outOutputDeviceInformation);

	[PreserveSig]
	[Token(Token = "0x6000294")]
	[Address(RVA = "0x1B40DE8", Offset = "0x1B3CDE8", Length = "0x84")]
	internal static extern IntPtr EOS_RTCAudio_GetAudioInputDeviceByIndex(IntPtr handle, ref GetAudioInputDeviceByIndexOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000295")]
	[Address(RVA = "0x1B40E6C", Offset = "0x1B3CE6C", Length = "0x84")]
	internal static extern uint EOS_RTCAudio_GetAudioInputDevicesCount(IntPtr handle, ref GetAudioInputDevicesCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000296")]
	[Address(RVA = "0x1B40EF0", Offset = "0x1B3CEF0", Length = "0x84")]
	internal static extern IntPtr EOS_RTCAudio_GetAudioOutputDeviceByIndex(IntPtr handle, ref GetAudioOutputDeviceByIndexOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000297")]
	[Address(RVA = "0x1B40F74", Offset = "0x1B3CF74", Length = "0x84")]
	internal static extern uint EOS_RTCAudio_GetAudioOutputDevicesCount(IntPtr handle, ref GetAudioOutputDevicesCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000298")]
	[Address(RVA = "0x1B40FF8", Offset = "0x1B3CFF8", Length = "0x84")]
	internal static extern uint EOS_RTCAudio_GetInputDevicesCount(IntPtr handle, ref GetInputDevicesCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000299")]
	[Address(RVA = "0x1B4107C", Offset = "0x1B3D07C", Length = "0x84")]
	internal static extern uint EOS_RTCAudio_GetOutputDevicesCount(IntPtr handle, ref GetOutputDevicesCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600029A")]
	[Address(RVA = "0x1B41100", Offset = "0x1B3D100", Length = "0x7C")]
	internal static extern void EOS_RTCAudio_InputDeviceInformation_Release(IntPtr deviceInformation);

	[PreserveSig]
	[Token(Token = "0x600029B")]
	[Address(RVA = "0x1B4117C", Offset = "0x1B3D17C", Length = "0x7C")]
	internal static extern void EOS_RTCAudio_OutputDeviceInformation_Release(IntPtr deviceInformation);

	[PreserveSig]
	[Token(Token = "0x600029C")]
	[Address(RVA = "0x1B411F8", Offset = "0x1B3D1F8", Length = "0xA4")]
	internal static extern void EOS_RTCAudio_QueryInputDevicesInformation(IntPtr handle, ref QueryInputDevicesInformationOptionsInternal options, IntPtr clientData, OnQueryInputDevicesInformationCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600029D")]
	[Address(RVA = "0x1B4129C", Offset = "0x1B3D29C", Length = "0xA4")]
	internal static extern void EOS_RTCAudio_QueryOutputDevicesInformation(IntPtr handle, ref QueryOutputDevicesInformationOptionsInternal options, IntPtr clientData, OnQueryOutputDevicesInformationCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600029E")]
	[Address(RVA = "0x1B41340", Offset = "0x1B3D340", Length = "0x84")]
	internal static extern Result EOS_RTCAudio_RegisterPlatformAudioUser(IntPtr handle, ref RegisterPlatformAudioUserOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600029F")]
	[Address(RVA = "0x1B413C4", Offset = "0x1B3D3C4", Length = "0xA4")]
	internal static extern void EOS_RTCAudio_RegisterPlatformUser(IntPtr handle, ref RegisterPlatformUserOptionsInternal options, IntPtr clientData, OnRegisterPlatformUserCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002A0")]
	[Address(RVA = "0x1B41468", Offset = "0x1B3D468", Length = "0x84")]
	internal static extern void EOS_RTCAudio_RemoveNotifyAudioBeforeRender(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60002A1")]
	[Address(RVA = "0x1B414EC", Offset = "0x1B3D4EC", Length = "0x84")]
	internal static extern void EOS_RTCAudio_RemoveNotifyAudioBeforeSend(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60002A2")]
	[Address(RVA = "0x1B41570", Offset = "0x1B3D570", Length = "0x84")]
	internal static extern void EOS_RTCAudio_RemoveNotifyAudioDevicesChanged(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60002A3")]
	[Address(RVA = "0x1B415F4", Offset = "0x1B3D5F4", Length = "0x84")]
	internal static extern void EOS_RTCAudio_RemoveNotifyAudioInputState(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60002A4")]
	[Address(RVA = "0x1B41678", Offset = "0x1B3D678", Length = "0x84")]
	internal static extern void EOS_RTCAudio_RemoveNotifyAudioOutputState(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60002A5")]
	[Address(RVA = "0x1B416FC", Offset = "0x1B3D6FC", Length = "0x84")]
	internal static extern void EOS_RTCAudio_RemoveNotifyParticipantUpdated(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60002A6")]
	[Address(RVA = "0x1B41780", Offset = "0x1B3D780", Length = "0x84")]
	internal static extern Result EOS_RTCAudio_SendAudio(IntPtr handle, ref SendAudioOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002A7")]
	[Address(RVA = "0x1B41804", Offset = "0x1B3D804", Length = "0x84")]
	internal static extern Result EOS_RTCAudio_SetAudioInputSettings(IntPtr handle, ref SetAudioInputSettingsOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002A8")]
	[Address(RVA = "0x1B41888", Offset = "0x1B3D888", Length = "0x84")]
	internal static extern Result EOS_RTCAudio_SetAudioOutputSettings(IntPtr handle, ref SetAudioOutputSettingsOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002A9")]
	[Address(RVA = "0x1B4190C", Offset = "0x1B3D90C", Length = "0xA4")]
	internal static extern void EOS_RTCAudio_SetInputDeviceSettings(IntPtr handle, ref SetInputDeviceSettingsOptionsInternal options, IntPtr clientData, OnSetInputDeviceSettingsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002AA")]
	[Address(RVA = "0x1B419B0", Offset = "0x1B3D9B0", Length = "0xA4")]
	internal static extern void EOS_RTCAudio_SetOutputDeviceSettings(IntPtr handle, ref SetOutputDeviceSettingsOptionsInternal options, IntPtr clientData, OnSetOutputDeviceSettingsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002AB")]
	[Address(RVA = "0x1B41A54", Offset = "0x1B3DA54", Length = "0x84")]
	internal static extern Result EOS_RTCAudio_UnregisterPlatformAudioUser(IntPtr handle, ref UnregisterPlatformAudioUserOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002AC")]
	[Address(RVA = "0x1B41AD8", Offset = "0x1B3DAD8", Length = "0xA4")]
	internal static extern void EOS_RTCAudio_UnregisterPlatformUser(IntPtr handle, ref UnregisterPlatformUserOptionsInternal options, IntPtr clientData, OnUnregisterPlatformUserCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002AD")]
	[Address(RVA = "0x1B41B7C", Offset = "0x1B3DB7C", Length = "0xA4")]
	internal static extern void EOS_RTCAudio_UpdateParticipantVolume(IntPtr handle, ref UpdateParticipantVolumeOptionsInternal options, IntPtr clientData, OnUpdateParticipantVolumeCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002AE")]
	[Address(RVA = "0x1B41C20", Offset = "0x1B3DC20", Length = "0xA4")]
	internal static extern void EOS_RTCAudio_UpdateReceiving(IntPtr handle, ref Epic.OnlineServices.RTCAudio.UpdateReceivingOptionsInternal options, IntPtr clientData, Epic.OnlineServices.RTCAudio.OnUpdateReceivingCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002AF")]
	[Address(RVA = "0x1B41CC4", Offset = "0x1B3DCC4", Length = "0xA4")]
	internal static extern void EOS_RTCAudio_UpdateReceivingVolume(IntPtr handle, ref UpdateReceivingVolumeOptionsInternal options, IntPtr clientData, OnUpdateReceivingVolumeCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002B0")]
	[Address(RVA = "0x1B41D68", Offset = "0x1B3DD68", Length = "0xA4")]
	internal static extern void EOS_RTCAudio_UpdateSending(IntPtr handle, ref Epic.OnlineServices.RTCAudio.UpdateSendingOptionsInternal options, IntPtr clientData, Epic.OnlineServices.RTCAudio.OnUpdateSendingCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002B1")]
	[Address(RVA = "0x1B41E0C", Offset = "0x1B3DE0C", Length = "0xA0")]
	internal static extern void EOS_RTCAudio_UpdateSendingVolume(IntPtr handle, ref UpdateSendingVolumeOptionsInternal options, IntPtr clientData, OnUpdateSendingVolumeCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002B2")]
	[Address(RVA = "0x1B41EAC", Offset = "0x1B3DEAC", Length = "0xA4")]
	internal static extern ulong EOS_RTCData_AddNotifyDataReceived(IntPtr handle, ref AddNotifyDataReceivedOptionsInternal options, IntPtr clientData, OnDataReceivedCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002B3")]
	[Address(RVA = "0x1B41F50", Offset = "0x1B3DF50", Length = "0xA4")]
	internal static extern ulong EOS_RTCData_AddNotifyParticipantUpdated(IntPtr handle, ref Epic.OnlineServices.RTCData.AddNotifyParticipantUpdatedOptionsInternal options, IntPtr clientData, Epic.OnlineServices.RTCData.OnParticipantUpdatedCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002B4")]
	[Address(RVA = "0x1B41FF4", Offset = "0x1B3DFF4", Length = "0x84")]
	internal static extern void EOS_RTCData_RemoveNotifyDataReceived(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60002B5")]
	[Address(RVA = "0x1B42078", Offset = "0x1B3E078", Length = "0x84")]
	internal static extern void EOS_RTCData_RemoveNotifyParticipantUpdated(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60002B6")]
	[Address(RVA = "0x1B420FC", Offset = "0x1B3E0FC", Length = "0x84")]
	internal static extern Result EOS_RTCData_SendData(IntPtr handle, ref SendDataOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002B7")]
	[Address(RVA = "0x1B42180", Offset = "0x1B3E180", Length = "0xA4")]
	internal static extern void EOS_RTCData_UpdateReceiving(IntPtr handle, ref Epic.OnlineServices.RTCData.UpdateReceivingOptionsInternal options, IntPtr clientData, Epic.OnlineServices.RTCData.OnUpdateReceivingCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002B8")]
	[Address(RVA = "0x1B42224", Offset = "0x1B3E224", Length = "0xA4")]
	internal static extern void EOS_RTCData_UpdateSending(IntPtr handle, ref Epic.OnlineServices.RTCData.UpdateSendingOptionsInternal options, IntPtr clientData, Epic.OnlineServices.RTCData.OnUpdateSendingCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002B9")]
	[Address(RVA = "0x1B422C8", Offset = "0x1B3E2C8", Length = "0xA4")]
	internal static extern ulong EOS_RTC_AddNotifyDisconnected(IntPtr handle, ref AddNotifyDisconnectedOptionsInternal options, IntPtr clientData, OnDisconnectedCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002BA")]
	[Address(RVA = "0x1B4236C", Offset = "0x1B3E36C", Length = "0xA4")]
	internal static extern ulong EOS_RTC_AddNotifyParticipantStatusChanged(IntPtr handle, ref AddNotifyParticipantStatusChangedOptionsInternal options, IntPtr clientData, OnParticipantStatusChangedCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002BB")]
	[Address(RVA = "0x1B42410", Offset = "0x1B3E410", Length = "0xA4")]
	internal static extern ulong EOS_RTC_AddNotifyRoomBeforeJoin(IntPtr handle, ref AddNotifyRoomBeforeJoinOptionsInternal options, IntPtr clientData, OnRoomBeforeJoinCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002BC")]
	[Address(RVA = "0x1B424B4", Offset = "0x1B3E4B4", Length = "0xA4")]
	internal static extern ulong EOS_RTC_AddNotifyRoomStatisticsUpdated(IntPtr handle, ref AddNotifyRoomStatisticsUpdatedOptionsInternal options, IntPtr clientData, OnRoomStatisticsUpdatedCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002BD")]
	[Address(RVA = "0x1B42558", Offset = "0x1B3E558", Length = "0xA4")]
	internal static extern void EOS_RTC_BlockParticipant(IntPtr handle, ref BlockParticipantOptionsInternal options, IntPtr clientData, OnBlockParticipantCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002BE")]
	[Address(RVA = "0x1B425FC", Offset = "0x1B3E5FC", Length = "0x7C")]
	internal static extern IntPtr EOS_RTC_GetAudioInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x60002BF")]
	[Address(RVA = "0x1B42678", Offset = "0x1B3E678", Length = "0x7C")]
	internal static extern IntPtr EOS_RTC_GetDataInterface(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x60002C0")]
	[Address(RVA = "0x1B426F4", Offset = "0x1B3E6F4", Length = "0xA4")]
	internal static extern void EOS_RTC_JoinRoom(IntPtr handle, ref JoinRoomOptionsInternal options, IntPtr clientData, OnJoinRoomCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002C1")]
	[Address(RVA = "0x1B42798", Offset = "0x1B3E798", Length = "0xA4")]
	internal static extern void EOS_RTC_LeaveRoom(IntPtr handle, ref LeaveRoomOptionsInternal options, IntPtr clientData, OnLeaveRoomCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002C2")]
	[Address(RVA = "0x1B4283C", Offset = "0x1B3E83C", Length = "0x84")]
	internal static extern void EOS_RTC_RemoveNotifyDisconnected(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60002C3")]
	[Address(RVA = "0x1B428C0", Offset = "0x1B3E8C0", Length = "0x84")]
	internal static extern void EOS_RTC_RemoveNotifyParticipantStatusChanged(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60002C4")]
	[Address(RVA = "0x1B42944", Offset = "0x1B3E944", Length = "0x84")]
	internal static extern void EOS_RTC_RemoveNotifyRoomBeforeJoin(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60002C5")]
	[Address(RVA = "0x1B429C8", Offset = "0x1B3E9C8", Length = "0x84")]
	internal static extern void EOS_RTC_RemoveNotifyRoomStatisticsUpdated(IntPtr handle, ulong notificationId);

	[PreserveSig]
	[Token(Token = "0x60002C6")]
	[Address(RVA = "0x1B42A4C", Offset = "0x1B3EA4C", Length = "0x84")]
	internal static extern Result EOS_RTC_SetRoomSetting(IntPtr handle, ref SetRoomSettingOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002C7")]
	[Address(RVA = "0x1B42AD0", Offset = "0x1B3EAD0", Length = "0x84")]
	internal static extern Result EOS_RTC_SetSetting(IntPtr handle, ref SetSettingOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002C8")]
	[Address(RVA = "0x1B42B54", Offset = "0x1B3EB54", Length = "0xA4")]
	internal static extern void EOS_Reports_SendPlayerBehaviorReport(IntPtr handle, ref SendPlayerBehaviorReportOptionsInternal options, IntPtr clientData, OnSendPlayerBehaviorReportCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002C9")]
	[Address(RVA = "0x1B42BF8", Offset = "0x1B3EBF8", Length = "0x94")]
	internal static extern Result EOS_Sanctions_CopyPlayerSanctionByIndex(IntPtr handle, ref CopyPlayerSanctionByIndexOptionsInternal options, out IntPtr outSanction);

	[PreserveSig]
	[Token(Token = "0x60002CA")]
	[Address(RVA = "0x1B42C8C", Offset = "0x1B3EC8C", Length = "0xA4")]
	internal static extern void EOS_Sanctions_CreatePlayerSanctionAppeal(IntPtr handle, ref CreatePlayerSanctionAppealOptionsInternal options, IntPtr clientData, CreatePlayerSanctionAppealCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002CB")]
	[Address(RVA = "0x1B42D30", Offset = "0x1B3ED30", Length = "0x84")]
	internal static extern uint EOS_Sanctions_GetPlayerSanctionCount(IntPtr handle, ref GetPlayerSanctionCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002CC")]
	[Address(RVA = "0x1B42DB4", Offset = "0x1B3EDB4", Length = "0x7C")]
	internal static extern void EOS_Sanctions_PlayerSanction_Release(IntPtr sanction);

	[PreserveSig]
	[Token(Token = "0x60002CD")]
	[Address(RVA = "0x1B42E30", Offset = "0x1B3EE30", Length = "0xA4")]
	internal static extern void EOS_Sanctions_QueryActivePlayerSanctions(IntPtr handle, ref QueryActivePlayerSanctionsOptionsInternal options, IntPtr clientData, OnQueryActivePlayerSanctionsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002CE")]
	[Address(RVA = "0x1B42ED4", Offset = "0x1B3EED4", Length = "0x7C")]
	internal static extern void EOS_SessionDetails_Attribute_Release(IntPtr sessionAttribute);

	[PreserveSig]
	[Token(Token = "0x60002CF")]
	[Address(RVA = "0x1B42F50", Offset = "0x1B3EF50", Length = "0x94")]
	internal static extern Result EOS_SessionDetails_CopyInfo(IntPtr handle, ref SessionDetailsCopyInfoOptionsInternal options, out IntPtr outSessionInfo);

	[PreserveSig]
	[Token(Token = "0x60002D0")]
	[Address(RVA = "0x1B42FE4", Offset = "0x1B3EFE4", Length = "0x94")]
	internal static extern Result EOS_SessionDetails_CopySessionAttributeByIndex(IntPtr handle, ref SessionDetailsCopySessionAttributeByIndexOptionsInternal options, out IntPtr outSessionAttribute);

	[PreserveSig]
	[Token(Token = "0x60002D1")]
	[Address(RVA = "0x1B43078", Offset = "0x1B3F078", Length = "0x94")]
	internal static extern Result EOS_SessionDetails_CopySessionAttributeByKey(IntPtr handle, ref SessionDetailsCopySessionAttributeByKeyOptionsInternal options, out IntPtr outSessionAttribute);

	[PreserveSig]
	[Token(Token = "0x60002D2")]
	[Address(RVA = "0x1B4310C", Offset = "0x1B3F10C", Length = "0x84")]
	internal static extern uint EOS_SessionDetails_GetSessionAttributeCount(IntPtr handle, ref SessionDetailsGetSessionAttributeCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002D3")]
	[Address(RVA = "0x1B43190", Offset = "0x1B3F190", Length = "0x7C")]
	internal static extern void EOS_SessionDetails_Info_Release(IntPtr sessionInfo);

	[PreserveSig]
	[Token(Token = "0x60002D4")]
	[Address(RVA = "0x1B4320C", Offset = "0x1B3F20C", Length = "0x7C")]
	internal static extern void EOS_SessionDetails_Release(IntPtr sessionHandle);

	[PreserveSig]
	[Token(Token = "0x60002D5")]
	[Address(RVA = "0x1B43288", Offset = "0x1B3F288", Length = "0x84")]
	internal static extern Result EOS_SessionModification_AddAttribute(IntPtr handle, ref SessionModificationAddAttributeOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002D6")]
	[Address(RVA = "0x1B4330C", Offset = "0x1B3F30C", Length = "0x7C")]
	internal static extern void EOS_SessionModification_Release(IntPtr sessionModificationHandle);

	[PreserveSig]
	[Token(Token = "0x60002D7")]
	[Address(RVA = "0x1B43388", Offset = "0x1B3F388", Length = "0x84")]
	internal static extern Result EOS_SessionModification_RemoveAttribute(IntPtr handle, ref SessionModificationRemoveAttributeOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002D8")]
	[Address(RVA = "0x1B4340C", Offset = "0x1B3F40C", Length = "0x84")]
	internal static extern Result EOS_SessionModification_SetAllowedPlatformIds(IntPtr handle, ref SessionModificationSetAllowedPlatformIdsOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002D9")]
	[Address(RVA = "0x1B43490", Offset = "0x1B3F490", Length = "0x84")]
	internal static extern Result EOS_SessionModification_SetBucketId(IntPtr handle, ref SessionModificationSetBucketIdOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002DA")]
	[Address(RVA = "0x1B43514", Offset = "0x1B3F514", Length = "0x84")]
	internal static extern Result EOS_SessionModification_SetHostAddress(IntPtr handle, ref SessionModificationSetHostAddressOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002DB")]
	[Address(RVA = "0x1B43598", Offset = "0x1B3F598", Length = "0x84")]
	internal static extern Result EOS_SessionModification_SetInvitesAllowed(IntPtr handle, ref SessionModificationSetInvitesAllowedOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002DC")]
	[Address(RVA = "0x1B4361C", Offset = "0x1B3F61C", Length = "0x84")]
	internal static extern Result EOS_SessionModification_SetJoinInProgressAllowed(IntPtr handle, ref SessionModificationSetJoinInProgressAllowedOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002DD")]
	[Address(RVA = "0x1B436A0", Offset = "0x1B3F6A0", Length = "0x84")]
	internal static extern Result EOS_SessionModification_SetMaxPlayers(IntPtr handle, ref SessionModificationSetMaxPlayersOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002DE")]
	[Address(RVA = "0x1B43724", Offset = "0x1B3F724", Length = "0x84")]
	internal static extern Result EOS_SessionModification_SetPermissionLevel(IntPtr handle, ref SessionModificationSetPermissionLevelOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002DF")]
	[Address(RVA = "0x1B437A8", Offset = "0x1B3F7A8", Length = "0x94")]
	internal static extern Result EOS_SessionSearch_CopySearchResultByIndex(IntPtr handle, ref SessionSearchCopySearchResultByIndexOptionsInternal options, out IntPtr outSessionHandle);

	[PreserveSig]
	[Token(Token = "0x60002E0")]
	[Address(RVA = "0x1B4383C", Offset = "0x1B3F83C", Length = "0xA4")]
	internal static extern void EOS_SessionSearch_Find(IntPtr handle, ref SessionSearchFindOptionsInternal options, IntPtr clientData, SessionSearchOnFindCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002E1")]
	[Address(RVA = "0x1B438E0", Offset = "0x1B3F8E0", Length = "0x84")]
	internal static extern uint EOS_SessionSearch_GetSearchResultCount(IntPtr handle, ref SessionSearchGetSearchResultCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002E2")]
	[Address(RVA = "0x1B43964", Offset = "0x1B3F964", Length = "0x7C")]
	internal static extern void EOS_SessionSearch_Release(IntPtr sessionSearchHandle);

	[PreserveSig]
	[Token(Token = "0x60002E3")]
	[Address(RVA = "0x1B439E0", Offset = "0x1B3F9E0", Length = "0x84")]
	internal static extern Result EOS_SessionSearch_RemoveParameter(IntPtr handle, ref SessionSearchRemoveParameterOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002E4")]
	[Address(RVA = "0x1B43A64", Offset = "0x1B3FA64", Length = "0x84")]
	internal static extern Result EOS_SessionSearch_SetMaxResults(IntPtr handle, ref SessionSearchSetMaxResultsOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002E5")]
	[Address(RVA = "0x1B43AE8", Offset = "0x1B3FAE8", Length = "0x84")]
	internal static extern Result EOS_SessionSearch_SetParameter(IntPtr handle, ref SessionSearchSetParameterOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002E6")]
	[Address(RVA = "0x1B43B6C", Offset = "0x1B3FB6C", Length = "0x84")]
	internal static extern Result EOS_SessionSearch_SetSessionId(IntPtr handle, ref SessionSearchSetSessionIdOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002E7")]
	[Address(RVA = "0x1B43BF0", Offset = "0x1B3FBF0", Length = "0x84")]
	internal static extern Result EOS_SessionSearch_SetTargetUserId(IntPtr handle, ref SessionSearchSetTargetUserIdOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002E8")]
	[Address(RVA = "0x1B43C74", Offset = "0x1B3FC74", Length = "0xA4")]
	internal static extern ulong EOS_Sessions_AddNotifyJoinSessionAccepted(IntPtr handle, ref AddNotifyJoinSessionAcceptedOptionsInternal options, IntPtr clientData, OnJoinSessionAcceptedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60002E9")]
	[Address(RVA = "0x1B43D18", Offset = "0x1B3FD18", Length = "0xA4")]
	internal static extern ulong EOS_Sessions_AddNotifyLeaveSessionRequested(IntPtr handle, ref AddNotifyLeaveSessionRequestedOptionsInternal options, IntPtr clientData, OnLeaveSessionRequestedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60002EA")]
	[Address(RVA = "0x1B43DBC", Offset = "0x1B3FDBC", Length = "0xA4")]
	internal static extern ulong EOS_Sessions_AddNotifySendSessionNativeInviteRequested(IntPtr handle, ref AddNotifySendSessionNativeInviteRequestedOptionsInternal options, IntPtr clientData, OnSendSessionNativeInviteRequestedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60002EB")]
	[Address(RVA = "0x1B43E60", Offset = "0x1B3FE60", Length = "0xA4")]
	internal static extern ulong EOS_Sessions_AddNotifySessionInviteAccepted(IntPtr handle, ref AddNotifySessionInviteAcceptedOptionsInternal options, IntPtr clientData, OnSessionInviteAcceptedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60002EC")]
	[Address(RVA = "0x1B43F04", Offset = "0x1B3FF04", Length = "0xA4")]
	internal static extern ulong EOS_Sessions_AddNotifySessionInviteReceived(IntPtr handle, ref AddNotifySessionInviteReceivedOptionsInternal options, IntPtr clientData, OnSessionInviteReceivedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60002ED")]
	[Address(RVA = "0x1B43FA8", Offset = "0x1B3FFA8", Length = "0xA4")]
	internal static extern ulong EOS_Sessions_AddNotifySessionInviteRejected(IntPtr handle, ref AddNotifySessionInviteRejectedOptionsInternal options, IntPtr clientData, OnSessionInviteRejectedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x60002EE")]
	[Address(RVA = "0x1B4404C", Offset = "0x1B4004C", Length = "0x94")]
	internal static extern Result EOS_Sessions_CopyActiveSessionHandle(IntPtr handle, ref CopyActiveSessionHandleOptionsInternal options, out IntPtr outSessionHandle);

	[PreserveSig]
	[Token(Token = "0x60002EF")]
	[Address(RVA = "0x1B440E0", Offset = "0x1B400E0", Length = "0x94")]
	internal static extern Result EOS_Sessions_CopySessionHandleByInviteId(IntPtr handle, ref CopySessionHandleByInviteIdOptionsInternal options, out IntPtr outSessionHandle);

	[PreserveSig]
	[Token(Token = "0x60002F0")]
	[Address(RVA = "0x1B44174", Offset = "0x1B40174", Length = "0x94")]
	internal static extern Result EOS_Sessions_CopySessionHandleByUiEventId(IntPtr handle, ref CopySessionHandleByUiEventIdOptionsInternal options, out IntPtr outSessionHandle);

	[PreserveSig]
	[Token(Token = "0x60002F1")]
	[Address(RVA = "0x1B44208", Offset = "0x1B40208", Length = "0x94")]
	internal static extern Result EOS_Sessions_CopySessionHandleForPresence(IntPtr handle, ref CopySessionHandleForPresenceOptionsInternal options, out IntPtr outSessionHandle);

	[PreserveSig]
	[Token(Token = "0x60002F2")]
	[Address(RVA = "0x1B4429C", Offset = "0x1B4029C", Length = "0x94")]
	internal static extern Result EOS_Sessions_CreateSessionModification(IntPtr handle, ref CreateSessionModificationOptionsInternal options, out IntPtr outSessionModificationHandle);

	[PreserveSig]
	[Token(Token = "0x60002F3")]
	[Address(RVA = "0x1B44330", Offset = "0x1B40330", Length = "0x94")]
	internal static extern Result EOS_Sessions_CreateSessionSearch(IntPtr handle, ref CreateSessionSearchOptionsInternal options, out IntPtr outSessionSearchHandle);

	[PreserveSig]
	[Token(Token = "0x60002F4")]
	[Address(RVA = "0x1B443C4", Offset = "0x1B403C4", Length = "0xA4")]
	internal static extern void EOS_Sessions_DestroySession(IntPtr handle, ref DestroySessionOptionsInternal options, IntPtr clientData, OnDestroySessionCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002F5")]
	[Address(RVA = "0x1B44468", Offset = "0x1B40468", Length = "0x84")]
	internal static extern Result EOS_Sessions_DumpSessionState(IntPtr handle, ref DumpSessionStateOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002F6")]
	[Address(RVA = "0x1B444EC", Offset = "0x1B404EC", Length = "0xA4")]
	internal static extern void EOS_Sessions_EndSession(IntPtr handle, ref Epic.OnlineServices.Sessions.EndSessionOptionsInternal options, IntPtr clientData, OnEndSessionCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002F7")]
	[Address(RVA = "0x1B44590", Offset = "0x1B40590", Length = "0x84")]
	internal static extern uint EOS_Sessions_GetInviteCount(IntPtr handle, ref Epic.OnlineServices.Sessions.GetInviteCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002F8")]
	[Address(RVA = "0x1B44614", Offset = "0x1B40614", Length = "0x9C")]
	internal static extern Result EOS_Sessions_GetInviteIdByIndex(IntPtr handle, ref Epic.OnlineServices.Sessions.GetInviteIdByIndexOptionsInternal options, IntPtr outBuffer, ref int inOutBufferLength);

	[PreserveSig]
	[Token(Token = "0x60002F9")]
	[Address(RVA = "0x1B446B0", Offset = "0x1B406B0", Length = "0x84")]
	internal static extern Result EOS_Sessions_IsUserInSession(IntPtr handle, ref IsUserInSessionOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x60002FA")]
	[Address(RVA = "0x1B44734", Offset = "0x1B40734", Length = "0xA4")]
	internal static extern void EOS_Sessions_JoinSession(IntPtr handle, ref JoinSessionOptionsInternal options, IntPtr clientData, OnJoinSessionCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002FB")]
	[Address(RVA = "0x1B447D8", Offset = "0x1B407D8", Length = "0xA4")]
	internal static extern void EOS_Sessions_QueryInvites(IntPtr handle, ref Epic.OnlineServices.Sessions.QueryInvitesOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Sessions.OnQueryInvitesCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002FC")]
	[Address(RVA = "0x1B4487C", Offset = "0x1B4087C", Length = "0xA4")]
	internal static extern void EOS_Sessions_RegisterPlayers(IntPtr handle, ref RegisterPlayersOptionsInternal options, IntPtr clientData, OnRegisterPlayersCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002FD")]
	[Address(RVA = "0x1B44920", Offset = "0x1B40920", Length = "0xA4")]
	internal static extern void EOS_Sessions_RejectInvite(IntPtr handle, ref Epic.OnlineServices.Sessions.RejectInviteOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Sessions.OnRejectInviteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60002FE")]
	[Address(RVA = "0x1B449C4", Offset = "0x1B409C4", Length = "0x84")]
	internal static extern void EOS_Sessions_RemoveNotifyJoinSessionAccepted(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x60002FF")]
	[Address(RVA = "0x1B44A48", Offset = "0x1B40A48", Length = "0x84")]
	internal static extern void EOS_Sessions_RemoveNotifyLeaveSessionRequested(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000300")]
	[Address(RVA = "0x1B44ACC", Offset = "0x1B40ACC", Length = "0x84")]
	internal static extern void EOS_Sessions_RemoveNotifySendSessionNativeInviteRequested(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000301")]
	[Address(RVA = "0x1B44B50", Offset = "0x1B40B50", Length = "0x84")]
	internal static extern void EOS_Sessions_RemoveNotifySessionInviteAccepted(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000302")]
	[Address(RVA = "0x1B44BD4", Offset = "0x1B40BD4", Length = "0x84")]
	internal static extern void EOS_Sessions_RemoveNotifySessionInviteReceived(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000303")]
	[Address(RVA = "0x1B44C58", Offset = "0x1B40C58", Length = "0x84")]
	internal static extern void EOS_Sessions_RemoveNotifySessionInviteRejected(IntPtr handle, ulong inId);

	[PreserveSig]
	[Token(Token = "0x6000304")]
	[Address(RVA = "0x1B44CDC", Offset = "0x1B40CDC", Length = "0xA4")]
	internal static extern void EOS_Sessions_SendInvite(IntPtr handle, ref Epic.OnlineServices.Sessions.SendInviteOptionsInternal options, IntPtr clientData, Epic.OnlineServices.Sessions.OnSendInviteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000305")]
	[Address(RVA = "0x1B44D80", Offset = "0x1B40D80", Length = "0xA4")]
	internal static extern void EOS_Sessions_StartSession(IntPtr handle, ref StartSessionOptionsInternal options, IntPtr clientData, OnStartSessionCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000306")]
	[Address(RVA = "0x1B44E24", Offset = "0x1B40E24", Length = "0xA4")]
	internal static extern void EOS_Sessions_UnregisterPlayers(IntPtr handle, ref UnregisterPlayersOptionsInternal options, IntPtr clientData, OnUnregisterPlayersCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000307")]
	[Address(RVA = "0x1B44EC8", Offset = "0x1B40EC8", Length = "0xA4")]
	internal static extern void EOS_Sessions_UpdateSession(IntPtr handle, ref UpdateSessionOptionsInternal options, IntPtr clientData, OnUpdateSessionCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000308")]
	[Address(RVA = "0x1B44F6C", Offset = "0x1B40F6C", Length = "0x94")]
	internal static extern Result EOS_Sessions_UpdateSessionModification(IntPtr handle, ref UpdateSessionModificationOptionsInternal options, out IntPtr outSessionModificationHandle);

	[PreserveSig]
	[Token(Token = "0x6000309")]
	[Address(RVA = "0x1B45000", Offset = "0x1B41000", Length = "0x64")]
	internal static extern Result EOS_Shutdown();

	[PreserveSig]
	[Token(Token = "0x600030A")]
	[Address(RVA = "0x1B45064", Offset = "0x1B41064", Length = "0x94")]
	internal static extern Result EOS_Stats_CopyStatByIndex(IntPtr handle, ref CopyStatByIndexOptionsInternal options, out IntPtr outStat);

	[PreserveSig]
	[Token(Token = "0x600030B")]
	[Address(RVA = "0x1B450F8", Offset = "0x1B410F8", Length = "0x90")]
	internal static extern Result EOS_Stats_CopyStatByName(IntPtr handle, ref CopyStatByNameOptionsInternal options, out IntPtr outStat);

	[PreserveSig]
	[Token(Token = "0x600030C")]
	[Address(RVA = "0x1B45188", Offset = "0x1B41188", Length = "0x84")]
	internal static extern uint EOS_Stats_GetStatsCount(IntPtr handle, ref GetStatCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600030D")]
	[Address(RVA = "0x1B4520C", Offset = "0x1B4120C", Length = "0xA4")]
	internal static extern void EOS_Stats_IngestStat(IntPtr handle, ref IngestStatOptionsInternal options, IntPtr clientData, OnIngestStatCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600030E")]
	[Address(RVA = "0x1B452B0", Offset = "0x1B412B0", Length = "0xA4")]
	internal static extern void EOS_Stats_QueryStats(IntPtr handle, ref QueryStatsOptionsInternal options, IntPtr clientData, OnQueryStatsCompleteCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x600030F")]
	[Address(RVA = "0x1B45354", Offset = "0x1B41354", Length = "0x7C")]
	internal static extern void EOS_Stats_Stat_Release(IntPtr stat);

	[PreserveSig]
	[Token(Token = "0x6000310")]
	[Address(RVA = "0x1B453D0", Offset = "0x1B413D0", Length = "0x7C")]
	internal static extern Result EOS_TitleStorageFileTransferRequest_CancelRequest(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000311")]
	[Address(RVA = "0x1B4544C", Offset = "0x1B4144C", Length = "0x7C")]
	internal static extern Result EOS_TitleStorageFileTransferRequest_GetFileRequestState(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000312")]
	[Address(RVA = "0x1B454C8", Offset = "0x1B414C8", Length = "0x9C")]
	internal static extern Result EOS_TitleStorageFileTransferRequest_GetFilename(IntPtr handle, uint filenameStringBufferSizeBytes, IntPtr outStringBuffer, out int outStringLength);

	[PreserveSig]
	[Token(Token = "0x6000313")]
	[Address(RVA = "0x1B45564", Offset = "0x1B41564", Length = "0x7C")]
	internal static extern void EOS_TitleStorageFileTransferRequest_Release(IntPtr titleStorageFileTransferHandle);

	[PreserveSig]
	[Token(Token = "0x6000314")]
	[Address(RVA = "0x1B455E0", Offset = "0x1B415E0", Length = "0x94")]
	internal static extern Result EOS_TitleStorage_CopyFileMetadataAtIndex(IntPtr handle, ref Epic.OnlineServices.TitleStorage.CopyFileMetadataAtIndexOptionsInternal options, out IntPtr outMetadata);

	[PreserveSig]
	[Token(Token = "0x6000315")]
	[Address(RVA = "0x1B45674", Offset = "0x1B41674", Length = "0x94")]
	internal static extern Result EOS_TitleStorage_CopyFileMetadataByFilename(IntPtr handle, ref Epic.OnlineServices.TitleStorage.CopyFileMetadataByFilenameOptionsInternal options, out IntPtr outMetadata);

	[PreserveSig]
	[Token(Token = "0x6000316")]
	[Address(RVA = "0x1B45708", Offset = "0x1B41708", Length = "0xA4")]
	internal static extern Result EOS_TitleStorage_DeleteCache(IntPtr handle, ref Epic.OnlineServices.TitleStorage.DeleteCacheOptionsInternal options, IntPtr clientData, Epic.OnlineServices.TitleStorage.OnDeleteCacheCompleteCallbackInternal completionCallback);

	[PreserveSig]
	[Token(Token = "0x6000317")]
	[Address(RVA = "0x1B457AC", Offset = "0x1B417AC", Length = "0x7C")]
	internal static extern void EOS_TitleStorage_FileMetadata_Release(IntPtr fileMetadata);

	[PreserveSig]
	[Token(Token = "0x6000318")]
	[Address(RVA = "0x1B45828", Offset = "0x1B41828", Length = "0x84")]
	internal static extern uint EOS_TitleStorage_GetFileMetadataCount(IntPtr handle, ref Epic.OnlineServices.TitleStorage.GetFileMetadataCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000319")]
	[Address(RVA = "0x1B458AC", Offset = "0x1B418AC", Length = "0xA4")]
	internal static extern void EOS_TitleStorage_QueryFile(IntPtr handle, ref Epic.OnlineServices.TitleStorage.QueryFileOptionsInternal options, IntPtr clientData, Epic.OnlineServices.TitleStorage.OnQueryFileCompleteCallbackInternal completionCallback);

	[PreserveSig]
	[Token(Token = "0x600031A")]
	[Address(RVA = "0x1B45950", Offset = "0x1B41950", Length = "0xA4")]
	internal static extern void EOS_TitleStorage_QueryFileList(IntPtr handle, ref Epic.OnlineServices.TitleStorage.QueryFileListOptionsInternal options, IntPtr clientData, Epic.OnlineServices.TitleStorage.OnQueryFileListCompleteCallbackInternal completionCallback);

	[PreserveSig]
	[Token(Token = "0x600031B")]
	[Address(RVA = "0x1B459F4", Offset = "0x1B419F4", Length = "0xA4")]
	internal static extern IntPtr EOS_TitleStorage_ReadFile(IntPtr handle, ref Epic.OnlineServices.TitleStorage.ReadFileOptionsInternal options, IntPtr clientData, Epic.OnlineServices.TitleStorage.OnReadFileCompleteCallbackInternal completionCallback);

	[PreserveSig]
	[Token(Token = "0x600031C")]
	[Address(RVA = "0x1B45A98", Offset = "0x1B41A98", Length = "0x84")]
	internal static extern Result EOS_UI_AcknowledgeEventId(IntPtr handle, ref AcknowledgeEventIdOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600031D")]
	[Address(RVA = "0x1B45B1C", Offset = "0x1B41B1C", Length = "0xA4")]
	internal static extern ulong EOS_UI_AddNotifyDisplaySettingsUpdated(IntPtr handle, ref AddNotifyDisplaySettingsUpdatedOptionsInternal options, IntPtr clientData, OnDisplaySettingsUpdatedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x600031E")]
	[Address(RVA = "0x1B45BC0", Offset = "0x1B41BC0", Length = "0xA4")]
	internal static extern ulong EOS_UI_AddNotifyMemoryMonitor(IntPtr handle, ref AddNotifyMemoryMonitorOptionsInternal options, IntPtr clientData, OnMemoryMonitorCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x600031F")]
	[Address(RVA = "0x1B45C64", Offset = "0x1B41C64", Length = "0xA4")]
	internal static extern ulong EOS_UI_AddNotifyOnScreenKeyboardRequested(IntPtr handle, ref AddNotifyOnScreenKeyboardRequestedOptionsInternal options, IntPtr clientData, OnScreenKeyboardRequestedCallbackInternal notificationFn);

	[PreserveSig]
	[Token(Token = "0x6000320")]
	[Address(RVA = "0x1B45D08", Offset = "0x1B41D08", Length = "0x84")]
	internal static extern Result EOS_UI_ConfigureOnScreenKeyboard(IntPtr handle, ref ConfigureOnScreenKeyboardOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000321")]
	[Address(RVA = "0x1B45D8C", Offset = "0x1B41D8C", Length = "0x84")]
	internal static extern int EOS_UI_GetFriendsExclusiveInput(IntPtr handle, ref GetFriendsExclusiveInputOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000322")]
	[Address(RVA = "0x1B45E10", Offset = "0x1B41E10", Length = "0x84")]
	internal static extern int EOS_UI_GetFriendsVisible(IntPtr handle, ref GetFriendsVisibleOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000323")]
	[Address(RVA = "0x1B45E94", Offset = "0x1B41E94", Length = "0x7C")]
	internal static extern NotificationLocation EOS_UI_GetNotificationLocationPreference(IntPtr handle);

	[PreserveSig]
	[Token(Token = "0x6000324")]
	[Address(RVA = "0x1B45F10", Offset = "0x1B41F10", Length = "0x84")]
	internal static extern InputStateButtonFlags EOS_UI_GetToggleFriendsButton(IntPtr handle, ref GetToggleFriendsButtonOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000325")]
	[Address(RVA = "0x1B45F94", Offset = "0x1B41F94", Length = "0x84")]
	internal static extern KeyCombination EOS_UI_GetToggleFriendsKey(IntPtr handle, ref GetToggleFriendsKeyOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000326")]
	[Address(RVA = "0x1B46018", Offset = "0x1B42018", Length = "0xA4")]
	internal static extern void EOS_UI_HideFriends(IntPtr handle, ref HideFriendsOptionsInternal options, IntPtr clientData, OnHideFriendsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000327")]
	[Address(RVA = "0x1B460BC", Offset = "0x1B420BC", Length = "0x84")]
	internal static extern int EOS_UI_IsSocialOverlayPaused(IntPtr handle, ref IsSocialOverlayPausedOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000328")]
	[Address(RVA = "0x1B46140", Offset = "0x1B42140", Length = "0x84")]
	internal static extern int EOS_UI_IsValidButtonCombination(IntPtr handle, InputStateButtonFlags buttonCombination);

	[PreserveSig]
	[Token(Token = "0x6000329")]
	[Address(RVA = "0x1B461C4", Offset = "0x1B421C4", Length = "0x84")]
	internal static extern int EOS_UI_IsValidKeyCombination(IntPtr handle, KeyCombination keyCombination);

	[PreserveSig]
	[Token(Token = "0x600032A")]
	[Address(RVA = "0x1B46248", Offset = "0x1B42248", Length = "0x84")]
	internal static extern Result EOS_UI_PauseSocialOverlay(IntPtr handle, ref PauseSocialOverlayOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600032B")]
	[Address(RVA = "0x1B462CC", Offset = "0x1B422CC", Length = "0x84")]
	internal static extern Result EOS_UI_PrePresent(IntPtr handle, ref PrePresentOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x600032C")]
	[Address(RVA = "0x1B46350", Offset = "0x1B42350", Length = "0x84")]
	internal static extern void EOS_UI_RemoveNotifyDisplaySettingsUpdated(IntPtr handle, ulong id);

	[PreserveSig]
	[Token(Token = "0x600032D")]
	[Address(RVA = "0x1B463D4", Offset = "0x1B423D4", Length = "0x84")]
	internal static extern void EOS_UI_RemoveNotifyMemoryMonitor(IntPtr handle, ulong id);

	[PreserveSig]
	[Token(Token = "0x600032E")]
	[Address(RVA = "0x1B46458", Offset = "0x1B42458", Length = "0x84")]
	internal static extern void EOS_UI_RemoveNotifyOnScreenKeyboardRequested(IntPtr handle, ulong id);

	[PreserveSig]
	[Token(Token = "0x600032F")]
	[Address(RVA = "0x1B464DC", Offset = "0x1B424DC", Length = "0x84")]
	internal static extern Result EOS_UI_ReportInputState(IntPtr handle, ref ReportInputStateOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000330")]
	[Address(RVA = "0x1B46560", Offset = "0x1B42560", Length = "0x84")]
	internal static extern Result EOS_UI_SetDisplayPreference(IntPtr handle, ref SetDisplayPreferenceOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000331")]
	[Address(RVA = "0x1B465E4", Offset = "0x1B425E4", Length = "0x84")]
	internal static extern Result EOS_UI_SetToggleFriendsButton(IntPtr handle, ref SetToggleFriendsButtonOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000332")]
	[Address(RVA = "0x1B46668", Offset = "0x1B42668", Length = "0x84")]
	internal static extern Result EOS_UI_SetToggleFriendsKey(IntPtr handle, ref SetToggleFriendsKeyOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000333")]
	[Address(RVA = "0x1B466EC", Offset = "0x1B426EC", Length = "0xA4")]
	internal static extern void EOS_UI_ShowBlockPlayer(IntPtr handle, ref ShowBlockPlayerOptionsInternal options, IntPtr clientData, OnShowBlockPlayerCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000334")]
	[Address(RVA = "0x1B46790", Offset = "0x1B42790", Length = "0xA4")]
	internal static extern void EOS_UI_ShowFriends(IntPtr handle, ref ShowFriendsOptionsInternal options, IntPtr clientData, OnShowFriendsCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000335")]
	[Address(RVA = "0x1B46834", Offset = "0x1B42834", Length = "0xA4")]
	internal static extern void EOS_UI_ShowNativeProfile(IntPtr handle, ref ShowNativeProfileOptionsInternal options, IntPtr clientData, OnShowNativeProfileCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000336")]
	[Address(RVA = "0x1B468D8", Offset = "0x1B428D8", Length = "0xA4")]
	internal static extern void EOS_UI_ShowReportPlayer(IntPtr handle, ref ShowReportPlayerOptionsInternal options, IntPtr clientData, OnShowReportPlayerCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000337")]
	[Address(RVA = "0x1B4697C", Offset = "0x1B4297C", Length = "0x7C")]
	internal static extern void EOS_UserInfo_BestDisplayName_Release(IntPtr bestDisplayName);

	[PreserveSig]
	[Token(Token = "0x6000338")]
	[Address(RVA = "0x1B469F8", Offset = "0x1B429F8", Length = "0x94")]
	internal static extern Result EOS_UserInfo_CopyBestDisplayName(IntPtr handle, ref CopyBestDisplayNameOptionsInternal options, out IntPtr outBestDisplayName);

	[PreserveSig]
	[Token(Token = "0x6000339")]
	[Address(RVA = "0x1B46A8C", Offset = "0x1B42A8C", Length = "0x94")]
	internal static extern Result EOS_UserInfo_CopyBestDisplayNameWithPlatform(IntPtr handle, ref CopyBestDisplayNameWithPlatformOptionsInternal options, out IntPtr outBestDisplayName);

	[PreserveSig]
	[Token(Token = "0x600033A")]
	[Address(RVA = "0x1B46B20", Offset = "0x1B42B20", Length = "0x94")]
	internal static extern Result EOS_UserInfo_CopyExternalUserInfoByAccountId(IntPtr handle, ref CopyExternalUserInfoByAccountIdOptionsInternal options, out IntPtr outExternalUserInfo);

	[PreserveSig]
	[Token(Token = "0x600033B")]
	[Address(RVA = "0x1B46BB4", Offset = "0x1B42BB4", Length = "0x94")]
	internal static extern Result EOS_UserInfo_CopyExternalUserInfoByAccountType(IntPtr handle, ref CopyExternalUserInfoByAccountTypeOptionsInternal options, out IntPtr outExternalUserInfo);

	[PreserveSig]
	[Token(Token = "0x600033C")]
	[Address(RVA = "0x1B46C48", Offset = "0x1B42C48", Length = "0x94")]
	internal static extern Result EOS_UserInfo_CopyExternalUserInfoByIndex(IntPtr handle, ref CopyExternalUserInfoByIndexOptionsInternal options, out IntPtr outExternalUserInfo);

	[PreserveSig]
	[Token(Token = "0x600033D")]
	[Address(RVA = "0x1B46CDC", Offset = "0x1B42CDC", Length = "0x94")]
	internal static extern Result EOS_UserInfo_CopyUserInfo(IntPtr handle, ref CopyUserInfoOptionsInternal options, out IntPtr outUserInfo);

	[PreserveSig]
	[Token(Token = "0x600033E")]
	[Address(RVA = "0x1B46D70", Offset = "0x1B42D70", Length = "0x7C")]
	internal static extern void EOS_UserInfo_ExternalUserInfo_Release(IntPtr externalUserInfo);

	[PreserveSig]
	[Token(Token = "0x600033F")]
	[Address(RVA = "0x1B46DEC", Offset = "0x1B42DEC", Length = "0x84")]
	internal static extern uint EOS_UserInfo_GetExternalUserInfoCount(IntPtr handle, ref GetExternalUserInfoCountOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000340")]
	[Address(RVA = "0x1B46E70", Offset = "0x1B42E70", Length = "0x84")]
	internal static extern uint EOS_UserInfo_GetLocalPlatformType(IntPtr handle, ref GetLocalPlatformTypeOptionsInternal options);

	[PreserveSig]
	[Token(Token = "0x6000341")]
	[Address(RVA = "0x1B46EF4", Offset = "0x1B42EF4", Length = "0xA4")]
	internal static extern void EOS_UserInfo_QueryUserInfo(IntPtr handle, ref QueryUserInfoOptionsInternal options, IntPtr clientData, OnQueryUserInfoCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000342")]
	[Address(RVA = "0x1B46F98", Offset = "0x1B42F98", Length = "0xA4")]
	internal static extern void EOS_UserInfo_QueryUserInfoByDisplayName(IntPtr handle, ref QueryUserInfoByDisplayNameOptionsInternal options, IntPtr clientData, OnQueryUserInfoByDisplayNameCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000343")]
	[Address(RVA = "0x1B4703C", Offset = "0x1B4303C", Length = "0xA4")]
	internal static extern void EOS_UserInfo_QueryUserInfoByExternalAccount(IntPtr handle, ref QueryUserInfoByExternalAccountOptionsInternal options, IntPtr clientData, OnQueryUserInfoByExternalAccountCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x6000344")]
	[Address(RVA = "0x1B470E0", Offset = "0x1B430E0", Length = "0x7C")]
	internal static extern void EOS_UserInfo_Release(IntPtr userInfo);
}
