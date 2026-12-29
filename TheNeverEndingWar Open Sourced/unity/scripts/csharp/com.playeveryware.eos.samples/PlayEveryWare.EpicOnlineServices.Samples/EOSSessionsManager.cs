using System;
using System.Collections.Generic;
using System.Diagnostics;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.Sessions;
using UnityEngine.Events;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000041")]
public class EOSSessionsManager : IEOSSubManager
{
	[Token(Token = "0x2000042")]
	private class DestroySessionClientData
	{
		[Token(Token = "0x400014C")]
		[FieldOffset(Offset = "0x10")]
		public SessionsManagerDestroySessionCallback DestroyCallback;

		[Token(Token = "0x400014D")]
		[FieldOffset(Offset = "0x18")]
		public string SessionToDestroyName;

		[Token(Token = "0x60001FF")]
		[Address(RVA = "0x1C1771C", Offset = "0x1C1371C", Length = "0x44")]
		public DestroySessionClientData(SessionsManagerDestroySessionCallback callback, string sessionToDestroyName)
		{
		}
	}

	[Token(Token = "0x4000124")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<string, Session> CurrentSessions;

	[Token(Token = "0x4000125")]
	[FieldOffset(Offset = "0x18")]
	private SessionSearch CurrentSearch;

	[Token(Token = "0x4000126")]
	[FieldOffset(Offset = "0x20")]
	private string KnownPresenceSessionId;

	[Token(Token = "0x4000127")]
	[FieldOffset(Offset = "0x28")]
	private Dictionary<Session, SessionDetails> Invites;

	[Token(Token = "0x4000128")]
	[FieldOffset(Offset = "0x30")]
	private Session CurrentInvite;

	[Token(Token = "0x4000129")]
	[FieldOffset(Offset = "0x38")]
	private ulong JoinedSessionIndex;

	[Token(Token = "0x400012A")]
	private const string JOINED_SESSION_NAME = "Session#";

	[Token(Token = "0x400012B")]
	private const uint JOINED_SESSION_NAME_ROTATION_NUM = 9u;

	[Token(Token = "0x400012C")]
	private const int JOINED_SESSION_NAME_ROTATION = 9;

	[Token(Token = "0x400012D")]
	private const string BUCKET_ID = "SessionSample:Region";

	[Token(Token = "0x400012E")]
	private const string EOS_SESSIONS_SEARCH_BUCKET_ID = "bucket";

	[Token(Token = "0x400012F")]
	private const string EOS_SESSIONS_SEARCH_EMPTY_SERVERS_ONLY = "emptyonly";

	[Token(Token = "0x4000130")]
	private const string EOS_SESSIONS_SEARCH_NONEMPTY_SERVERS_ONLY = "nonemptyonly";

	[Token(Token = "0x4000131")]
	private const string EOS_SESSIONS_SEARCH_MINSLOTSAVAILABLE = "minslotsavailable";

	[Token(Token = "0x4000132")]
	[FieldOffset(Offset = "0x40")]
	private Queue<Action> UIOnSessionModified;

	[Token(Token = "0x4000133")]
	[FieldOffset(Offset = "0x48")]
	private Queue<Action> UIOnJoinSession;

	[Token(Token = "0x4000134")]
	[FieldOffset(Offset = "0x50")]
	private Queue<Action> UIOnLeaveSession;

	[Token(Token = "0x4000135")]
	[FieldOffset(Offset = "0x58")]
	private Queue<Action> UIOnSessionSearchCompleted;

	[Token(Token = "0x4000136")]
	[FieldOffset(Offset = "0x60")]
	public UnityEvent OnPresenceChange;

	[Token(Token = "0x4000137")]
	public const ulong INVALID_NOTIFICATIONID = 0uL;

	[Token(Token = "0x4000138")]
	[FieldOffset(Offset = "0x68")]
	public ulong SessionInviteNotificationHandle;

	[Token(Token = "0x4000139")]
	[FieldOffset(Offset = "0x70")]
	public ulong SessionInviteAcceptedNotificationHandle;

	[Token(Token = "0x400013A")]
	[FieldOffset(Offset = "0x78")]
	public ulong SessionJoinGameNotificationHandle;

	[Token(Token = "0x400013B")]
	[FieldOffset(Offset = "0x80")]
	private bool subscribtedToGameInvites;

	[Token(Token = "0x400013C")]
	[FieldOffset(Offset = "0x81")]
	private bool userLoggedIn;

	[Token(Token = "0x400013D")]
	private const string P2P_SESSION_STATUS_SOCKET_NAME = "SESSIONSTATUS";

	[Token(Token = "0x400013E")]
	private const byte P2P_SESSION_STATUS_UPDATE_CHANNEL = 15;

	[Token(Token = "0x400013F")]
	private const string P2P_INFORM_SESSION_MESSAGE_BASE = "SESSIONINFORMATION";

	[Token(Token = "0x4000140")]
	private const string P2P_INFORM_SESSION_MESSAGE_FORMAT = "SESSIONINFORMATION ({0}) ({1}) ({2}) ({3})";

	[Token(Token = "0x4000141")]
	private const string P2P_JOINING_SESSION_MESSAGE_ELEMENT = "JOIN";

	[Token(Token = "0x4000142")]
	private const string P2P_LEAVING_SESSION_MESSAGE_ELEMENT = "LEAVE";

	[Token(Token = "0x4000143")]
	private const string P2P_REFRESH_SESSION_MESSAGE_ELEMENT = "REFRESH";

	[Token(Token = "0x4000144")]
	private const string P2P_SESSION_OWNER_DESTROYED_SESSION_MESSAGE_ELEMENT = "DESTROY";

	[Token(Token = "0x4000145")]
	private const string P2P_SESSION_OWNER_SESSIONISSTARTED_ELEMENT = "STARTED";

	[Token(Token = "0x4000146")]
	private const string P2P_SESSION_OWNER_SESSIONISENDED_ELEMENT = "ENDED";

	[Token(Token = "0x4000147")]
	private const string P2P_SESSION_OWNER_INFORM_ALLREGISTEREDUSERS = "REGISTEREDUSERSUPDATED";

	[Token(Token = "0x17000009")]
	[field: Token(Token = "0x4000148")]
	[field: FieldOffset(Offset = "0x88")]
	private ulong P2PSessionPeerRequestConnectionNotificationId
	{
		[Token(Token = "0x60001AB")]
		[Address(RVA = "0x1C11D84", Offset = "0x1C0DD84", Length = "0x8")]
		get;
		[Token(Token = "0x60001AC")]
		[Address(RVA = "0x1C11D8C", Offset = "0x1C0DD8C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700000A")]
	[field: Token(Token = "0x4000149")]
	[field: FieldOffset(Offset = "0x90")]
	private ulong P2PSessionPeerDisconnectConnectionNotificationId
	{
		[Token(Token = "0x60001AD")]
		[Address(RVA = "0x1C11D94", Offset = "0x1C0DD94", Length = "0x8")]
		get;
		[Token(Token = "0x60001AE")]
		[Address(RVA = "0x1C11D9C", Offset = "0x1C0DD9C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700000B")]
	[field: Token(Token = "0x400014A")]
	[field: FieldOffset(Offset = "0x98")]
	private SessionSearch P2PSessionRefreshSessionSearch
	{
		[Token(Token = "0x60001AF")]
		[Address(RVA = "0x1C11DA4", Offset = "0x1C0DDA4", Length = "0x8")]
		get;
		[Token(Token = "0x60001B0")]
		[Address(RVA = "0x1C11DAC", Offset = "0x1C0DDAC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700000C")]
	[field: Token(Token = "0x400014B")]
	[field: FieldOffset(Offset = "0xA0")]
	public Action<Session, SessionDetails> UIOnSessionRefresh
	{
		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x1C11DB4", Offset = "0x1C0DDB4", Length = "0x8")]
		get;
		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x1C11DBC", Offset = "0x1C0DDBC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700000D")]
	public bool IsUserLoggedIn
	{
		[Token(Token = "0x60001BB")]
		[Address(RVA = "0x1C14158", Offset = "0x1C10158", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x60001B3")]
	[Address(RVA = "0x1C11DC4", Offset = "0x1C0DDC4", Length = "0x94")]
	public EOSSessionsManager()
	{
	}

	[Token(Token = "0x60001B4")]
	[Address(RVA = "0x1C11E58", Offset = "0x1C0DE58", Length = "0x25C")]
	private void Init()
	{
	}

	[Conditional("ENABLE_DEBUG_SESSIONS_MANAGER")]
	[Token(Token = "0x60001B5")]
	[Address(RVA = "0x1C120B4", Offset = "0x1C0E0B4", Length = "0x58")]
	internal static void Log(string toPrint)
	{
	}

	[Token(Token = "0x60001B6")]
	[Address(RVA = "0x1C1210C", Offset = "0x1C0E10C", Length = "0x428")]
	public bool Update()
	{
		return false;
	}

	[Token(Token = "0x60001B7")]
	[Address(RVA = "0x1C12F24", Offset = "0x1C0EF24", Length = "0xA8")]
	public void OnLoggedIn()
	{
	}

	[Token(Token = "0x60001B8")]
	[Address(RVA = "0x1C135C8", Offset = "0x1C0F5C8", Length = "0x1A8")]
	public void OnLoggedOut()
	{
	}

	[Token(Token = "0x60001B9")]
	[Address(RVA = "0x1C14078", Offset = "0x1C10078", Length = "0x4")]
	private void Reset()
	{
	}

	[Token(Token = "0x60001BA")]
	[Address(RVA = "0x1C1407C", Offset = "0x1C1007C", Length = "0xDC")]
	private void AcknowledgeEventId(ulong uiEventId, Result result)
	{
	}

	[Token(Token = "0x60001BC")]
	[Address(RVA = "0x1C14160", Offset = "0x1C10160", Length = "0x408")]
	public static void SetJoinInfo(string joinInfo, bool onLoggingOut = false)
	{
	}

	[Token(Token = "0x60001BD")]
	[Address(RVA = "0x1C14568", Offset = "0x1C10568", Length = "0xF8")]
	private static void OnSetPresenceCompleteCallback(ref SetPresenceCallbackInfo data)
	{
	}

	[Token(Token = "0x60001BE")]
	[Address(RVA = "0x1C14660", Offset = "0x1C10660", Length = "0xC48")]
	public bool CreateSession(Session session, SessionsManagerCreateSessionCallback createSessionCallback = null, bool presence = false)
	{
		return false;
	}

	[Token(Token = "0x60001BF")]
	[Address(RVA = "0x1C152A8", Offset = "0x1C112A8", Length = "0x318")]
	private void OnUpdateSessionCompleteCallback_ForCreate(ref UpdateSessionCallbackInfo data)
	{
	}

	[Token(Token = "0x60001C0")]
	[Address(RVA = "0x1C158C8", Offset = "0x1C118C8", Length = "0x8")]
	public SessionSearch GetCurrentSearch()
	{
		return null;
	}

	[Token(Token = "0x60001C1")]
	[Address(RVA = "0x1C158D0", Offset = "0x1C118D0", Length = "0x8")]
	public Dictionary<string, Session> GetCurrentSessions()
	{
		return null;
	}

	[Token(Token = "0x60001C2")]
	[Address(RVA = "0x1C158D8", Offset = "0x1C118D8", Length = "0x144")]
	public bool HasActiveLocalSessions()
	{
		return false;
	}

	[Token(Token = "0x60001C3")]
	[Address(RVA = "0x1C15A1C", Offset = "0x1C11A1C", Length = "0x274")]
	public bool HasPresenceSession()
	{
		return false;
	}

	[Token(Token = "0x60001C4")]
	[Address(RVA = "0x1C15C90", Offset = "0x1C11C90", Length = "0x4C")]
	public bool IsPresenceSession(string id)
	{
		return false;
	}

	[Token(Token = "0x60001C5")]
	[Address(RVA = "0x1C15CDC", Offset = "0x1C11CDC", Length = "0x68")]
	public bool TryGetSession(string name, out Session session)
	{
		session = null;
		return false;
	}

	[Token(Token = "0x60001C6")]
	[Address(RVA = "0x1C15D44", Offset = "0x1C11D44", Length = "0x1BC")]
	public bool TryGetSessionById(string id, out Session session)
	{
		session = null;
		return false;
	}

	[Token(Token = "0x60001C7")]
	[Address(RVA = "0x1C15F00", Offset = "0x1C11F00", Length = "0x64")]
	public bool TryGetPresenceSession(out Session foundSession)
	{
		foundSession = null;
		return false;
	}

	[Token(Token = "0x60001C8")]
	[Address(RVA = "0x1C15F64", Offset = "0x1C11F64", Length = "0x774")]
	public void Search(List<SessionAttribute> attributes, string bucketId = "SessionSample:Region")
	{
	}

	[Token(Token = "0x60001C9")]
	[Address(RVA = "0x1C166D8", Offset = "0x1C126D8", Length = "0x334")]
	public void SearchById(string sessionId, Action<SessionSearch> onSearchCompleted = null)
	{
	}

	[Token(Token = "0x60001CA")]
	[Address(RVA = "0x1C16A0C", Offset = "0x1C12A0C", Length = "0x120")]
	private void OnFindSessionsCompleteCallback(ref SessionSearchFindCallbackInfo data)
	{
	}

	[Token(Token = "0x60001CB")]
	[Address(RVA = "0x1C16B2C", Offset = "0x1C12B2C", Length = "0x3BC")]
	private void OnSearchResultsReceived(Action onSearchResultsRecevied = null)
	{
	}

	[Token(Token = "0x60001CC")]
	[Address(RVA = "0x1C16EE8", Offset = "0x1C12EE8", Length = "0x344")]
	public void RefreshSession(string localSessionName)
	{
	}

	[Token(Token = "0x60001CD")]
	[Address(RVA = "0x1C1722C", Offset = "0x1C1322C", Length = "0x34C")]
	private void OnRefreshSessionFindSessionsCompleteCallback(ref SessionSearchFindCallbackInfo info)
	{
	}

	[Token(Token = "0x60001CE")]
	[Address(RVA = "0x1C17578", Offset = "0x1C13578", Length = "0x1A4")]
	public void DestroySession(string name, SessionsManagerDestroySessionCallback destroySessionCallback = null)
	{
	}

	[Token(Token = "0x60001CF")]
	[Address(RVA = "0x1C17760", Offset = "0x1C13760", Length = "0x2E0")]
	private void OnDestroySessionCompleteCallback(ref DestroySessionCallbackInfo data)
	{
	}

	[Token(Token = "0x60001D0")]
	[Address(RVA = "0x1C13F70", Offset = "0x1C0FF70", Length = "0x108")]
	public void LeaveAllSessions()
	{
	}

	[Token(Token = "0x60001D1")]
	[Address(RVA = "0x1C17A40", Offset = "0x1C13A40", Length = "0x274")]
	public void JoinSession(SessionDetails sessionHandle, bool presenceSession, Action<Result> callback = null)
	{
	}

	[Token(Token = "0x60001D2")]
	[Address(RVA = "0x1C17D64", Offset = "0x1C13D64", Length = "0x14C")]
	private void OnJoinSessionListener(ref JoinSessionCallbackInfo data, SessionDetails sessionHandle, Action<Result> callback = null)
	{
	}

	[Token(Token = "0x60001D3")]
	[Address(RVA = "0x1C17EB0", Offset = "0x1C13EB0", Length = "0x224")]
	private void OnJoinSessionFinished(SessionDetails joinedSessionDetailsHandle, Action<Result> callback = null)
	{
	}

	[Token(Token = "0x60001D4")]
	[Address(RVA = "0x1C17CBC", Offset = "0x1C13CBC", Length = "0xA8")]
	private string GenerateJoinedSessionName(bool noIncrement = false)
	{
		return null;
	}

	[Token(Token = "0x60001D5")]
	[Address(RVA = "0x1C18620", Offset = "0x1C14620", Length = "0xE8")]
	private void JoinPresenceSessionById(string sessionId)
	{
	}

	[Token(Token = "0x60001D6")]
	[Address(RVA = "0x1C18710", Offset = "0x1C14710", Length = "0x134")]
	private void OnJoinGameAcceptedByEventId(ulong uiEventId)
	{
	}

	[Token(Token = "0x60001D7")]
	[Address(RVA = "0x1C18844", Offset = "0x1C14844", Length = "0xF8")]
	public SessionDetails MakeSessionHandleByEventId(ulong uiEventId)
	{
		return null;
	}

	[Token(Token = "0x60001D8")]
	[Address(RVA = "0x1C1893C", Offset = "0x1C1493C", Length = "0x8")]
	public void OnJoinSessionAcceptedListener(ref JoinSessionAcceptedCallbackInfo data)
	{
	}

	[Token(Token = "0x60001D9")]
	[Address(RVA = "0x1C18944", Offset = "0x1C14944", Length = "0x1E8")]
	public void StartSession(string name)
	{
	}

	[Token(Token = "0x60001DA")]
	[Address(RVA = "0x1C18B2C", Offset = "0x1C14B2C", Length = "0x2B8")]
	private void OnStartSessionCompleteCallBack(ref StartSessionCallbackInfo data)
	{
	}

	[Token(Token = "0x60001DB")]
	[Address(RVA = "0x1C193FC", Offset = "0x1C153FC", Length = "0x200")]
	public void EndSession(string name)
	{
	}

	[Token(Token = "0x60001DC")]
	[Address(RVA = "0x1C195FC", Offset = "0x1C155FC", Length = "0x280")]
	private void OnEndSessionCompleteCallback(ref EndSessionCallbackInfo data)
	{
	}

	[Token(Token = "0x60001DD")]
	[Address(RVA = "0x1C155C0", Offset = "0x1C115C0", Length = "0x1CC")]
	public void RegisterPlayer(string sessionName, ProductUserId userIdToRegister)
	{
	}

	[Token(Token = "0x60001DE")]
	[Address(RVA = "0x1C1987C", Offset = "0x1C1587C", Length = "0x194")]
	public void RegisterPlayers(string sessionName, ProductUserId[] userIdsToRegister)
	{
	}

	[Token(Token = "0x60001DF")]
	[Address(RVA = "0x1C19A10", Offset = "0x1C15A10", Length = "0x148")]
	private void OnRegisterCompleteCallback(ref RegisterPlayersCallbackInfo data)
	{
	}

	[Token(Token = "0x60001E0")]
	[Address(RVA = "0x1C19DA4", Offset = "0x1C15DA4", Length = "0x1CC")]
	public void UnregisterPlayer(string sessionName, ProductUserId userIdToUnRegister)
	{
	}

	[Token(Token = "0x60001E1")]
	[Address(RVA = "0x1C19F70", Offset = "0x1C15F70", Length = "0x194")]
	public void UnregisterPlayers(string sessionName, ProductUserId[] userIdsToUnRegister)
	{
	}

	[Token(Token = "0x60001E2")]
	[Address(RVA = "0x1C1A104", Offset = "0x1C16104", Length = "0x148")]
	private void OnUnregisterCompleteCallback(ref UnregisterPlayersCallbackInfo data)
	{
	}

	[Token(Token = "0x60001E3")]
	[Address(RVA = "0x1C1A24C", Offset = "0x1C1624C", Length = "0xB9C")]
	public bool ModifySession(Session session, Action callback = null)
	{
		return false;
	}

	[Token(Token = "0x60001E4")]
	[Address(RVA = "0x1C1ADF0", Offset = "0x1C16DF0", Length = "0x200")]
	private void OnUpdateSessionCompleteCallback(ref UpdateSessionCallbackInfo data)
	{
	}

	[Token(Token = "0x60001E5")]
	[Address(RVA = "0x1C1578C", Offset = "0x1C1178C", Length = "0x13C")]
	private void OnSessionUpdateFinished(bool success, string sessionName, string sessionId, bool removeSessionOnFailure = false)
	{
	}

	[Token(Token = "0x60001E6")]
	[Address(RVA = "0x1C12FCC", Offset = "0x1C0EFCC", Length = "0x220")]
	public void SubscribeToGameInvites()
	{
	}

	[Token(Token = "0x60001E7")]
	[Address(RVA = "0x1C13AAC", Offset = "0x1C0FAAC", Length = "0x1BC")]
	public void UnsubscribeFromGameInvites()
	{
	}

	[Token(Token = "0x60001E8")]
	[Address(RVA = "0x1C1AFF0", Offset = "0x1C16FF0", Length = "0x8")]
	public Dictionary<Session, SessionDetails> GetInvites()
	{
		return null;
	}

	[Token(Token = "0x60001E9")]
	[Address(RVA = "0x1C1AFF8", Offset = "0x1C16FF8", Length = "0x8")]
	public Session GetCurrentInvite()
	{
		return null;
	}

	[Token(Token = "0x60001EA")]
	[Address(RVA = "0x1C1B000", Offset = "0x1C17000", Length = "0x298")]
	public void InviteToSession(string sessionName, ProductUserId friendId)
	{
	}

	[Token(Token = "0x60001EB")]
	[Address(RVA = "0x1C1B298", Offset = "0x1C17298", Length = "0xF8")]
	private void OnSendInviteCompleteCallback(ref SendInviteCallbackInfo data)
	{
	}

	[Token(Token = "0x60001EC")]
	[Address(RVA = "0x1C1B390", Offset = "0x1C17390", Length = "0x94")]
	public void SetInviteSession(Session session, SessionDetails sessionDetails)
	{
	}

	[Token(Token = "0x60001ED")]
	[Address(RVA = "0x1C1B4F8", Offset = "0x1C174F8", Length = "0x11C")]
	public SessionDetails MakeSessionHandleByInviteId(string inviteId)
	{
		return null;
	}

	[Token(Token = "0x60001EE")]
	[Address(RVA = "0x1C1B614", Offset = "0x1C17614", Length = "0xD8")]
	public void AcceptLobbyInvite(bool invitePresenceToggled)
	{
	}

	[Token(Token = "0x60001EF")]
	[Address(RVA = "0x1C1B6EC", Offset = "0x1C176EC", Length = "0x4")]
	public void DeclineLobbyInvite()
	{
	}

	[Token(Token = "0x60001F0")]
	[Address(RVA = "0x1C1B424", Offset = "0x1C17424", Length = "0xD4")]
	private void PopLobbyInvite()
	{
	}

	[Token(Token = "0x60001F1")]
	[Address(RVA = "0x1C1B6F0", Offset = "0x1C176F0", Length = "0x180")]
	public void OnSessionInviteReceivedListener(ref SessionInviteReceivedCallbackInfo data)
	{
	}

	[Token(Token = "0x60001F2")]
	[Address(RVA = "0x1C1B870", Offset = "0x1C17870", Length = "0x108")]
	public void OnSessionInviteAcceptedListener(ref SessionInviteAcceptedCallbackInfo data)
	{
	}

	[Token(Token = "0x60001F3")]
	[Address(RVA = "0x1C131EC", Offset = "0x1C0F1EC", Length = "0x3DC")]
	private void SubscribeToSessionMessageConnectionRequests()
	{
	}

	[Token(Token = "0x60001F4")]
	[Address(RVA = "0x1C13C68", Offset = "0x1C0FC68", Length = "0x308")]
	private void UnsubscribeToSessionMessageConnectionRequests()
	{
	}

	[Token(Token = "0x60001F5")]
	[Address(RVA = "0x1C180D4", Offset = "0x1C140D4", Length = "0x54C")]
	private void InformSessionOwnerWithMessage(string localSessionName, string messageDetail, string additionalPayload = "")
	{
	}

	[Token(Token = "0x60001F6")]
	[Address(RVA = "0x1C18DE4", Offset = "0x1C14DE4", Length = "0x618")]
	private void InformSessionMembers(string localSessionName, string messageDetail, string additionalPayload = "")
	{
	}

	[Token(Token = "0x60001F7")]
	[Address(RVA = "0x1C1B978", Offset = "0x1C17978", Length = "0x334")]
	private void SendP2PMessage(string message, ProductUserId userToSendTo)
	{
	}

	[Token(Token = "0x60001F8")]
	[Address(RVA = "0x1C12534", Offset = "0x1C0E534", Length = "0x9F0")]
	private void HandleReceivedP2PMessages()
	{
	}

	[Token(Token = "0x60001F9")]
	[Address(RVA = "0x1C1BCAC", Offset = "0x1C17CAC", Length = "0x370")]
	private void InformUserOfCurrentSessionStatus(string sessionName, ProductUserId userId)
	{
	}

	[Token(Token = "0x60001FA")]
	[Address(RVA = "0x1C19B58", Offset = "0x1C15B58", Length = "0x24C")]
	private void InformUsersOfRegistrationStatusChange(string sessionName)
	{
	}

	[Token(Token = "0x60001FB")]
	[Address(RVA = "0x1C1C01C", Offset = "0x1C1801C", Length = "0x5B8")]
	private void HandleRegistrationChangeMessage(string sessionId, string userIdCSV)
	{
	}

	[Token(Token = "0x60001FC")]
	[Address(RVA = "0x1C13770", Offset = "0x1C0F770", Length = "0x33C")]
	private void InformOnDestroy(string sessionName)
	{
	}

	[Token(Token = "0x60001FD")]
	[Address(RVA = "0x1C1C5D4", Offset = "0x1C185D4", Length = "0x40C")]
	private void OnIncomingSessionsConnectionRequest(ref OnIncomingConnectionRequestInfo data)
	{
	}

	[Token(Token = "0x60001FE")]
	[Address(RVA = "0x1C1C9E0", Offset = "0x1C189E0", Length = "0x2C4")]
	private void OnIncomingSessionsDisconnect(ref OnRemoteConnectionClosedInfo data)
	{
	}
}
