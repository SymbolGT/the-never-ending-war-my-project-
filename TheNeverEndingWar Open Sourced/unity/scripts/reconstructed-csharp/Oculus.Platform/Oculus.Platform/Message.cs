using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x2000037")]
public class Message<T> : Message
{
	[Token(Token = "0x2000038")]
	public new delegate void Callback(Message<T> message);

	[Token(Token = "0x4000045")]
	private static readonly JsonSerializerSettings DeserializationSettings;

	[Token(Token = "0x4000046")]
	[FieldOffset(Offset = "0x0")]
	public T Data;

	[Token(Token = "0x17000019")]
	public Type DataType
	{
		[Token(Token = "0x60000EC")]
		[Address(RVA = "0x216ED04", Offset = "0x216AD04", Length = "0x34")]
		get
		{
			nint num = 0;
			// not recovered: Unmanaged memory load: [v7 @ X8_v3 (Il2CppMethodRgctx<Oculus.Platform.Message`1::get_DataType>)+18]
			return System.Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		}
	}

	[Token(Token = "0x60000B0")]
	[Address(RVA = "0x216E9FC", Offset = "0x216A9FC", Length = "0x8")]
	public override AchievementDefinitionList GetAchievementDefinitions()
	{
		return null;
	}

	[Token(Token = "0x60000B1")]
	[Address(RVA = "0x216EA04", Offset = "0x216AA04", Length = "0x8")]
	public override AchievementProgressList GetAchievementProgressList()
	{
		return null;
	}

	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x216EA0C", Offset = "0x216AA0C", Length = "0x8")]
	public override AchievementUpdate GetAchievementUpdate()
	{
		return null;
	}

	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x216EA14", Offset = "0x216AA14", Length = "0x8")]
	public override AppDownloadProgressResult GetAppDownloadProgressResult()
	{
		return null;
	}

	[Token(Token = "0x60000B4")]
	[Address(RVA = "0x216EA1C", Offset = "0x216AA1C", Length = "0x8")]
	public override AppDownloadResult GetAppDownloadResult()
	{
		return null;
	}

	[Token(Token = "0x60000B5")]
	[Address(RVA = "0x216EA24", Offset = "0x216AA24", Length = "0x8")]
	public override ApplicationInviteList GetApplicationInviteList()
	{
		return null;
	}

	[Token(Token = "0x60000B6")]
	[Address(RVA = "0x216EA2C", Offset = "0x216AA2C", Length = "0x8")]
	public override ApplicationVersion GetApplicationVersion()
	{
		return null;
	}

	[Token(Token = "0x60000B7")]
	[Address(RVA = "0x216EA34", Offset = "0x216AA34", Length = "0x8")]
	public override AssetDetails GetAssetDetails()
	{
		return null;
	}

	[Token(Token = "0x60000B8")]
	[Address(RVA = "0x216EA3C", Offset = "0x216AA3C", Length = "0x8")]
	public override AssetDetailsList GetAssetDetailsList()
	{
		return null;
	}

	[Token(Token = "0x60000B9")]
	[Address(RVA = "0x216EA44", Offset = "0x216AA44", Length = "0x8")]
	public override AssetFileDeleteResult GetAssetFileDeleteResult()
	{
		return null;
	}

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x216EA4C", Offset = "0x216AA4C", Length = "0x8")]
	public override AssetFileDownloadCancelResult GetAssetFileDownloadCancelResult()
	{
		return null;
	}

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x216EA54", Offset = "0x216AA54", Length = "0x8")]
	public override AssetFileDownloadResult GetAssetFileDownloadResult()
	{
		return null;
	}

	[Token(Token = "0x60000BC")]
	[Address(RVA = "0x216EA5C", Offset = "0x216AA5C", Length = "0x8")]
	public override AssetFileDownloadUpdate GetAssetFileDownloadUpdate()
	{
		return null;
	}

	[Token(Token = "0x60000BD")]
	[Address(RVA = "0x216EA64", Offset = "0x216AA64", Length = "0x8")]
	public override AvatarEditorResult GetAvatarEditorResult()
	{
		return null;
	}

	[Token(Token = "0x60000BE")]
	[Address(RVA = "0x216EA6C", Offset = "0x216AA6C", Length = "0x8")]
	public override BlockedUserList GetBlockedUserList()
	{
		return null;
	}

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0x216EA74", Offset = "0x216AA74", Length = "0x8")]
	public override Challenge GetChallenge()
	{
		return null;
	}

	[Token(Token = "0x60000C0")]
	[Address(RVA = "0x216EA7C", Offset = "0x216AA7C", Length = "0x8")]
	public override ChallengeEntryList GetChallengeEntryList()
	{
		return null;
	}

	[Token(Token = "0x60000C1")]
	[Address(RVA = "0x216EA84", Offset = "0x216AA84", Length = "0x8")]
	public override ChallengeList GetChallengeList()
	{
		return null;
	}

	[Token(Token = "0x60000C2")]
	[Address(RVA = "0x216EA8C", Offset = "0x216AA8C", Length = "0x8")]
	public override DestinationList GetDestinationList()
	{
		return null;
	}

	[Token(Token = "0x60000C3")]
	[Address(RVA = "0x216EA94", Offset = "0x216AA94", Length = "0x8")]
	public override GroupPresenceJoinIntent GetGroupPresenceJoinIntent()
	{
		return null;
	}

	[Token(Token = "0x60000C4")]
	[Address(RVA = "0x216EA9C", Offset = "0x216AA9C", Length = "0x8")]
	public override GroupPresenceLeaveIntent GetGroupPresenceLeaveIntent()
	{
		return null;
	}

	[Token(Token = "0x60000C5")]
	[Address(RVA = "0x216EAA4", Offset = "0x216AAA4", Length = "0x8")]
	public override InvitePanelResultInfo GetInvitePanelResultInfo()
	{
		return null;
	}

	[Token(Token = "0x60000C6")]
	[Address(RVA = "0x216EAAC", Offset = "0x216AAAC", Length = "0x8")]
	public override LaunchBlockFlowResult GetLaunchBlockFlowResult()
	{
		return null;
	}

