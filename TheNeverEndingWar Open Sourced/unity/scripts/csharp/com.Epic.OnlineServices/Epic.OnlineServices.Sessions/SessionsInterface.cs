using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001B9")]
public sealed class SessionsInterface : Handle
{
	[Token(Token = "0x400055C")]
	public const int ACTIVESESSION_COPYINFO_API_LATEST = 1;

	[Token(Token = "0x400055D")]
	public const int ACTIVESESSION_GETREGISTEREDPLAYERBYINDEX_API_LATEST = 1;

	[Token(Token = "0x400055E")]
	public const int ACTIVESESSION_GETREGISTEREDPLAYERCOUNT_API_LATEST = 1;

	[Token(Token = "0x400055F")]
	public const int ACTIVESESSION_INFO_API_LATEST = 1;

	[Token(Token = "0x4000560")]
	public const int ADDNOTIFYJOINSESSIONACCEPTED_API_LATEST = 1;

	[Token(Token = "0x4000561")]
	public const int ADDNOTIFYLEAVESESSIONREQUESTED_API_LATEST = 1;

	[Token(Token = "0x4000562")]
	public const int ADDNOTIFYSENDSESSIONNATIVEINVITEREQUESTED_API_LATEST = 1;

	[Token(Token = "0x4000563")]
	public const int ADDNOTIFYSESSIONINVITEACCEPTED_API_LATEST = 1;

	[Token(Token = "0x4000564")]
	public const int ADDNOTIFYSESSIONINVITERECEIVED_API_LATEST = 1;

	[Token(Token = "0x4000565")]
	public const int ADDNOTIFYSESSIONINVITEREJECTED_API_LATEST = 1;

	[Token(Token = "0x4000566")]
	public const int ATTRIBUTEDATA_API_LATEST = 1;

	[Token(Token = "0x4000567")]
	public const int COPYACTIVESESSIONHANDLE_API_LATEST = 1;

	[Token(Token = "0x4000568")]
	public const int COPYSESSIONHANDLEBYINVITEID_API_LATEST = 1;

	[Token(Token = "0x4000569")]
	public const int COPYSESSIONHANDLEBYUIEVENTID_API_LATEST = 1;

	[Token(Token = "0x400056A")]
	public const int COPYSESSIONHANDLEFORPRESENCE_API_LATEST = 1;

	[Token(Token = "0x400056B")]
	public const int CREATESESSIONMODIFICATION_API_LATEST = 5;

	[Token(Token = "0x400056C")]
	public const int CREATESESSIONSEARCH_API_LATEST = 1;

	[Token(Token = "0x400056D")]
	public const int DESTROYSESSION_API_LATEST = 1;

	[Token(Token = "0x400056E")]
	public const int DUMPSESSIONSTATE_API_LATEST = 1;

	[Token(Token = "0x400056F")]
	public const int ENDSESSION_API_LATEST = 1;

	[Token(Token = "0x4000570")]
	public const int GETINVITECOUNT_API_LATEST = 1;

	[Token(Token = "0x4000571")]
	public const int GETINVITEIDBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000572")]
	public const int INVITEID_MAX_LENGTH = 64;

	[Token(Token = "0x4000573")]
	public const int ISUSERINSESSION_API_LATEST = 1;

	[Token(Token = "0x4000574")]
	public const int JOINSESSION_API_LATEST = 2;

	[Token(Token = "0x4000575")]
	public const int MAXREGISTEREDPLAYERS = 1000;

	[Token(Token = "0x4000576")]
	public const int MAX_SEARCH_RESULTS = 200;

	[Token(Token = "0x4000577")]
	public const int QUERYINVITES_API_LATEST = 1;

	[Token(Token = "0x4000578")]
	public const int REGISTERPLAYERS_API_LATEST = 3;

	[Token(Token = "0x4000579")]
	public const int REJECTINVITE_API_LATEST = 1;

	[Token(Token = "0x400057A")]
	public static readonly Utf8String SEARCH_BUCKET_ID;

	[Token(Token = "0x400057B")]
	public static readonly Utf8String SEARCH_EMPTY_SERVERS_ONLY;

	[Token(Token = "0x400057C")]
	public static readonly Utf8String SEARCH_MINSLOTSAVAILABLE;

	[Token(Token = "0x400057D")]
	public static readonly Utf8String SEARCH_NONEMPTY_SERVERS_ONLY;

