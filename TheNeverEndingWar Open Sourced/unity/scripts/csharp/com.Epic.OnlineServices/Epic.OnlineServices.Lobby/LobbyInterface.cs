using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000446")]
public sealed class LobbyInterface : Handle
{
	[Token(Token = "0x4000C3C")]
	public const int ADDNOTIFYJOINLOBBYACCEPTED_API_LATEST = 1;

	[Token(Token = "0x4000C3D")]
	public const int ADDNOTIFYLEAVELOBBYREQUESTED_API_LATEST = 1;

	[Token(Token = "0x4000C3E")]
	public const int ADDNOTIFYLOBBYINVITEACCEPTED_API_LATEST = 1;

	[Token(Token = "0x4000C3F")]
	public const int ADDNOTIFYLOBBYINVITERECEIVED_API_LATEST = 1;

	[Token(Token = "0x4000C40")]
	public const int ADDNOTIFYLOBBYINVITEREJECTED_API_LATEST = 1;

	[Token(Token = "0x4000C41")]
	public const int ADDNOTIFYLOBBYMEMBERSTATUSRECEIVED_API_LATEST = 1;

	[Token(Token = "0x4000C42")]
	public const int ADDNOTIFYLOBBYMEMBERUPDATERECEIVED_API_LATEST = 1;

	[Token(Token = "0x4000C43")]
	public const int ADDNOTIFYLOBBYUPDATERECEIVED_API_LATEST = 1;

	[Token(Token = "0x4000C44")]
	public const int ADDNOTIFYRTCROOMCONNECTIONCHANGED_API_LATEST = 2;

	[Token(Token = "0x4000C45")]
	public const int ADDNOTIFYSENDLOBBYNATIVEINVITEREQUESTED_API_LATEST = 1;

	[Token(Token = "0x4000C46")]
	public const int ATTRIBUTEDATA_API_LATEST = 1;

	[Token(Token = "0x4000C47")]
	public const int ATTRIBUTE_API_LATEST = 1;

	[Token(Token = "0x4000C48")]
	public const int COPYLOBBYDETAILSHANDLEBYINVITEID_API_LATEST = 1;

	[Token(Token = "0x4000C49")]
	public const int COPYLOBBYDETAILSHANDLEBYUIEVENTID_API_LATEST = 1;

	[Token(Token = "0x4000C4A")]
	public const int COPYLOBBYDETAILSHANDLE_API_LATEST = 1;

	[Token(Token = "0x4000C4B")]
	public const int CREATELOBBYSEARCH_API_LATEST = 1;

	[Token(Token = "0x4000C4C")]
	public const int CREATELOBBY_API_LATEST = 10;

	[Token(Token = "0x4000C4D")]
	public const int DESTROYLOBBY_API_LATEST = 1;

	[Token(Token = "0x4000C4E")]
	public const int GETCONNECTSTRING_API_LATEST = 1;

	[Token(Token = "0x4000C4F")]
	public const int GETCONNECTSTRING_BUFFER_SIZE = 256;

	[Token(Token = "0x4000C50")]
	public const int GETINVITECOUNT_API_LATEST = 1;

	[Token(Token = "0x4000C51")]
	public const int GETINVITEIDBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000C52")]
	public const int GETRTCROOMNAME_API_LATEST = 1;

	[Token(Token = "0x4000C53")]
	public const int HARDMUTEMEMBER_API_LATEST = 1;

	[Token(Token = "0x4000C54")]
	public const int INVITEID_MAX_LENGTH = 64;

	[Token(Token = "0x4000C55")]
	public const int ISRTCROOMCONNECTED_API_LATEST = 1;

	[Token(Token = "0x4000C56")]
	public const int JOINLOBBYBYID_API_LATEST = 3;

	[Token(Token = "0x4000C57")]
	public const int JOINLOBBY_API_LATEST = 5;