	[Token(Token = "0x60000C7")]
	[Address(RVA = "0x216EAB4", Offset = "0x216AAB4", Length = "0x8")]
	public override LaunchFriendRequestFlowResult GetLaunchFriendRequestFlowResult()
	{
		return null;
	}

	[Token(Token = "0x60000C8")]
	[Address(RVA = "0x216EABC", Offset = "0x216AABC", Length = "0x8")]
	public override LaunchInvitePanelFlowResult GetLaunchInvitePanelFlowResult()
	{
		return null;
	}

	[Token(Token = "0x60000C9")]
	[Address(RVA = "0x216EAC4", Offset = "0x216AAC4", Length = "0x8")]
	public override LaunchReportFlowResult GetLaunchReportFlowResult()
	{
		return null;
	}

	[Token(Token = "0x60000CA")]
	[Address(RVA = "0x216EACC", Offset = "0x216AACC", Length = "0x8")]
	public override LaunchUnblockFlowResult GetLaunchUnblockFlowResult()
	{
		return null;
	}

	[Token(Token = "0x60000CB")]
	[Address(RVA = "0x216EAD4", Offset = "0x216AAD4", Length = "0x54")]
	public override bool GetLeaderboardDidUpdate()
	{
		nint num = 0;
		// not recovered: Method not found @1833988
		object obj = default;
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [3CDA688]
			object obj2 = 0;
			object obj3 = obj2;
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v29 @ X8_v5+40]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v28 @ X1_v3+40]
			if (num2 == 0)
			{
				// not recovered: Unmanaged memory load: [v10 @ X0_v2+10]
				return false;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
		}
		InvalidCastException ex2 = new InvalidCastException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x60000CC")]
	[Address(RVA = "0x216EB28", Offset = "0x216AB28", Length = "0x8")]
	public override LeaderboardEntryList GetLeaderboardEntryList()
	{
		return null;
	}

	[Token(Token = "0x60000CD")]
	[Address(RVA = "0x216EB30", Offset = "0x216AB30", Length = "0x8")]
	public override LeaderboardList GetLeaderboardList()
	{
		return null;
	}

	[Token(Token = "0x60000CE")]
	[Address(RVA = "0x216EB38", Offset = "0x216AB38", Length = "0x8")]
	public override LinkedAccountList GetLinkedAccountList()
	{
		return null;
	}

	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x216EB40", Offset = "0x216AB40", Length = "0x8")]
	public override LivestreamingStartResult GetLivestreamingStartResult()
	{
		return null;
	}

	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x216EB48", Offset = "0x216AB48", Length = "0x8")]
	public override LivestreamingStatus GetLivestreamingStatus()
	{
		return null;
	}

	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x216EB50", Offset = "0x216AB50", Length = "0x8")]
	public override MicrophoneAvailabilityState GetMicrophoneAvailabilityState()
	{
		return null;
	}

	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x216EB58", Offset = "0x216AB58", Length = "0x8")]
	public override NetSyncConnection GetNetSyncConnection()
	{
		return null;
	}

	[Token(Token = "0x60000D3")]
	[Address(RVA = "0x216EB60", Offset = "0x216AB60", Length = "0x8")]
	public override NetSyncSessionList GetNetSyncSessionList()
	{
		return null;
	}

	[Token(Token = "0x60000D4")]
	[Address(RVA = "0x216EB68", Offset = "0x216AB68", Length = "0x8")]
	public override NetSyncSessionsChangedNotification GetNetSyncSessionsChangedNotification()
	{
		return null;
	}

	[Token(Token = "0x60000D5")]
	[Address(RVA = "0x216EB70", Offset = "0x216AB70", Length = "0x8")]
	public override NetSyncSetSessionPropertyResult GetNetSyncSetSessionPropertyResult()
	{
		return null;
	}

	[Token(Token = "0x60000D6")]
	[Address(RVA = "0x216EB78", Offset = "0x216AB78", Length = "0x8")]
	public override NetSyncVoipAttenuationValueList GetNetSyncVoipAttenuationValueList()
	{
		return null;
	}

	[Token(Token = "0x60000D7")]
	[Address(RVA = "0x216EB80", Offset = "0x216AB80", Length = "0x8")]
	public override OrgScopedID GetOrgScopedID()
	{
		return null;
	}

	[Token(Token = "0x60000D8")]
	[Address(RVA = "0x216EB88", Offset = "0x216AB88", Length = "0x8")]
	public override Party GetParty()
	{
		return null;
	}

	[Token(Token = "0x60000D9")]
	[Address(RVA = "0x216EB90", Offset = "0x216AB90", Length = "0x8")]
	public override PartyID GetPartyID()
	{
		return null;
	}

	[Token(Token = "0x60000DA")]
	[Address(RVA = "0x216EB98", Offset = "0x216AB98", Length = "0x8")]
	public override PartyUpdateNotification GetPartyUpdateNotification()
	{
		return null;
	}

	[Token(Token = "0x60000DB")]
	[Address(RVA = "0x216EBA0", Offset = "0x216ABA0", Length = "0x8")]
	public override PlatformInitialize GetPlatformInitialize()
	{
		return null;
	}

	[Token(Token = "0x60000DC")]
	[Address(RVA = "0x216EBA8", Offset = "0x216ABA8", Length = "0x8")]
	public override ProductList GetProductList()
	{
		return null;
	}

	[Token(Token = "0x60000DD")]
	[Address(RVA = "0x216EBB0", Offset = "0x216ABB0", Length = "0x8")]
	public override Purchase GetPurchase()
	{
		return null;
	}

	[Token(Token = "0x60000DE")]
	[Address(RVA = "0x216EBB8", Offset = "0x216ABB8", Length = "0x8")]
	public override PurchaseList GetPurchaseList()
	{
		return null;
	}

	[Token(Token = "0x60000DF")]
	[Address(RVA = "0x216EBC0", Offset = "0x216ABC0", Length = "0x8")]
	public override PushNotificationResult GetPushNotificationResult()
	{
		return null;
	}

	[Token(Token = "0x60000E0")]
	[Address(RVA = "0x216EBC8", Offset = "0x216ABC8", Length = "0x8")]
	public override RejoinDialogResult GetRejoinDialogResult()
	{
		return null;
	}

	[Token(Token = "0x60000E1")]
	[Address(RVA = "0x216EBD0", Offset = "0x216ABD0", Length = "0x8")]
	public override SdkAccountList GetSdkAccountList()
	{
		return null;
	}

	[Token(Token = "0x60000E2")]
	[Address(RVA = "0x216EBD8", Offset = "0x216ABD8", Length = "0x8")]
	public override SendInvitesResult GetSendInvitesResult()
	{
		return null;
	}

	[Token(Token = "0x60000E3")]
	[Address(RVA = "0x216EBE0", Offset = "0x216ABE0", Length = "0x8")]
	public override ShareMediaResult GetShareMediaResult()
	{
		return null;
	}

	[Token(Token = "0x60000E4")]
	[Address(RVA = "0x216EBE8", Offset = "0x216ABE8", Length = "0x8")]
	public override string GetString()
	{
		return null;
	}

	[Token(Token = "0x60000E5")]
	[Address(RVA = "0x216EBF0", Offset = "0x216ABF0", Length = "0x8")]
	public override SystemVoipState GetSystemVoipState()
	{
		return null;
	}

	[Token(Token = "0x60000E6")]
	[Address(RVA = "0x216EBF8", Offset = "0x216ABF8", Length = "0x8")]
	public override User GetUser()
	{
		return null;
	}

	[Token(Token = "0x60000E7")]
	[Address(RVA = "0x216EC00", Offset = "0x216AC00", Length = "0x8")]
	public override UserAccountAgeCategory GetUserAccountAgeCategory()
	{
		return null;
	}

	[Token(Token = "0x60000E8")]
	[Address(RVA = "0x216EC08", Offset = "0x216AC08", Length = "0x8")]
	public override UserCapabilityList GetUserCapabilityList()
	{
		return null;
	}

	[Token(Token = "0x60000E9")]
	[Address(RVA = "0x216EC10", Offset = "0x216AC10", Length = "0x8")]
	public override UserList GetUserList()
	{
		return null;
	}

	[Token(Token = "0x60000EA")]
	[Address(RVA = "0x216EC18", Offset = "0x216AC18", Length = "0x8")]
	public override UserProof GetUserProof()
	{
		return null;
	}

	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x216EC20", Offset = "0x216AC20", Length = "0xE4")]
	public Message(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(requestID, sessionID, cookie, data, status)
	{
		nint num = 0;
		// not recovered: Unmanaged memory load: [v61 @ X9_v1 (Il2CppMethodRgctx<Oculus.Platform.Message`1::.ctor>)+8]
		object obj = 0;
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v69 @ X0_v4+98]
		object obj2 = 0;
		// not recovered: Method not found @1F14788
		object obj3 = default;
		T val = (T)(obj3 & 1);
		Data = val;
	}

	[Token(Token = "0x60000ED")]
	[Address(RVA = "0x216ED38", Offset = "0x216AD38", Length = "0x174")]
	static Message()
	{
		// not recovered: Unmanaged memory load: [3CE1E78]
		object obj = 0;
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
		// not recovered: Unmanaged memory load: [3CE6C10]
		object obj2 = 0;
		jsonSerializerSettings.MissingMemberHandling = MissingMemberHandling.Ignore;
		jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
		jsonSerializerSettings.TypeNameHandling = TypeNameHandling.None;
		jsonSerializerSettings.MetadataPropertyHandling = MetadataPropertyHandling.Ignore;
		IList<JsonConverter> list = jsonSerializerSettings.Converters__BackingField;
		BoolFromObjectConverter boolFromObjectConverter = new BoolFromObjectConverter();
		nint num = (nint)list;
		// not recovered: Unmanaged memory load: [3CE6C18]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v135 @ X8_v3 (Il2CppClass<System.Collections.Generic.IList`1<Newtonsoft.Json.JsonConverter>>)+126]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v135 @ X8_v3 (Il2CppClass<System.Collections.Generic.IList`1<Newtonsoft.Json.JsonConverter>>)+126]
		if ((nint)0 == 0)
		{
			goto IL_0127;
		}
		// not recovered: Unmanaged memory load: [v135 @ X8_v3 (Il2CppClass<System.Collections.Generic.IList`1<Newtonsoft.Json.JsonConverter>>)+90]
		object obj5 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v180 @ X10_v7-8]
			if (0 == (nint)obj3)
			{
				break;
			}
			obj4--;
			obj5 += 16;
			if ((nint)obj4 != 1)
			{
				continue;
			}
			goto IL_0127;
		}
		object obj6 = obj5 + 2;
		object obj7 = num + obj6;
		object obj8 = obj7 + 304;
		goto IL_01ee;
		IL_0127:
		// not recovered: Method not found @186D9C8
		goto IL_01ee;
		IL_01ee:
		// not recovered: Indirect call: [v196 @ X0_v12] (should have been resolved before IL gen)
		ArgumentNullException ex = (ArgumentNullException)0;
		// not recovered: Unmanaged memory load: [v206 @ X0_v16 (System.ArgumentNullException)+8]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v207 @ X8_v6+98]
		object obj10 = 0;
		obj10 = jsonSerializerSettings;
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v209 @ X8_v8 (Il2CppMethodRgctx<Oculus.Platform.Message`1::.cctor>)+8]
		object obj11 = 0;
		// not recovered: Method not found @1833880
	}
}
[Token(Token = "0x2000039")]
public class Message
{
	[Token(Token = "0x200003A")]
	public enum MessageType : uint
	{
		[Token(Token = "0x400004E")]
		Unknown = 0u,
		[Token(Token = "0x400004F")]
		AbuseReport_ReportRequestHandled = 1267661958u,
		[Token(Token = "0x4000050")]
		Achievements_AddCount = 65495601u,
		[Token(Token = "0x4000051")]
		Achievements_AddFields = 346693929u,
		[Token(Token = "0x4000052")]
		Achievements_GetAllDefinitions = 64177549u,
		[Token(Token = "0x4000053")]
		Achievements_GetAllProgress = 1335877149u,
		[Token(Token = "0x4000054")]
		Achievements_GetDefinitionsByName = 1653670332u,
		[Token(Token = "0x4000055")]
		Achievements_GetNextAchievementDefinitionArrayPage = 712888917u,
		[Token(Token = "0x4000056")]
		Achievements_GetNextAchievementProgressArrayPage = 792913703u,
		[Token(Token = "0x4000057")]
		Achievements_GetProgressByName = 354837425u,
		[Token(Token = "0x4000058")]
		Achievements_Unlock = 1497156573u,
		[Token(Token = "0x4000059")]
		ApplicationLifecycle_GetRegisteredPIDs = 82169698u,
		[Token(Token = "0x400005A")]
		ApplicationLifecycle_GetSessionKey = 984570141u,
		[Token(Token = "0x400005B")]
		ApplicationLifecycle_RegisterSessionKey = 1303818232u,
		[Token(Token = "0x400005C")]
		Application_CancelAppDownload = 2082496734u,
		[Token(Token = "0x400005D")]
		Application_CheckAppDownloadProgress = 1429514532u,
		[Token(Token = "0x400005E")]
		Application_GetVersion = 1751583246u,
		[Token(Token = "0x400005F")]
		Application_InstallAppUpdateAndRelaunch = 343960453u,
		[Token(Token = "0x4000060")]
		Application_LaunchOtherApp = 1424151032u,
		[Token(Token = "0x4000061")]
		Application_StartAppDownload = 1157365870u,
		[Token(Token = "0x4000062")]
		AssetFile_Delete = 1834842246u,
		[Token(Token = "0x4000063")]
		AssetFile_DeleteById = 1525206354u,
		[Token(Token = "0x4000064")]
		AssetFile_DeleteByName = 1108001231u,
		[Token(Token = "0x4000065")]
		AssetFile_Download = 289710021u,
		[Token(Token = "0x4000066")]
		AssetFile_DownloadById = 755009938u,
		[Token(Token = "0x4000067")]
		AssetFile_DownloadByName = 1664536314u,
		[Token(Token = "0x4000068")]
		AssetFile_DownloadCancel = 134927303u,
		[Token(Token = "0x4000069")]
		AssetFile_DownloadCancelById = 1365611796u,
		[Token(Token = "0x400006A")]
		AssetFile_DownloadCancelByName = 1147858170u,
		[Token(Token = "0x400006B")]
		AssetFile_GetList = 1258057588u,
		[Token(Token = "0x400006C")]
		AssetFile_Status = 47394656u,
		[Token(Token = "0x400006D")]
		AssetFile_StatusById = 1570069816u,
		[Token(Token = "0x400006E")]
		AssetFile_StatusByName = 1104140880u,
		[Token(Token = "0x400006F")]
		Avatar_LaunchAvatarEditor = 99737939u,
		[Token(Token = "0x4000070")]
		Challenges_Create = 1750718017u,
		[Token(Token = "0x4000071")]
		Challenges_DeclineInvite = 1452177088u,
		[Token(Token = "0x4000072")]
		Challenges_Delete = 642287050u,
		[Token(Token = "0x4000073")]
		Challenges_Get = 2002276083u,
		[Token(Token = "0x4000074")]
		Challenges_GetEntries = 303739999u,
		[Token(Token = "0x4000075")]
		Challenges_GetEntriesAfterRank = 143202943u,
		[Token(Token = "0x4000076")]
		Challenges_GetEntriesByIds = 828705244u,
		[Token(Token = "0x4000077")]
		Challenges_GetList = 1126581078u,
		[Token(Token = "0x4000078")]
		Challenges_GetNextChallenges = 1534894518u,
		[Token(Token = "0x4000079")]
		Challenges_GetNextEntries = 2135728326u,
		[Token(Token = "0x400007A")]
		Challenges_GetPreviousChallenges = 246678541u,
		[Token(Token = "0x400007B")]
		Challenges_GetPreviousEntries = 2026439792u,
		[Token(Token = "0x400007C")]
		Challenges_Join = 556040297u,
		[Token(Token = "0x400007D")]
		Challenges_Leave = 694228709u,
		[Token(Token = "0x400007E")]
		Challenges_UpdateInfo = 292929120u,
		[Token(Token = "0x400007F")]
		DeviceApplicationIntegrity_GetIntegrityToken = 846310362u,
		[Token(Token = "0x4000080")]
		Entitlement_GetIsViewerEntitled = 409688241u,
		[Token(Token = "0x4000081")]
		GroupPresence_Clear = 1839897795u,
		[Token(Token = "0x4000082")]
		GroupPresence_GetInvitableUsers = 592167921u,
		[Token(Token = "0x4000083")]
		GroupPresence_GetNextApplicationInviteArrayPage = 83411186u,
		[Token(Token = "0x4000084")]
		GroupPresence_GetSentInvites = 136710833u,
		[Token(Token = "0x4000085")]
		GroupPresence_LaunchInvitePanel = 262066079u,
		[Token(Token = "0x4000086")]
		GroupPresence_LaunchMultiplayerErrorDialog = 693481252u,
		[Token(Token = "0x4000087")]
		GroupPresence_LaunchRejoinDialog = 360121199u,
		[Token(Token = "0x4000088")]
		GroupPresence_LaunchRosterPanel = 896698498u,
		[Token(Token = "0x4000089")]
		GroupPresence_SendInvites = 231461732u,
		[Token(Token = "0x400008A")]
		GroupPresence_Set = 1734302756u,
		[Token(Token = "0x400008B")]
		GroupPresence_SetDeeplinkMessageOverride = 1377492749u,
		[Token(Token = "0x400008C")]
		GroupPresence_SetDestination = 1281042058u,
		[Token(Token = "0x400008D")]
		GroupPresence_SetIsJoinable = 714018901u,
		[Token(Token = "0x400008E")]
		GroupPresence_SetLobbySession = 1224693182u,
		[Token(Token = "0x400008F")]
		GroupPresence_SetMatchSession = 827098296u,
		[Token(Token = "0x4000090")]
		IAP_ConsumePurchase = 532378329u,
		[Token(Token = "0x4000091")]
		IAP_GetNextProductArrayPage = 467225263u,
		[Token(Token = "0x4000092")]
		IAP_GetNextPurchaseArrayPage = 1196886677u,
		[Token(Token = "0x4000093")]
		IAP_GetProductsBySKU = 2124073717u,
		[Token(Token = "0x4000094")]
		IAP_GetViewerPurchases = 974095385u,
		[Token(Token = "0x4000095")]
		IAP_GetViewerPurchasesDurableCache = 1666817579u,
		[Token(Token = "0x4000096")]
		IAP_LaunchCheckoutFlow = 1067126029u,
		[Token(Token = "0x4000097")]
		LanguagePack_GetCurrent = 529592533u,
		[Token(Token = "0x4000098")]
		LanguagePack_SetCurrent = 1531952096u,
		[Token(Token = "0x4000099")]
		Leaderboard_Get = 1792298744u,
		[Token(Token = "0x400009A")]
		Leaderboard_GetEntries = 1572030284u,
		[Token(Token = "0x400009B")]
		Leaderboard_GetEntriesAfterRank = 406293487u,
		[Token(Token = "0x400009C")]
		Leaderboard_GetEntriesByIds = 962624508u,
		[Token(Token = "0x400009D")]
		Leaderboard_GetNextEntries = 1310751961u,
		[Token(Token = "0x400009E")]
		Leaderboard_GetNextLeaderboardArrayPage = 905344667u,
		[Token(Token = "0x400009F")]
		Leaderboard_GetPreviousEntries = 1224858304u,
		[Token(Token = "0x40000A0")]
		Leaderboard_WriteEntry = 293587198u,
		[Token(Token = "0x40000A1")]
		Leaderboard_WriteEntryWithSupplementaryMetric = 1925616378u,
		[Token(Token = "0x40000A2")]
		Media_ShareToFacebook = 14912239u,
		[Token(Token = "0x40000A3")]
		Notification_MarkAsRead = 1903319523u,
		[Token(Token = "0x40000A4")]
		PushNotification_Register = 1715112799u,
		[Token(Token = "0x40000A5")]
		RichPresence_Clear = 1471632051u,
		[Token(Token = "0x40000A6")]
		RichPresence_GetDestinations = 1483681044u,
		[Token(Token = "0x40000A7")]
		RichPresence_GetNextDestinationArrayPage = 1731624773u,
		[Token(Token = "0x40000A8")]
		RichPresence_Set = 1007973641u,
		[Token(Token = "0x40000A9")]
		UserAgeCategory_Get = 567009472u,
		[Token(Token = "0x40000AA")]
		UserAgeCategory_Report = 776853718u,
		[Token(Token = "0x40000AB")]
		User_Get = 1808768583u,
		[Token(Token = "0x40000AC")]
		User_GetAccessToken = 111696574u,
		[Token(Token = "0x40000AD")]
		User_GetBlockedUsers = 2099254614u,
		[Token(Token = "0x40000AE")]
		User_GetLinkedAccounts = 1469314134u,
		[Token(Token = "0x40000AF")]
		User_GetLoggedInUser = 1131361373u,
		[Token(Token = "0x40000B0")]
		User_GetLoggedInUserFriends = 1484532365u,
		[Token(Token = "0x40000B1")]
		User_GetLoggedInUserManagedInfo = 1891252974u,
		[Token(Token = "0x40000B2")]
		User_GetNextBlockedUserArrayPage = 2083192267u,
		[Token(Token = "0x40000B3")]
		User_GetNextUserArrayPage = 645723971u,
		[Token(Token = "0x40000B4")]
		User_GetNextUserCapabilityArrayPage = 587854745u,
		[Token(Token = "0x40000B5")]
		User_GetOrgScopedID = 418426907u,
		[Token(Token = "0x40000B6")]
		User_GetSdkAccounts = 1733454467u,
		[Token(Token = "0x40000B7")]
		User_GetUserProof = 578880643u,
		[Token(Token = "0x40000B8")]
		User_LaunchBlockFlow = 1876305192u,
		[Token(Token = "0x40000B9")]
		User_LaunchFriendRequestFlow = 151303576u,
		[Token(Token = "0x40000BA")]
		User_LaunchUnblockFlow = 346172055u,
		[Token(Token = "0x40000BB")]
		Voip_GetMicrophoneAvailability = 1951195973u,
		[Token(Token = "0x40000BC")]
		Voip_SetSystemVoipSuppressed = 1161808298u,
		[Token(Token = "0x40000BD")]
		Notification_AbuseReport_ReportButtonPressed = 608644972u,
		[Token(Token = "0x40000BE")]
		Notification_ApplicationLifecycle_LaunchIntentChanged = 78859427u,
		[Token(Token = "0x40000BF")]
		Notification_AssetFile_DownloadUpdate = 803015885u,
		[Token(Token = "0x40000C0")]
		Notification_GroupPresence_InvitationsSent = 1738179766u,
		[Token(Token = "0x40000C1")]
		Notification_GroupPresence_JoinIntentReceived = 2000194038u,
		[Token(Token = "0x40000C2")]
		Notification_GroupPresence_LeaveIntentReceived = 1194846749u,
		[Token(Token = "0x40000C3")]
		Notification_HTTP_Transfer = 2111073839u,
		[Token(Token = "0x40000C4")]
		Notification_Livestreaming_StatusChange = 575101294u,
		[Token(Token = "0x40000C5")]
		Notification_NetSync_ConnectionStatusChanged = 120882378u,
		[Token(Token = "0x40000C6")]
		Notification_NetSync_SessionsChanged = 947814198u,
		[Token(Token = "0x40000C7")]
		Notification_Party_PartyUpdate = 487688882u,
		[Token(Token = "0x40000C8")]
		Notification_Voip_MicrophoneAvailabilityStateUpdate = 1042336599u,
		[Token(Token = "0x40000C9")]
		Notification_Voip_SystemVoipState = 1490179237u,
		[Token(Token = "0x40000CA")]
		Notification_Vrcamera_GetDataChannelMessageUpdate = 1860498236u,
		[Token(Token = "0x40000CB")]
		Notification_Vrcamera_GetSurfaceUpdate = 938610820u,
		[Token(Token = "0x40000CC")]
		Platform_InitializeWithAccessToken = 896085803u,
		[Token(Token = "0x40000CD")]
		Platform_InitializeStandaloneOculus = 1375260172u,
		[Token(Token = "0x40000CE")]
		Platform_InitializeAndroidAsynchronous = 450037684u,
		[Token(Token = "0x40000CF")]
		Platform_InitializeWindowsAsynchronous = 1839708815u,
		[Token(Token = "0x40000D0")]
		Notification_Session_InvitationsSent = 133810304u
	}

	[Token(Token = "0x200003B")]
	public delegate void Callback(Message message);

	[Token(Token = "0x4000047")]
	[FieldOffset(Offset = "0x10")]
	public ulong requestID;

	[Token(Token = "0x4000048")]
	[FieldOffset(Offset = "0x18")]
	public ulong sessionID;

	[Token(Token = "0x4000049")]
	[FieldOffset(Offset = "0x20")]
	public int cookie;

	[Token(Token = "0x400004A")]
	[FieldOffset(Offset = "0x28")]
	public string data;

	[Token(Token = "0x400004B")]
	[FieldOffset(Offset = "0x30")]
	public HorizonStatus status;

	[Token(Token = "0x400004C")]
	[FieldOffset(Offset = "0x38")]
	private Error error;

	[Obsolete("Type checking is no longer necessary — the OnComplete callback guarantees the correct type. This property always returns Unknown. If needed, use Message<T>.DataType instead.", true)]
	[Token(Token = "0x1700001A")]
	public MessageType Type
	{
		[Token(Token = "0x600012E")]
		[Address(RVA = "0x2F661E8", Offset = "0x2F621E8", Length = "0x8")]
		get
		{
			return MessageType.Unknown;
		}
	}

	[Token(Token = "0x1700001B")]
	public ulong RequestID
	{
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x2F661F0", Offset = "0x2F621F0", Length = "0x8")]
		get
		{
			return requestID;
		}
	}

	[Token(Token = "0x1700001C")]
	public bool IsError
	{
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x2F661F8", Offset = "0x2F621F8", Length = "0x20")]
		get
		{
			HorizonStatus horizonStatus = status;
			if (status != null)
			{
				bool flag = horizonStatus.code == 0;
				return !flag;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Obsolete("PopMessage is now called automatically upon initialization", false)]
	[Token(Token = "0x60000F2")]
	[Address(RVA = "0x2F65FA0", Offset = "0x2F61FA0", Length = "0x70")]
	public static Message PopMessage()
	{
		// not recovered: Unmanaged memory load: [3D22C20]
		object message = 0;
		Debug.LogWarning(message);
		return null;
	}

	[Token(Token = "0x60000F3")]
	[Address(RVA = "0x2F66010", Offset = "0x2F62010", Length = "0x8")]
	public virtual AchievementDefinitionList GetAchievementDefinitions()
	{
		return null;
	}

	[Token(Token = "0x60000F4")]
	[Address(RVA = "0x2F66018", Offset = "0x2F62018", Length = "0x8")]
	public virtual AchievementProgressList GetAchievementProgressList()
	{
		return null;
	}

	[Token(Token = "0x60000F5")]
	[Address(RVA = "0x2F66020", Offset = "0x2F62020", Length = "0x8")]
	public virtual AchievementUpdate GetAchievementUpdate()
	{
		return null;
	}

	[Token(Token = "0x60000F6")]
	[Address(RVA = "0x2F66028", Offset = "0x2F62028", Length = "0x8")]
	public virtual AppDownloadProgressResult GetAppDownloadProgressResult()
	{
		return null;
	}

	[Token(Token = "0x60000F7")]
	[Address(RVA = "0x2F66030", Offset = "0x2F62030", Length = "0x8")]
	public virtual AppDownloadResult GetAppDownloadResult()
	{
		return null;
	}

	[Token(Token = "0x60000F8")]
	[Address(RVA = "0x2F66038", Offset = "0x2F62038", Length = "0x8")]
	public virtual ApplicationInviteList GetApplicationInviteList()
	{
		return null;
	}

	[Token(Token = "0x60000F9")]
	[Address(RVA = "0x2F66040", Offset = "0x2F62040", Length = "0x8")]
	public virtual ApplicationVersion GetApplicationVersion()
	{
		return null;
	}

	[Token(Token = "0x60000FA")]
	[Address(RVA = "0x2F66048", Offset = "0x2F62048", Length = "0x8")]
	public virtual AssetDetails GetAssetDetails()
	{
		return null;
	}

	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x2F66050", Offset = "0x2F62050", Length = "0x8")]
	public virtual AssetDetailsList GetAssetDetailsList()
	{
		return null;
	}

	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x2F66058", Offset = "0x2F62058", Length = "0x8")]
	public virtual AssetFileDeleteResult GetAssetFileDeleteResult()
	{
		return null;
	}

	[Token(Token = "0x60000FD")]
	[Address(RVA = "0x2F66060", Offset = "0x2F62060", Length = "0x8")]
	public virtual AssetFileDownloadCancelResult GetAssetFileDownloadCancelResult()
	{
		return null;
	}

	[Token(Token = "0x60000FE")]
	[Address(RVA = "0x2F66068", Offset = "0x2F62068", Length = "0x8")]
	public virtual AssetFileDownloadResult GetAssetFileDownloadResult()
	{
		return null;
	}

	[Token(Token = "0x60000FF")]
	[Address(RVA = "0x2F66070", Offset = "0x2F62070", Length = "0x8")]
	public virtual AssetFileDownloadUpdate GetAssetFileDownloadUpdate()
	{
		return null;
	}

	[Token(Token = "0x6000100")]
	[Address(RVA = "0x2F66078", Offset = "0x2F62078", Length = "0x8")]
	public virtual AvatarEditorResult GetAvatarEditorResult()
	{
		return null;
	}

	[Token(Token = "0x6000101")]
	[Address(RVA = "0x2F66080", Offset = "0x2F62080", Length = "0x8")]
	public virtual BlockedUserList GetBlockedUserList()
	{
		return null;
	}

	[Token(Token = "0x6000102")]
	[Address(RVA = "0x2F66088", Offset = "0x2F62088", Length = "0x8")]
	public virtual Challenge GetChallenge()
	{
		return null;
	}

	[Token(Token = "0x6000103")]
	[Address(RVA = "0x2F66090", Offset = "0x2F62090", Length = "0x8")]
	public virtual ChallengeEntryList GetChallengeEntryList()
	{
		return null;
	}

	[Token(Token = "0x6000104")]
	[Address(RVA = "0x2F66098", Offset = "0x2F62098", Length = "0x8")]
	public virtual ChallengeList GetChallengeList()
	{
		return null;
	}

	[Token(Token = "0x6000105")]
	[Address(RVA = "0x2F660A0", Offset = "0x2F620A0", Length = "0x8")]
	public virtual DestinationList GetDestinationList()
	{
		return null;
	}

	[Token(Token = "0x6000106")]
	[Address(RVA = "0x2F660A8", Offset = "0x2F620A8", Length = "0x8")]
	public virtual GroupPresenceJoinIntent GetGroupPresenceJoinIntent()
	{
		return null;
	}

	[Token(Token = "0x6000107")]
	[Address(RVA = "0x2F660B0", Offset = "0x2F620B0", Length = "0x8")]
	public virtual GroupPresenceLeaveIntent GetGroupPresenceLeaveIntent()
	{
		return null;
	}

	[Token(Token = "0x6000108")]
	[Address(RVA = "0x2F660B8", Offset = "0x2F620B8", Length = "0x8")]
	public virtual InvitePanelResultInfo GetInvitePanelResultInfo()
	{
		return null;
	}

	[Token(Token = "0x6000109")]
	[Address(RVA = "0x2F660C0", Offset = "0x2F620C0", Length = "0x8")]
	public virtual LaunchBlockFlowResult GetLaunchBlockFlowResult()
	{
		return null;
	}

	[Token(Token = "0x600010A")]
	[Address(RVA = "0x2F660C8", Offset = "0x2F620C8", Length = "0x8")]
	public virtual LaunchFriendRequestFlowResult GetLaunchFriendRequestFlowResult()
	{
		return null;
	}

	[Token(Token = "0x600010B")]
	[Address(RVA = "0x2F660D0", Offset = "0x2F620D0", Length = "0x8")]
	public virtual LaunchInvitePanelFlowResult GetLaunchInvitePanelFlowResult()
	{
		return null;
	}

	[Token(Token = "0x600010C")]
	[Address(RVA = "0x2F660D8", Offset = "0x2F620D8", Length = "0x8")]
	public virtual LaunchReportFlowResult GetLaunchReportFlowResult()
	{
		return null;
	}

	[Token(Token = "0x600010D")]
	[Address(RVA = "0x2F660E0", Offset = "0x2F620E0", Length = "0x8")]
	public virtual LaunchUnblockFlowResult GetLaunchUnblockFlowResult()
	{
		return null;
	}

	[Token(Token = "0x600010E")]
	[Address(RVA = "0x2F660E8", Offset = "0x2F620E8", Length = "0x8")]
	public virtual bool GetLeaderboardDidUpdate()
	{
		return false;
	}

	[Token(Token = "0x600010F")]
	[Address(RVA = "0x2F660F0", Offset = "0x2F620F0", Length = "0x8")]
	public virtual LeaderboardEntryList GetLeaderboardEntryList()
	{
		return null;
	}

	[Token(Token = "0x6000110")]
	[Address(RVA = "0x2F660F8", Offset = "0x2F620F8", Length = "0x8")]
	public virtual LeaderboardList GetLeaderboardList()
	{
		return null;
	}

	[Token(Token = "0x6000111")]
	[Address(RVA = "0x2F66100", Offset = "0x2F62100", Length = "0x8")]
	public virtual LinkedAccountList GetLinkedAccountList()
	{
		return null;
	}

	[Token(Token = "0x6000112")]
	[Address(RVA = "0x2F66108", Offset = "0x2F62108", Length = "0x8")]
	public virtual LivestreamingStartResult GetLivestreamingStartResult()
	{
		return null;
	}

	[Token(Token = "0x6000113")]
	[Address(RVA = "0x2F66110", Offset = "0x2F62110", Length = "0x8")]
	public virtual LivestreamingStatus GetLivestreamingStatus()
	{
		return null;
	}

	[Token(Token = "0x6000114")]
	[Address(RVA = "0x2F66118", Offset = "0x2F62118", Length = "0x8")]
	public virtual MicrophoneAvailabilityState GetMicrophoneAvailabilityState()
	{
		return null;
	}

	[Token(Token = "0x6000115")]
	[Address(RVA = "0x2F66120", Offset = "0x2F62120", Length = "0x8")]
	public virtual NetSyncConnection GetNetSyncConnection()
	{
		return null;
	}

	[Token(Token = "0x6000116")]
	[Address(RVA = "0x2F66128", Offset = "0x2F62128", Length = "0x8")]
	public virtual NetSyncSessionList GetNetSyncSessionList()
	{
		return null;
	}

	[Token(Token = "0x6000117")]
	[Address(RVA = "0x2F66130", Offset = "0x2F62130", Length = "0x8")]
	public virtual NetSyncSessionsChangedNotification GetNetSyncSessionsChangedNotification()
	{
		return null;
	}

	[Token(Token = "0x6000118")]
	[Address(RVA = "0x2F66138", Offset = "0x2F62138", Length = "0x8")]
	public virtual NetSyncSetSessionPropertyResult GetNetSyncSetSessionPropertyResult()
	{
		return null;
	}

	[Token(Token = "0x6000119")]
	[Address(RVA = "0x2F66140", Offset = "0x2F62140", Length = "0x8")]
	public virtual NetSyncVoipAttenuationValueList GetNetSyncVoipAttenuationValueList()
	{
		return null;
	}

	[Token(Token = "0x600011A")]
	[Address(RVA = "0x2F66148", Offset = "0x2F62148", Length = "0x8")]
	public virtual OrgScopedID GetOrgScopedID()
	{
		return null;
	}

	[Token(Token = "0x600011B")]
	[Address(RVA = "0x2F66150", Offset = "0x2F62150", Length = "0x8")]
	public virtual Party GetParty()
	{
		return null;
	}

	[Token(Token = "0x600011C")]
	[Address(RVA = "0x2F66158", Offset = "0x2F62158", Length = "0x8")]
	public virtual PartyID GetPartyID()
	{
		return null;
	}

	[Token(Token = "0x600011D")]
	[Address(RVA = "0x2F66160", Offset = "0x2F62160", Length = "0x8")]
	public virtual PartyUpdateNotification GetPartyUpdateNotification()
	{
		return null;
	}

	[Token(Token = "0x600011E")]
	[Address(RVA = "0x2F66168", Offset = "0x2F62168", Length = "0x8")]
	public virtual PlatformInitialize GetPlatformInitialize()
	{
		return null;
	}

	[Token(Token = "0x600011F")]
	[Address(RVA = "0x2F66170", Offset = "0x2F62170", Length = "0x8")]
	public virtual ProductList GetProductList()
	{
		return null;
	}

	[Token(Token = "0x6000120")]
	[Address(RVA = "0x2F66178", Offset = "0x2F62178", Length = "0x8")]
	public virtual Purchase GetPurchase()
	{
		return null;
	}

	[Token(Token = "0x6000121")]
	[Address(RVA = "0x2F66180", Offset = "0x2F62180", Length = "0x8")]
	public virtual PurchaseList GetPurchaseList()
	{
		return null;
	}

	[Token(Token = "0x6000122")]
	[Address(RVA = "0x2F66188", Offset = "0x2F62188", Length = "0x8")]
	public virtual PushNotificationResult GetPushNotificationResult()
	{
		return null;
	}

	[Token(Token = "0x6000123")]
	[Address(RVA = "0x2F66190", Offset = "0x2F62190", Length = "0x8")]
	public virtual RejoinDialogResult GetRejoinDialogResult()
	{
		return null;
	}

	[Token(Token = "0x6000124")]
	[Address(RVA = "0x2F66198", Offset = "0x2F62198", Length = "0x8")]
	public virtual SdkAccountList GetSdkAccountList()
	{
		return null;
	}

	[Token(Token = "0x6000125")]
	[Address(RVA = "0x2F661A0", Offset = "0x2F621A0", Length = "0x8")]
	public virtual SendInvitesResult GetSendInvitesResult()
	{
		return null;
	}

	[Token(Token = "0x6000126")]
	[Address(RVA = "0x2F661A8", Offset = "0x2F621A8", Length = "0x8")]
	public virtual ShareMediaResult GetShareMediaResult()
	{
		return null;
	}

	[Token(Token = "0x6000127")]
	[Address(RVA = "0x2F661B0", Offset = "0x2F621B0", Length = "0x8")]
	public virtual string GetString()
	{
		return null;
	}

	[Token(Token = "0x6000128")]
	[Address(RVA = "0x2F661B8", Offset = "0x2F621B8", Length = "0x8")]
	public virtual SystemVoipState GetSystemVoipState()
	{
		return null;
	}

	[Token(Token = "0x6000129")]
	[Address(RVA = "0x2F661C0", Offset = "0x2F621C0", Length = "0x8")]
	public virtual User GetUser()
	{
		return null;
	}

	[Token(Token = "0x600012A")]
	[Address(RVA = "0x2F661C8", Offset = "0x2F621C8", Length = "0x8")]
	public virtual UserAccountAgeCategory GetUserAccountAgeCategory()
	{
		return null;
	}

	[Token(Token = "0x600012B")]
	[Address(RVA = "0x2F661D0", Offset = "0x2F621D0", Length = "0x8")]
	public virtual UserCapabilityList GetUserCapabilityList()
	{
		return null;
	}

	[Token(Token = "0x600012C")]
	[Address(RVA = "0x2F661D8", Offset = "0x2F621D8", Length = "0x8")]
	public virtual UserList GetUserList()
	{
		return null;
	}

	[Token(Token = "0x600012D")]
	[Address(RVA = "0x2F661E0", Offset = "0x2F621E0", Length = "0x8")]
	public virtual UserProof GetUserProof()
	{
		return null;
	}

	[Token(Token = "0x600012F")]
	[Address(RVA = "0x2F61E6C", Offset = "0x2F5DE6C", Length = "0x148")]
	public Message(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		this.requestID = requestID;
		this.sessionID = sessionID;
		this.cookie = cookie;
		object obj = this + 40;
		obj = data;
		// not recovered: Method not found @1833880
		object obj2 = this + 48;
		obj2 = status;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj3 = 0;
		if (status.code != 0)
		{
			Error error = Error.FromStatus(status);
			object obj4 = this + 56;
			obj4 = error;
			// not recovered: Method not found @1833880
		}
		object obj5 = obj3;
		// not recovered: Unmanaged memory load: [v95 @ X0_v12+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+1]
		if ((nint)0 != 0)
		{
			Debug.Log(data);
		}
	}

	[Token(Token = "0x6000132")]
	[Address(RVA = "0x2F66218", Offset = "0x2F62218", Length = "0x8")]
	public virtual Error GetError()
	{
		return error;
	}
}