	[Token(Token = "0x400057E")]
	public const int SENDINVITE_API_LATEST = 1;

	[Token(Token = "0x400057F")]
	public const int SESSIONATTRIBUTEDATA_API_LATEST = 1;

	[Token(Token = "0x4000580")]
	public const int SESSIONATTRIBUTE_API_LATEST = 1;

	[Token(Token = "0x4000581")]
	public const int SESSIONDETAILS_ATTRIBUTE_API_LATEST = 1;

	[Token(Token = "0x4000582")]
	public const int SESSIONDETAILS_COPYINFO_API_LATEST = 1;

	[Token(Token = "0x4000583")]
	public const int SESSIONDETAILS_COPYSESSIONATTRIBUTEBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000584")]
	public const int SESSIONDETAILS_COPYSESSIONATTRIBUTEBYKEY_API_LATEST = 1;

	[Token(Token = "0x4000585")]
	public const int SESSIONDETAILS_GETSESSIONATTRIBUTECOUNT_API_LATEST = 1;

	[Token(Token = "0x4000586")]
	public const int SESSIONDETAILS_INFO_API_LATEST = 2;

	[Token(Token = "0x4000587")]
	public const int SESSIONDETAILS_SETTINGS_API_LATEST = 4;

	[Token(Token = "0x4000588")]
	public const int SESSIONMODIFICATION_ADDATTRIBUTE_API_LATEST = 2;

	[Token(Token = "0x4000589")]
	public const int SESSIONMODIFICATION_MAX_SESSIONIDOVERRIDE_LENGTH = 64;

	[Token(Token = "0x400058A")]
	public const int SESSIONMODIFICATION_MAX_SESSION_ATTRIBUTES = 64;

	[Token(Token = "0x400058B")]
	public const int SESSIONMODIFICATION_MAX_SESSION_ATTRIBUTE_LENGTH = 64;

	[Token(Token = "0x400058C")]
	public const int SESSIONMODIFICATION_MIN_SESSIONIDOVERRIDE_LENGTH = 16;

	[Token(Token = "0x400058D")]
	public const int SESSIONMODIFICATION_REMOVEATTRIBUTE_API_LATEST = 1;

	[Token(Token = "0x400058E")]
	public const int SESSIONMODIFICATION_SETALLOWEDPLATFORMIDS_API_LATEST = 1;

	[Token(Token = "0x400058F")]
	public const int SESSIONMODIFICATION_SETBUCKETID_API_LATEST = 1;

	[Token(Token = "0x4000590")]
	public const int SESSIONMODIFICATION_SETHOSTADDRESS_API_LATEST = 1;

	[Token(Token = "0x4000591")]
	public const int SESSIONMODIFICATION_SETINVITESALLOWED_API_LATEST = 1;

	[Token(Token = "0x4000592")]
	public const int SESSIONMODIFICATION_SETJOININPROGRESSALLOWED_API_LATEST = 1;

	[Token(Token = "0x4000593")]
	public const int SESSIONMODIFICATION_SETMAXPLAYERS_API_LATEST = 1;

	[Token(Token = "0x4000594")]
	public const int SESSIONMODIFICATION_SETPERMISSIONLEVEL_API_LATEST = 1;

	[Token(Token = "0x4000595")]
	public const int SESSIONSEARCH_COPYSEARCHRESULTBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000596")]
	public const int SESSIONSEARCH_FIND_API_LATEST = 2;

	[Token(Token = "0x4000597")]
	public const int SESSIONSEARCH_GETSEARCHRESULTCOUNT_API_LATEST = 1;

	[Token(Token = "0x4000598")]
	public const int SESSIONSEARCH_REMOVEPARAMETER_API_LATEST = 1;

	[Token(Token = "0x4000599")]
	public const int SESSIONSEARCH_SETMAXSEARCHRESULTS_API_LATEST = 1;

	[Token(Token = "0x400059A")]
	public const int SESSIONSEARCH_SETPARAMETER_API_LATEST = 1;

	[Token(Token = "0x400059B")]
	public const int SESSIONSEARCH_SETSESSIONID_API_LATEST = 1;

	[Token(Token = "0x400059C")]
	public const int SESSIONSEARCH_SETTARGETUSERID_API_LATEST = 1;

	[Token(Token = "0x400059D")]
	public const int STARTSESSION_API_LATEST = 1;

	[Token(Token = "0x400059E")]
	public const int UNREGISTERPLAYERS_API_LATEST = 2;