	[Token(Token = "0x4000C58")]
	public const int JOINRTCROOM_API_LATEST = 1;

	[Token(Token = "0x4000C59")]
	public const int KICKMEMBER_API_LATEST = 1;

	[Token(Token = "0x4000C5A")]
	public const int LEAVELOBBY_API_LATEST = 1;

	[Token(Token = "0x4000C5B")]
	public const int LEAVERTCROOM_API_LATEST = 1;

	[Token(Token = "0x4000C5C")]
	public const int LOBBYDETAILS_COPYATTRIBUTEBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000C5D")]
	public const int LOBBYDETAILS_COPYATTRIBUTEBYKEY_API_LATEST = 1;

	[Token(Token = "0x4000C5E")]
	public const int LOBBYDETAILS_COPYINFO_API_LATEST = 1;

	[Token(Token = "0x4000C5F")]
	public const int LOBBYDETAILS_COPYMEMBERATTRIBUTEBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000C60")]
	public const int LOBBYDETAILS_COPYMEMBERATTRIBUTEBYKEY_API_LATEST = 1;

	[Token(Token = "0x4000C61")]
	public const int LOBBYDETAILS_COPYMEMBERINFO_API_LATEST = 1;

	[Token(Token = "0x4000C62")]
	public const int LOBBYDETAILS_GETATTRIBUTECOUNT_API_LATEST = 1;

	[Token(Token = "0x4000C63")]
	public const int LOBBYDETAILS_GETLOBBYOWNER_API_LATEST = 1;

	[Token(Token = "0x4000C64")]
	public const int LOBBYDETAILS_GETMEMBERATTRIBUTECOUNT_API_LATEST = 1;

	[Token(Token = "0x4000C65")]
	public const int LOBBYDETAILS_GETMEMBERBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000C66")]
	public const int LOBBYDETAILS_GETMEMBERCOUNT_API_LATEST = 1;

	[Token(Token = "0x4000C67")]
	public const int LOBBYDETAILS_INFO_API_LATEST = 3;

	[Token(Token = "0x4000C68")]
	public const int LOBBYDETAILS_MEMBERINFO_API_LATEST = 1;

	[Token(Token = "0x4000C69")]
	public const int LOBBYMODIFICATION_ADDATTRIBUTE_API_LATEST = 2;

	[Token(Token = "0x4000C6A")]
	public const int LOBBYMODIFICATION_ADDMEMBERATTRIBUTE_API_LATEST = 2;

	[Token(Token = "0x4000C6B")]
	public const int LOBBYMODIFICATION_MAX_ATTRIBUTES = 64;

	[Token(Token = "0x4000C6C")]
	public const int LOBBYMODIFICATION_MAX_ATTRIBUTE_LENGTH = 64;

	[Token(Token = "0x4000C6D")]
	public const int LOBBYMODIFICATION_REMOVEATTRIBUTE_API_LATEST = 1;

	[Token(Token = "0x4000C6E")]
	public const int LOBBYMODIFICATION_REMOVEMEMBERATTRIBUTE_API_LATEST = 1;

	[Token(Token = "0x4000C6F")]
	public const int LOBBYMODIFICATION_SETALLOWEDPLATFORMIDS_API_LATEST = 1;

	[Token(Token = "0x4000C70")]
	public const int LOBBYMODIFICATION_SETBUCKETID_API_LATEST = 1;

	[Token(Token = "0x4000C71")]
	public const int LOBBYMODIFICATION_SETINVITESALLOWED_API_LATEST = 1;

	[Token(Token = "0x4000C72")]
	public const int LOBBYMODIFICATION_SETMAXMEMBERS_API_LATEST = 1;

	[Token(Token = "0x4000C73")]
	public const int LOBBYMODIFICATION_SETPERMISSIONLEVEL_API_LATEST = 1;

	[Token(Token = "0x4000C74")]
	public const int LOBBYSEARCH_COPYSEARCHRESULTBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000C75")]
	public const int LOBBYSEARCH_FIND_API_LATEST = 1;