	[Token(Token = "0x400059F")]
	public const int UPDATESESSIONMODIFICATION_API_LATEST = 1;

	[Token(Token = "0x40005A0")]
	public const int UPDATESESSION_API_LATEST = 1;

	[Token(Token = "0x60008F2")]
	[Address(RVA = "0x1B5E070", Offset = "0x1B5A070", Length = "0x8")]
	public SessionsInterface()
	{
	}

	[Token(Token = "0x60008F3")]
	[Address(RVA = "0x1B5E078", Offset = "0x1B5A078", Length = "0x8")]
	public SessionsInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x60008F4")]
	[Address(RVA = "0x1B5E080", Offset = "0x1B5A080", Length = "0x198")]
	public ulong AddNotifyJoinSessionAccepted(ref AddNotifyJoinSessionAcceptedOptions options, object clientData, OnJoinSessionAcceptedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60008F5")]
	[Address(RVA = "0x1B5E218", Offset = "0x1B5A218", Length = "0x198")]
	public ulong AddNotifyLeaveSessionRequested(ref AddNotifyLeaveSessionRequestedOptions options, object clientData, OnLeaveSessionRequestedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60008F6")]
	[Address(RVA = "0x1B5E3B0", Offset = "0x1B5A3B0", Length = "0x198")]
	public ulong AddNotifySendSessionNativeInviteRequested(ref AddNotifySendSessionNativeInviteRequestedOptions options, object clientData, OnSendSessionNativeInviteRequestedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60008F7")]
	[Address(RVA = "0x1B5E548", Offset = "0x1B5A548", Length = "0x198")]
	public ulong AddNotifySessionInviteAccepted(ref AddNotifySessionInviteAcceptedOptions options, object clientData, OnSessionInviteAcceptedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60008F8")]
	[Address(RVA = "0x1B5E6E0", Offset = "0x1B5A6E0", Length = "0x198")]
	public ulong AddNotifySessionInviteReceived(ref AddNotifySessionInviteReceivedOptions options, object clientData, OnSessionInviteReceivedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60008F9")]
	[Address(RVA = "0x1B5E878", Offset = "0x1B5A878", Length = "0x198")]
	public ulong AddNotifySessionInviteRejected(ref AddNotifySessionInviteRejectedOptions options, object clientData, OnSessionInviteRejectedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60008FA")]
	[Address(RVA = "0x1B5EA10", Offset = "0x1B5AA10", Length = "0xD8")]
	public Result CopyActiveSessionHandle(ref CopyActiveSessionHandleOptions options, out ActiveSession outSessionHandle)
	{
		outSessionHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x60008FB")]
	[Address(RVA = "0x1B5EAE8", Offset = "0x1B5AAE8", Length = "0xD8")]
	public Result CopySessionHandleByInviteId(ref CopySessionHandleByInviteIdOptions options, out SessionDetails outSessionHandle)
	{
		outSessionHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x60008FC")]
	[Address(RVA = "0x1B5EBC0", Offset = "0x1B5ABC0", Length = "0xD8")]
	public Result CopySessionHandleByUiEventId(ref CopySessionHandleByUiEventIdOptions options, out SessionDetails outSessionHandle)
	{
		outSessionHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x60008FD")]
	[Address(RVA = "0x1B5EC98", Offset = "0x1B5AC98", Length = "0xD8")]
	public Result CopySessionHandleForPresence(ref CopySessionHandleForPresenceOptions options, out SessionDetails outSessionHandle)
	{
		outSessionHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x60008FE")]
	[Address(RVA = "0x1B5ED70", Offset = "0x1B5AD70", Length = "0xE4")]
	public Result CreateSessionModification(ref CreateSessionModificationOptions options, out SessionModification outSessionModificationHandle)
	{
		outSessionModificationHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x60008FF")]
	[Address(RVA = "0x1B5EE54", Offset = "0x1B5AE54", Length = "0xD8")]
	public Result CreateSessionSearch(ref CreateSessionSearchOptions options, out SessionSearch outSessionSearchHandle)
	{
		outSessionSearchHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x6000900")]
	[Address(RVA = "0x1B5EF2C", Offset = "0x1B5AF2C", Length = "0x180")]
	public void DestroySession(ref DestroySessionOptions options, object clientData, OnDestroySessionCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000901")]
	[Address(RVA = "0x1B5F0AC", Offset = "0x1B5B0AC", Length = "0xA0")]
	public Result DumpSessionState(ref DumpSessionStateOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000902")]
	[Address(RVA = "0x1B5F14C", Offset = "0x1B5B14C", Length = "0x180")]
	public void EndSession(ref EndSessionOptions options, object clientData, OnEndSessionCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000903")]
	[Address(RVA = "0x1B5F2CC", Offset = "0x1B5B2CC", Length = "0xA0")]
	public uint GetInviteCount(ref GetInviteCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6000904")]
	[Address(RVA = "0x1B5F36C", Offset = "0x1B5B36C", Length = "0xEC")]
	public Result GetInviteIdByIndex(ref GetInviteIdByIndexOptions options, out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x6000905")]
	[Address(RVA = "0x1B5F458", Offset = "0x1B5B458", Length = "0xA4")]
	public Result IsUserInSession(ref IsUserInSessionOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000906")]
	[Address(RVA = "0x1B5F4FC", Offset = "0x1B5B4FC", Length = "0x188")]
	public void JoinSession(ref JoinSessionOptions options, object clientData, OnJoinSessionCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000907")]
	[Address(RVA = "0x1B5F684", Offset = "0x1B5B684", Length = "0x17C")]
	public void QueryInvites(ref QueryInvitesOptions options, object clientData, OnQueryInvitesCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000908")]
	[Address(RVA = "0x1B5F800", Offset = "0x1B5B800", Length = "0x180")]
	public void RegisterPlayers(ref RegisterPlayersOptions options, object clientData, OnRegisterPlayersCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000909")]
	[Address(RVA = "0x1B5F980", Offset = "0x1B5B980", Length = "0x184")]
	public void RejectInvite(ref RejectInviteOptions options, object clientData, OnRejectInviteCallback completionDelegate)
	{
	}

	[Token(Token = "0x600090A")]
	[Address(RVA = "0x1B5FB04", Offset = "0x1B5BB04", Length = "0x74")]
	public void RemoveNotifyJoinSessionAccepted(ulong inId)
	{
	}

	[Token(Token = "0x600090B")]
	[Address(RVA = "0x1B5FB78", Offset = "0x1B5BB78", Length = "0x74")]
	public void RemoveNotifyLeaveSessionRequested(ulong inId)
	{
	}

	[Token(Token = "0x600090C")]
	[Address(RVA = "0x1B5FBEC", Offset = "0x1B5BBEC", Length = "0x74")]
	public void RemoveNotifySendSessionNativeInviteRequested(ulong inId)
	{
	}

	[Token(Token = "0x600090D")]
	[Address(RVA = "0x1B5FC60", Offset = "0x1B5BC60", Length = "0x74")]
	public void RemoveNotifySessionInviteAccepted(ulong inId)
	{
	}

	[Token(Token = "0x600090E")]
	[Address(RVA = "0x1B5FCD4", Offset = "0x1B5BCD4", Length = "0x74")]
	public void RemoveNotifySessionInviteReceived(ulong inId)
	{
	}

	[Token(Token = "0x600090F")]
	[Address(RVA = "0x1B5FD48", Offset = "0x1B5BD48", Length = "0x74")]
	public void RemoveNotifySessionInviteRejected(ulong inId)
	{
	}

	[Token(Token = "0x6000910")]
	[Address(RVA = "0x1B5FDBC", Offset = "0x1B5BDBC", Length = "0x180")]
	public void SendInvite(ref SendInviteOptions options, object clientData, OnSendInviteCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000911")]
	[Address(RVA = "0x1B5FF3C", Offset = "0x1B5BF3C", Length = "0x17C")]
	public void StartSession(ref StartSessionOptions options, object clientData, OnStartSessionCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000912")]
	[Address(RVA = "0x1B60134", Offset = "0x1B5C134", Length = "0x180")]
	public void UnregisterPlayers(ref UnregisterPlayersOptions options, object clientData, OnUnregisterPlayersCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000913")]
	[Address(RVA = "0x1B6035C", Offset = "0x1B5C35C", Length = "0x17C")]
	public void UpdateSession(ref UpdateSessionOptions options, object clientData, OnUpdateSessionCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000914")]
	[Address(RVA = "0x1B60554", Offset = "0x1B5C554", Length = "0xD4")]
	public Result UpdateSessionModification(ref UpdateSessionModificationOptions options, out SessionModification outSessionModificationHandle)
	{
		outSessionModificationHandle = null;
		return Result.Success;
	}
}