	[Token(Token = "0x4000C76")]
	public const int LOBBYSEARCH_GETSEARCHRESULTCOUNT_API_LATEST = 1;

	[Token(Token = "0x4000C77")]
	public const int LOBBYSEARCH_REMOVEPARAMETER_API_LATEST = 1;

	[Token(Token = "0x4000C78")]
	public const int LOBBYSEARCH_SETLOBBYID_API_LATEST = 1;

	[Token(Token = "0x4000C79")]
	public const int LOBBYSEARCH_SETMAXRESULTS_API_LATEST = 1;

	[Token(Token = "0x4000C7A")]
	public const int LOBBYSEARCH_SETPARAMETER_API_LATEST = 1;

	[Token(Token = "0x4000C7B")]
	public const int LOBBYSEARCH_SETTARGETUSERID_API_LATEST = 1;

	[Token(Token = "0x4000C7C")]
	public const int LOCALRTCOPTIONS_API_LATEST = 2;

	[Token(Token = "0x4000C7D")]
	public const int MAX_LOBBIES = 16;

	[Token(Token = "0x4000C7E")]
	public const int MAX_LOBBYIDOVERRIDE_LENGTH = 60;

	[Token(Token = "0x4000C7F")]
	public const int MAX_LOBBY_MEMBERS = 64;

	[Token(Token = "0x4000C80")]
	public const int MAX_SEARCH_RESULTS = 200;

	[Token(Token = "0x4000C81")]
	public const int MIN_LOBBYIDOVERRIDE_LENGTH = 4;

	[Token(Token = "0x4000C82")]
	public const int PARSECONNECTSTRING_API_LATEST = 1;

	[Token(Token = "0x4000C83")]
	public const int PARSECONNECTSTRING_BUFFER_SIZE = 256;

	[Token(Token = "0x4000C84")]
	public const int PROMOTEMEMBER_API_LATEST = 1;

	[Token(Token = "0x4000C85")]
	public const int QUERYINVITES_API_LATEST = 1;

	[Token(Token = "0x4000C86")]
	public const int REJECTINVITE_API_LATEST = 1;

	[Token(Token = "0x4000C87")]
	public static readonly Utf8String SEARCH_BUCKET_ID;

	[Token(Token = "0x4000C88")]
	public static readonly Utf8String SEARCH_MINCURRENTMEMBERS;

	[Token(Token = "0x4000C89")]
	public static readonly Utf8String SEARCH_MINSLOTSAVAILABLE;

	[Token(Token = "0x4000C8A")]
	public const int SENDINVITE_API_LATEST = 1;

	[Token(Token = "0x4000C8B")]
	public const int UPDATELOBBYMODIFICATION_API_LATEST = 1;

	[Token(Token = "0x4000C8C")]
	public const int UPDATELOBBY_API_LATEST = 1;

	[Token(Token = "0x60012E1")]
	[Address(RVA = "0x1B87D18", Offset = "0x1B83D18", Length = "0x8")]
	public LobbyInterface()
	{
	}

	[Token(Token = "0x60012E2")]
	[Address(RVA = "0x1B87D20", Offset = "0x1B83D20", Length = "0x8")]
	public LobbyInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x60012E3")]
	[Address(RVA = "0x1B87D28", Offset = "0x1B83D28", Length = "0x188")]
	public ulong AddNotifyJoinLobbyAccepted(ref AddNotifyJoinLobbyAcceptedOptions options, object clientData, OnJoinLobbyAcceptedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60012E4")]
	[Address(RVA = "0x1B87F64", Offset = "0x1B83F64", Length = "0x188")]
	public ulong AddNotifyLeaveLobbyRequested(ref AddNotifyLeaveLobbyRequestedOptions options, object clientData, OnLeaveLobbyRequestedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60012E5")]
	[Address(RVA = "0x1B881A0", Offset = "0x1B841A0", Length = "0x188")]
	public ulong AddNotifyLobbyInviteAccepted(ref AddNotifyLobbyInviteAcceptedOptions options, object clientData, OnLobbyInviteAcceptedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60012E6")]
	[Address(RVA = "0x1B883DC", Offset = "0x1B843DC", Length = "0x188")]
	public ulong AddNotifyLobbyInviteReceived(ref AddNotifyLobbyInviteReceivedOptions options, object clientData, OnLobbyInviteReceivedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60012E7")]
	[Address(RVA = "0x1B88618", Offset = "0x1B84618", Length = "0x188")]
	public ulong AddNotifyLobbyInviteRejected(ref AddNotifyLobbyInviteRejectedOptions options, object clientData, OnLobbyInviteRejectedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60012E8")]
	[Address(RVA = "0x1B88854", Offset = "0x1B84854", Length = "0x188")]
	public ulong AddNotifyLobbyMemberStatusReceived(ref AddNotifyLobbyMemberStatusReceivedOptions options, object clientData, OnLobbyMemberStatusReceivedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60012E9")]
	[Address(RVA = "0x1B88A90", Offset = "0x1B84A90", Length = "0x188")]
	public ulong AddNotifyLobbyMemberUpdateReceived(ref AddNotifyLobbyMemberUpdateReceivedOptions options, object clientData, OnLobbyMemberUpdateReceivedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60012EA")]
	[Address(RVA = "0x1B88CCC", Offset = "0x1B84CCC", Length = "0x188")]
	public ulong AddNotifyLobbyUpdateReceived(ref AddNotifyLobbyUpdateReceivedOptions options, object clientData, OnLobbyUpdateReceivedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60012EB")]
	[Address(RVA = "0x1B88F08", Offset = "0x1B84F08", Length = "0x19C")]
	public ulong AddNotifyRTCRoomConnectionChanged(ref AddNotifyRTCRoomConnectionChangedOptions options, object clientData, OnRTCRoomConnectionChangedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60012EC")]
	[Address(RVA = "0x1B89158", Offset = "0x1B85158", Length = "0x188")]
	public ulong AddNotifySendLobbyNativeInviteRequested(ref AddNotifySendLobbyNativeInviteRequestedOptions options, object clientData, OnSendLobbyNativeInviteRequestedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60012ED")]
	[Address(RVA = "0x1B89394", Offset = "0x1B85394", Length = "0xD8")]
	public Result CopyLobbyDetailsHandle(ref CopyLobbyDetailsHandleOptions options, out LobbyDetails outLobbyDetailsHandle)
	{
		outLobbyDetailsHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x60012EE")]
	[Address(RVA = "0x1B8946C", Offset = "0x1B8546C", Length = "0xD4")]
	public Result CopyLobbyDetailsHandleByInviteId(ref CopyLobbyDetailsHandleByInviteIdOptions options, out LobbyDetails outLobbyDetailsHandle)
	{
		outLobbyDetailsHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x60012EF")]
	[Address(RVA = "0x1B89540", Offset = "0x1B85540", Length = "0xD4")]
	public Result CopyLobbyDetailsHandleByUiEventId(ref CopyLobbyDetailsHandleByUiEventIdOptions options, out LobbyDetails outLobbyDetailsHandle)
	{
		outLobbyDetailsHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x60012F0")]
	[Address(RVA = "0x1B89614", Offset = "0x1B85614", Length = "0x188")]
	public void CreateLobby(ref CreateLobbyOptions options, object clientData, OnCreateLobbyCallback completionDelegate)
	{
	}

	[Token(Token = "0x60012F1")]
	[Address(RVA = "0x1B89850", Offset = "0x1B85850", Length = "0xD4")]
	public Result CreateLobbySearch(ref CreateLobbySearchOptions options, out LobbySearch outLobbySearchHandle)
	{
		outLobbySearchHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x60012F2")]
	[Address(RVA = "0x1B89924", Offset = "0x1B85924", Length = "0x184")]
	public void DestroyLobby(ref DestroyLobbyOptions options, object clientData, OnDestroyLobbyCallback completionDelegate)
	{
	}

	[Token(Token = "0x60012F3")]
	[Address(RVA = "0x1B89B5C", Offset = "0x1B85B5C", Length = "0xE8")]
	public Result GetConnectString(ref GetConnectStringOptions options, out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x60012F4")]
	[Address(RVA = "0x1B89C44", Offset = "0x1B85C44", Length = "0x9C")]
	public uint GetInviteCount(ref GetInviteCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x60012F5")]
	[Address(RVA = "0x1B89CE0", Offset = "0x1B85CE0", Length = "0xE8")]
	public Result GetInviteIdByIndex(ref GetInviteIdByIndexOptions options, out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x60012F6")]
	[Address(RVA = "0x1B89DC8", Offset = "0x1B85DC8", Length = "0xE8")]
	public Result GetRTCRoomName(ref GetRTCRoomNameOptions options, out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x60012F7")]
	[Address(RVA = "0x1B89EB0", Offset = "0x1B85EB0", Length = "0x184")]
	public void HardMuteMember(ref HardMuteMemberOptions options, object clientData, OnHardMuteMemberCallback completionDelegate)
	{
	}

	[Token(Token = "0x60012F8")]
	[Address(RVA = "0x1B8A0E8", Offset = "0x1B860E8", Length = "0xC4")]
	public Result IsRTCRoomConnected(ref IsRTCRoomConnectedOptions options, out bool outIsConnected)
	{
		outIsConnected = default;
		return Result.Success;
	}

	[Token(Token = "0x60012F9")]
	[Address(RVA = "0x1B8A1AC", Offset = "0x1B861AC", Length = "0x184")]
	public void JoinLobby(ref JoinLobbyOptions options, object clientData, OnJoinLobbyCallback completionDelegate)
	{
	}

	[Token(Token = "0x60012FA")]
	[Address(RVA = "0x1B8A3E4", Offset = "0x1B863E4", Length = "0x184")]
	public void JoinLobbyById(ref JoinLobbyByIdOptions options, object clientData, OnJoinLobbyByIdCallback completionDelegate)
	{
	}

	[Token(Token = "0x60012FB")]
	[Address(RVA = "0x1B8A61C", Offset = "0x1B8661C", Length = "0x180")]
	public void JoinRTCRoom(ref JoinRTCRoomOptions options, object clientData, OnJoinRTCRoomCallback completionDelegate)
	{
	}

	[Token(Token = "0x60012FC")]
	[Address(RVA = "0x1B8A850", Offset = "0x1B86850", Length = "0x180")]
	public void KickMember(ref KickMemberOptions options, object clientData, OnKickMemberCallback completionDelegate)
	{
	}

	[Token(Token = "0x60012FD")]
	[Address(RVA = "0x1B8AA84", Offset = "0x1B86A84", Length = "0x184")]
	public void LeaveLobby(ref LeaveLobbyOptions options, object clientData, OnLeaveLobbyCallback completionDelegate)
	{
	}

	[Token(Token = "0x60012FE")]
	[Address(RVA = "0x1B8ACBC", Offset = "0x1B86CBC", Length = "0x184")]
	public void LeaveRTCRoom(ref LeaveRTCRoomOptions options, object clientData, OnLeaveRTCRoomCallback completionDelegate)
	{
	}

	[Token(Token = "0x60012FF")]
	[Address(RVA = "0x1B8AEF4", Offset = "0x1B86EF4", Length = "0xE4")]
	public Result ParseConnectString(ref ParseConnectStringOptions options, out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x6001300")]
	[Address(RVA = "0x1B8B054", Offset = "0x1B87054", Length = "0x180")]
	public void PromoteMember(ref PromoteMemberOptions options, object clientData, OnPromoteMemberCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001301")]
	[Address(RVA = "0x1B8B324", Offset = "0x1B87324", Length = "0x17C")]
	public void QueryInvites(ref QueryInvitesOptions options, object clientData, OnQueryInvitesCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001302")]
	[Address(RVA = "0x1B8B5D0", Offset = "0x1B875D0", Length = "0x184")]
	public void RejectInvite(ref RejectInviteOptions options, object clientData, OnRejectInviteCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001303")]
	[Address(RVA = "0x1B8B894", Offset = "0x1B87894", Length = "0x74")]
	public void RemoveNotifyJoinLobbyAccepted(ulong inId)
	{
	}

	[Token(Token = "0x6001304")]
	[Address(RVA = "0x1B8B908", Offset = "0x1B87908", Length = "0x74")]
	public void RemoveNotifyLeaveLobbyRequested(ulong inId)
	{
	}

	[Token(Token = "0x6001305")]
	[Address(RVA = "0x1B8B97C", Offset = "0x1B8797C", Length = "0x74")]
	public void RemoveNotifyLobbyInviteAccepted(ulong inId)
	{
	}

	[Token(Token = "0x6001306")]
	[Address(RVA = "0x1B8B9F0", Offset = "0x1B879F0", Length = "0x74")]
	public void RemoveNotifyLobbyInviteReceived(ulong inId)
	{
	}

	[Token(Token = "0x6001307")]
	[Address(RVA = "0x1B8BA64", Offset = "0x1B87A64", Length = "0x74")]
	public void RemoveNotifyLobbyInviteRejected(ulong inId)
	{
	}

	[Token(Token = "0x6001308")]
	[Address(RVA = "0x1B8BAD8", Offset = "0x1B87AD8", Length = "0x74")]
	public void RemoveNotifyLobbyMemberStatusReceived(ulong inId)
	{
	}

	[Token(Token = "0x6001309")]
	[Address(RVA = "0x1B8BB4C", Offset = "0x1B87B4C", Length = "0x74")]
	public void RemoveNotifyLobbyMemberUpdateReceived(ulong inId)
	{
	}

	[Token(Token = "0x600130A")]
	[Address(RVA = "0x1B8BBC0", Offset = "0x1B87BC0", Length = "0x74")]
	public void RemoveNotifyLobbyUpdateReceived(ulong inId)
	{
	}

	[Token(Token = "0x600130B")]
	[Address(RVA = "0x1B8BC34", Offset = "0x1B87C34", Length = "0x74")]
	public void RemoveNotifyRTCRoomConnectionChanged(ulong inId)
	{
	}

	[Token(Token = "0x600130C")]
	[Address(RVA = "0x1B8BCA8", Offset = "0x1B87CA8", Length = "0x74")]
	public void RemoveNotifySendLobbyNativeInviteRequested(ulong inId)
	{
	}

	[Token(Token = "0x600130D")]
	[Address(RVA = "0x1B8BD1C", Offset = "0x1B87D1C", Length = "0x180")]
	public void SendInvite(ref SendInviteOptions options, object clientData, OnSendInviteCallback completionDelegate)
	{
	}

	[Token(Token = "0x600130E")]
	[Address(RVA = "0x1B8BFEC", Offset = "0x1B87FEC", Length = "0x17C")]
	public void UpdateLobby(ref UpdateLobbyOptions options, object clientData, OnUpdateLobbyCallback completionDelegate)
	{
	}

	[Token(Token = "0x600130F")]
	[Address(RVA = "0x1B8C298", Offset = "0x1B88298", Length = "0xD8")]
	public Result UpdateLobbyModification(ref UpdateLobbyModificationOptions options, out LobbyModification outLobbyModificationHandle)
	{
		outLobbyModificationHandle = null;
		return Result.Success;
	}
}
