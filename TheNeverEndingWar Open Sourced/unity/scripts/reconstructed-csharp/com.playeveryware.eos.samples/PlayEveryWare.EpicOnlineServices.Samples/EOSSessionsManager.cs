using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.Sessions;
using Epic.OnlineServices.UI;
using Unity.IL2CPP.Metadata;
using UnityEngine;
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
			object obj = this + 16;
			obj = callback;
			// not recovered: Method not found @1833880
			object obj2 = this + 24;
			obj2 = sessionToDestroyName;
			// not recovered: Method not found @1833880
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

	[CompilerGenerated]
	[Token(Token = "0x4000148")]
	[FieldOffset(Offset = "0x88")]
	private ulong P2PSessionPeerRequestConnectionNotificationId__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000149")]
	[FieldOffset(Offset = "0x90")]
	private ulong P2PSessionPeerDisconnectConnectionNotificationId__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400014A")]
	[FieldOffset(Offset = "0x98")]
	private SessionSearch P2PSessionRefreshSessionSearch__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400014B")]
	[FieldOffset(Offset = "0xA0")]
	private Action<Session, SessionDetails> UIOnSessionRefresh__BackingField;

	[Token(Token = "0x17000009")]
	private ulong P2PSessionPeerRequestConnectionNotificationId
	{
		[CompilerGenerated]
		[Token(Token = "0x60001AB")]
		[Address(RVA = "0x1C11D84", Offset = "0x1C0DD84", Length = "0x8")]
		get
		{
			return P2PSessionPeerRequestConnectionNotificationId__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60001AC")]
		[Address(RVA = "0x1C11D8C", Offset = "0x1C0DD8C", Length = "0x8")]
		set
		{
			P2PSessionPeerRequestConnectionNotificationId__BackingField = value;
		}
	}

	[Token(Token = "0x1700000A")]
	private ulong P2PSessionPeerDisconnectConnectionNotificationId
	{
		[CompilerGenerated]
		[Token(Token = "0x60001AD")]
		[Address(RVA = "0x1C11D94", Offset = "0x1C0DD94", Length = "0x8")]
		get
		{
			return P2PSessionPeerDisconnectConnectionNotificationId__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60001AE")]
		[Address(RVA = "0x1C11D9C", Offset = "0x1C0DD9C", Length = "0x8")]
		set
		{
			P2PSessionPeerDisconnectConnectionNotificationId__BackingField = value;
		}
	}

	[Token(Token = "0x1700000B")]
	private SessionSearch P2PSessionRefreshSessionSearch
	{
		[CompilerGenerated]
		[Token(Token = "0x60001AF")]
		[Address(RVA = "0x1C11DA4", Offset = "0x1C0DDA4", Length = "0x8")]
		get
		{
			return P2PSessionRefreshSessionSearch__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60001B0")]
		[Address(RVA = "0x1C11DAC", Offset = "0x1C0DDAC", Length = "0x8")]
		set
		{
			object obj = this + 152;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700000C")]
	public Action<Session, SessionDetails> UIOnSessionRefresh
	{
		[CompilerGenerated]
		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x1C11DB4", Offset = "0x1C0DDB4", Length = "0x8")]
		get
		{
			return UIOnSessionRefresh__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x1C11DBC", Offset = "0x1C0DDBC", Length = "0x8")]
		set
		{
			object obj = this + 160;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700000D")]
	public bool IsUserLoggedIn
	{
		[Token(Token = "0x60001BB")]
		[Address(RVA = "0x1C14158", Offset = "0x1C10158", Length = "0x8")]
		get
		{
			return userLoggedIn;
		}
	}

	[Token(Token = "0x60001B3")]
	[Address(RVA = "0x1C11DC4", Offset = "0x1C0DDC4", Length = "0x94")]
	public EOSSessionsManager()
	{
		// not recovered: Unmanaged memory load: [3CD8968]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v41 @ X8_v5+98]
		object obj4 = 0;
		object obj5 = this + 32;
		obj5 = obj4;
		// not recovered: Method not found @1833880
		UnityEvent unityEvent = new UnityEvent();
		object obj6 = this + 96;
		obj6 = unityEvent;
		// not recovered: Method not found @1833880
		base._002Ector();
		Init();
	}

	[Token(Token = "0x60001B4")]
	[Address(RVA = "0x1C11E58", Offset = "0x1C0DE58", Length = "0x25C")]
	private void Init()
	{
		((SessionSearch)(object)(this + 24))?.Release();
		object obj = this + 16;
		if (obj != null)
		{
			// not recovered: Method not found @26BF84C
		}
		// not recovered: Unmanaged memory load: [3CE3368]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE3358]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE3370]
		object obj4 = 0;
		object obj5 = this + 40;
		if (obj5 != null)
		{
			// not recovered: Method not found @26BF84C
		}
		object obj6 = this + 48;
		obj6 = 0;
		// not recovered: Method not found @1833880
		userLoggedIn = false;
		object obj7 = this + 160;
		obj7 = 0;
		// not recovered: Method not found @1833880
		Queue<System.__Canon> queue = new Queue<System.__Canon>();
		object obj8 = this + 64;
		obj8 = queue;
		// not recovered: Method not found @1833880
		Queue<System.__Canon> queue2 = new Queue<System.__Canon>();
		object obj9 = this + 72;
		obj9 = queue2;
		// not recovered: Method not found @1833880
		Queue<System.__Canon> queue3 = new Queue<System.__Canon>();
		object obj10 = this + 80;
		obj10 = queue3;
		// not recovered: Method not found @1833880
		Queue<System.__Canon> queue4 = new Queue<System.__Canon>();
		object obj11 = this + 88;
		obj11 = queue4;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> currentSessions = new Dictionary<System.__Canon, System.__Canon>();
		CurrentSessions = (Dictionary<string, Session>)(object)currentSessions;
		// not recovered: Method not found @1833880
		SessionSearch currentSearch = new SessionSearch();
		CurrentSearch = currentSearch;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE32E8]
		object obj12 = 0;
		Dictionary<System.__Canon, System.__Canon> invites = new Dictionary<System.__Canon, System.__Canon>();
		Invites = (Dictionary<Session, SessionDetails>)(object)invites;
		// not recovered: Method not found @1833880
		obj6 = 0;
		// not recovered: Method not found @1833880
		SessionSearch sessionSearch = new SessionSearch();
		object obj13 = this + 152;
		obj13 = sessionSearch;
		// not recovered: Method not found @1833880
	}

	[Conditional("ENABLE_DEBUG_SESSIONS_MANAGER")]
	[Token(Token = "0x60001B5")]
	[Address(RVA = "0x1C120B4", Offset = "0x1C0E0B4", Length = "0x58")]
	internal static void Log(string toPrint)
	{
		Debug.Log(toPrint);
	}

	[Token(Token = "0x60001B6")]
	[Address(RVA = "0x1C1210C", Offset = "0x1C0E10C", Length = "0x428")]
	public unsafe bool Update()
	{
		ActiveSessionInfo? outActiveSessionInfo = default;
		Session session = (Session)(&outActiveSessionInfo);
		session.doesLocalUserOwnSession = (bool?)(object)0;
		_ = 0;
		_ = 0;
		_ = 0;
		HandleReceivedP2PMessages();
		bool flag = CurrentSessions == null;
		Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
		outActiveSessionInfo = (ActiveSessionInfo?)(object)0;
		ActiveSessionCopyInfoOptions activeSessionCopyInfoOptions = (ActiveSessionCopyInfoOptions)0;
		object obj2 = default;
		object obj = obj2;
		ActiveSessionInfo? activeSessionInfo = (ActiveSessionInfo?)(object)0;
		object obj8;
		object obj21 = default;
		object obj22 = default;
		NullReferenceException ex5 = default;
		nint num = default;
		NullReferenceException ex6;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE3380]
			object format = 0;
			// not recovered: Unmanaged memory load: [3CE3330]
			object arg = 0;
			// not recovered: Unmanaged memory load: [3CE3378]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = ((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj5 = 0;
			_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
			outActiveSessionInfo = (ActiveSessionInfo?)(object)0;
			activeSessionCopyInfoOptions = (ActiveSessionCopyInfoOptions)0;
			object obj6 = 0;
			object obj7 = 0;
			obj8 = 0;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
			string value = default;
			Session session2 = default;
			object obj15 = default;
			Unity.IL2CPP.Metadata.__Il2CppInt32Enum value2 = default;
			ActiveSessionInfo? activeSessionInfo2 = default;
			object obj23;
			while (enumerator2.MoveNext())
			{
				bool flag2 = string.IsNullOrEmpty(value);
				bool flag3 = !flag2;
				object obj9 = !flag3;
				if (obj9 != null)
				{
					continue;
				}
				Handle handle;
				if (session2 != null)
				{
					if (!session2.IsValid())
					{
						continue;
					}
					bool flag4 = (byte)(~(session2.UpdateInProgress ? 1u : 0u)) != 0;
					object obj10 = !flag4;
					if (obj10 != null)
					{
						continue;
					}
					bool flag5 = session2.ActiveSession != null;
					bool flag6 = !flag5;
					object obj11 = null;
					if (flag6)
					{
						continue;
					}
					bool flag7 = obj6 == null;
					object obj12 = !flag7;
					if (obj12 == null)
					{
						obj6 = 1;
					}
					EOSManager.EOSSingleton instance = EOSManager.Instance;
					bool flag8 = instance == null;
					obj11 = null;
					num = unchecked((nint)null);
					if (flag8)
					{
						goto IL_0489;
					}
					object obj13 = obj5;
					// not recovered: Unmanaged memory load: [v554 @ X0_v49+98]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [v501 @ X8_v23+38]
					bool flag9 = (nint)0 == 0;
					obj11 = null;
					handle = null;
					if (!flag9)
					{
						// not recovered: Unmanaged memory load: [v501 @ X8_v23+38]
						SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
						bool flag10 = (object)session2.ActiveSession == null;
						activeSessionCopyInfoOptions = (ActiveSessionCopyInfoOptions)0;
						obj11 = null;
						handle = null;
						if (!flag10)
						{
							Result result = session2.ActiveSession.CopyInfo(ref activeSessionCopyInfoOptions, out outActiveSessionInfo);
							Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum2;
							object obj17;
							if (result != Result.Success)
							{
								// not recovered: Method not found @1833988
								obj11 = obj4;
								string message = string.Format((string)format, arg, obj4, obj15);
								bool flag11 = obj7 == null;
								object obj16 = !flag11;
								if (obj16 == null)
								{
									obj7 = 1;
								}
								Debug.LogError(message);
								_Il2CppInt32Enum2 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)result;
								obj17 = obj15;
								activeSessionCopyInfoOptions = (ActiveSessionCopyInfoOptions)0;
								continue;
							}
							bool flag12 = (ActiveSessionInfo)outActiveSessionInfo == (ActiveSessionInfo)(object)0;
							obj17 = null;
							activeSessionCopyInfoOptions = (ActiveSessionCopyInfoOptions)0;
							obj11 = (object)(&outActiveSessionInfo);
							if (flag12)
							{
								continue;
							}
							_Il2CppInt32Enum2 = value2;
							object obj18 = (int)result >> 32;
							if ((nint)session2.SessionState == (nint)obj18)
							{
								object obj19 = result & (Result)0xFF;
								bool flag13 = obj19 == null;
								object obj20 = !flag13;
								_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)result;
								obj21 = obj8;
								obj17 = null;
								activeSessionCopyInfoOptions = (ActiveSessionCopyInfoOptions)0;
								obj11 = null;
								if (obj20 != null)
								{
									continue;
								}
							}
							Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum3;
							if ((ActiveSessionInfo)outActiveSessionInfo != (ActiveSessionInfo)(object)0)
							{
								_Il2CppInt32Enum2 = value2;
								obj11 = null;
								_Il2CppInt32Enum3 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)result;
							}
							else
							{
								obj11 = null;
								_Il2CppInt32Enum3 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
							}
							Unity.IL2CPP.Metadata.__Il2CppInt32Enum value3 = _Il2CppInt32Enum.Value;
							session2.SessionState = (OnlineSessionState)value3;
							_Il2CppInt32Enum = _Il2CppInt32Enum3;
							obj21 = obj8;
							obj17 = null;
							activeSessionCopyInfoOptions = (ActiveSessionCopyInfoOptions)0;
							obj8 = 1;
							continue;
						}
						goto IL_0473;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
					handle = null;
				}
				NullReferenceException ex2 = new NullReferenceException();
				goto IL_0473;
				IL_0473:
				NullReferenceException ex3 = new NullReferenceException();
				num = (nint)handle;
				goto IL_0489;
				IL_0489:
				NullReferenceException ex4 = new NullReferenceException();
				obj21 = obj8;
				obj = 0;
				obj22 = 0;
				obj23 = obj2;
				activeSessionInfo = activeSessionInfo2;
				ex5 = (NullReferenceException)(&enumerator2);
				goto IL_04c9;
			}
			// not recovered: Method not found @27AFA94
			obj = 0;
			obj22 = 0;
			obj23 = obj2;
			activeSessionInfo = activeSessionInfo2;
			num = unchecked((nint)null);
			ex5 = (NullReferenceException)(&enumerator2);
			ex6 = (NullReferenceException)(&enumerator2);
			goto IL_0417;
		}
		goto IL_04c9;
		IL_04d7:
		// not recovered: Method not found @186C100
		object obj24;
		OutOfMemoryException ex7;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj24 = obj22;
		}
		else
		{
			bool flag14 = num != 1;
			OutOfMemoryException ex8 = default;
			ex7 = ex8;
			if (flag14)
			{
				goto IL_072e;
			}
			// not recovered: Method not found @3AE3D70
			object obj25 = default;
			obj24 = obj25;
			// not recovered: Method not found @3AE3D80
			obj22 = obj25;
		}
		// not recovered: Method not found @27AFA94
		bool flag15 = obj24 == null;
		num = unchecked((nint)null);
		ex6 = ex5;
		obj8 = obj21;
		if (flag15)
		{
			goto IL_0417;
		}
		OutOfMemoryException ex9 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex7 = ex9;
		goto IL_072e;
		IL_0417:
		bool flag16 = obj == null;
		object obj26 = !flag16;
		if (obj26 == null)
		{
			return (byte)(obj8 & 1) != 0;
		}
		goto IL_04d7;
		IL_072e:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_04c9:
		ex6 = new NullReferenceException();
		goto IL_04d7;
	}

	[Token(Token = "0x60001B7")]
	[Address(RVA = "0x1C12F24", Offset = "0x1C0EF24", Length = "0xA8")]
	public void OnLoggedIn()
	{
		if (~(userLoggedIn ? 1u : 0u) == 0)
		{
			// not recovered: Unmanaged memory load: [3CE3410]
			object message = 0;
			Debug.LogWarning(message);
			return;
		}
		SubscribeToGameInvites();
		SubscribeToSessionMessageConnectionRequests();
		object obj = this + 48;
		obj = 0;
		// not recovered: Method not found @1833880
		_ = 1;
	}

	[Token(Token = "0x60001B8")]
	[Address(RVA = "0x1C135C8", Offset = "0x1C0F5C8", Length = "0x1A8")]
	public unsafe void OnLoggedOut()
	{
		object obj = default;
		object obj2 = default;
		NullReferenceException ex = default;
		object obj3;
		nint num = default;
		if (~(userLoggedIn ? 1u : 0u) == 0)
		{
			NullReferenceException ex2;
			if (CurrentSessions != null)
			{
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = ((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).GetEnumerator();
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
				while (enumerator2.MoveNext())
				{
					InformOnDestroy(null);
				}
				// not recovered: Method not found @27AFA94
				obj = 0;
				obj2 = 0;
				ex = (NullReferenceException)(&enumerator2);
				num = unchecked((nint)null);
				ex2 = (NullReferenceException)(&enumerator2);
				obj3 = 5;
				goto IL_029b;
			}
			ex2 = new NullReferenceException();
			goto IL_0118;
		}
		// not recovered: Unmanaged memory load: [3CE3460]
		object message = 0;
		Debug.LogWarning(message);
		return;
		IL_0118:
		// not recovered: Method not found @186C100
		object obj4;
		OutOfMemoryException ex3;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj4 = obj2;
		}
		else
		{
			bool flag = num != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag)
			{
				goto IL_0278;
			}
			// not recovered: Method not found @3AE3D70
			object obj5 = default;
			obj4 = obj5;
			// not recovered: Method not found @3AE3D80
			obj2 = obj5;
		}
		// not recovered: Method not found @27AFA94
		bool flag2 = obj4 == null;
		object obj6 = !flag2;
		if (obj6 == null)
		{
			num = unchecked((nint)null);
			NullReferenceException ex2 = ex;
			obj3 = 0;
			goto IL_029b;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex3 = ex5;
		goto IL_0278;
		IL_0278:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_029b:
		bool flag3 = obj == null;
		object obj7 = !flag3;
		if (obj7 == null)
		{
			if ((nint)obj3 != 5)
			{
				bool flag4 = obj3 == null;
				object obj8 = !flag4;
				if (obj8 != null)
				{
					return;
				}
			}
			UnsubscribeFromGameInvites();
			UnsubscribeToSessionMessageConnectionRequests();
			LeaveAllSessions();
			Init();
			return;
		}
		goto IL_0118;
	}

	[Token(Token = "0x60001B9")]
	[Address(RVA = "0x1C14078", Offset = "0x1C10078", Length = "0x4")]
	private void Reset()
	{
		Init();
	}

	[Token(Token = "0x60001BA")]
	[Address(RVA = "0x1C1407C", Offset = "0x1C1007C", Length = "0xDC")]
	private void AcknowledgeEventId(ulong uiEventId, Result result)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v82 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v66 @ X8_v8+38]
		UIInterface uIInterface = ((PlatformInterface)0).GetUIInterface();
		AcknowledgeEventIdOptions options = default;
		Result result2 = uIInterface.AcknowledgeEventId(ref options);
	}

	[Token(Token = "0x60001BC")]
	[Address(RVA = "0x1C14160", Offset = "0x1C10160", Length = "0x408")]
	public unsafe static void SetJoinInfo(string joinInfo, bool onLoggingOut = false)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v150 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v121 @ X8_v8+8]
		object message;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v121 @ X8_v8+8]
			if (((EpicAccountId)0).IsValid())
			{
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v258 @ X0_v22+98]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v122 @ X8_v13+38]
				PresenceInterface presenceInterface = ((PlatformInterface)0).GetPresenceInterface();
				EOSManager.EOSSingleton instance3 = EOSManager.Instance;
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v276 @ X0_v29+98]
				object obj7 = 0;
				// not recovered: Method not found @1833880
				CreatePresenceModificationOptions options = default;
				object format;
				if (presenceInterface.CreatePresenceModification(ref options, out var outPresenceModificationHandle) != Result.Success)
				{
					if (onLoggingOut)
					{
						// not recovered: Unmanaged memory load: [3CE34A8]
						object obj8 = 0;
						message = obj8;
						goto IL_02c8;
					}
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj9 = 0;
					// not recovered: Method not found @1833988
					// not recovered: Unmanaged memory load: [3CE3490]
					format = 0;
				}
				else
				{
					bool flag = string.IsNullOrEmpty(joinInfo);
					bool flag2 = !flag;
					object obj10 = !flag2;
					PresenceModificationSetJoinInfoOptions presenceModificationSetJoinInfoOptions = (PresenceModificationSetJoinInfoOptions)0;
					if (obj10 == null)
					{
						Utf8String utf8String = joinInfo;
						presenceModificationSetJoinInfoOptions = (PresenceModificationSetJoinInfoOptions)utf8String;
					}
					// not recovered: Method not found @1833880
					PresenceModificationSetJoinInfoOptions options2 = default;
					if (outPresenceModificationHandle.SetJoinInfo(ref options2) == Result.Success)
					{
						// not recovered: Method not found @1833880
						SetPresenceOptions options3 = default;
						object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options3, 8));
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE1878]
						object obj12 = 0;
						object obj13 = default;
						SetPresenceCompleteCallback completionDelegate = new SetPresenceCompleteCallback(null, (IntPtr)obj13);
						// not recovered: Unmanaged memory load: [3CE3488]
						obj13 = 0;
						presenceInterface.SetPresence(ref options3, null, completionDelegate);
						outPresenceModificationHandle.Release();
						return;
					}
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj14 = 0;
					// not recovered: Method not found @1833988
					// not recovered: Unmanaged memory load: [3CE34B0]
					format = 0;
				}
				// not recovered: Unmanaged memory load: [3CE3330]
				object arg = 0;
				// not recovered: Unmanaged memory load: [3CE3498]
				object arg2 = 0;
				object arg3 = default;
				string text = string.Format((string)format, arg, arg2, arg3);
				message = text;
				goto IL_02c8;
			}
		}
		// not recovered: Unmanaged memory load: [3CE34A0]
		object message2 = 0;
		Debug.LogError(message2);
		return;
		IL_02c8:
		Debug.LogError(message);
	}

	[Token(Token = "0x60001BD")]
	[Address(RVA = "0x1C14568", Offset = "0x1C10568", Length = "0xF8")]
	private static void OnSetPresenceCompleteCallback(ref SetPresenceCallbackInfo data)
	{
		if (data.ResultCode__BackingField.IsOperationComplete() && data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE34C0]
			object format = 0;
			// not recovered: Unmanaged memory load: [3CE3330]
			object arg = 0;
			// not recovered: Unmanaged memory load: [3CE34B8]
			object arg2 = 0;
			object arg3 = default;
			string message = string.Format((string)format, arg, arg2, arg3);
			Debug.LogError(message);
		}
	}

	[Token(Token = "0x60001BE")]
	[Address(RVA = "0x1C14660", Offset = "0x1C10660", Length = "0xC48")]
	public unsafe bool CreateSession(Session session, SessionsManagerCreateSessionCallback createSessionCallback = null, bool presence = false)
	{
		Result result;
		SessionModification outSessionModificationHandle;
		Result result4;
		object format2;
		List<System.__Canon>.Enumerator enumerator7 = default;
		object message3;
		List<System.__Canon>.Enumerator enumerator;
		NullReferenceException ex5;
		string name;
		object obj14;
		bool flag9;
		object obj17;
		System.__Canon _Canon;
		SessionsManagerCreateSessionCallback sessionsManagerCreateSessionCallback;
		object obj31;
		SessionModificationAddAttributeOptions sessionModificationAddAttributeOptions;
		nint num;
		if (session != null)
		{
			if (!string.IsNullOrEmpty(session.Name))
			{
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				bool flag = instance == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				sessionsManagerCreateSessionCallback = createSessionCallback;
				_Canon = null;
				if (!flag)
				{
					// not recovered: Unmanaged memory load: [3CD8890]
					object obj = 0;
					object obj2 = obj;
					// not recovered: Unmanaged memory load: [v948 @ X0_v32+98]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [v650 @ X8_v23+38]
					bool flag2 = (nint)0 == 0;
					enumerator = (List<System.__Canon>.Enumerator)0;
					sessionsManagerCreateSessionCallback = createSessionCallback;
					_Canon = null;
					if (!flag2)
					{
						// not recovered: Unmanaged memory load: [v650 @ X8_v23+38]
						SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
						if (sessionsInterface == null)
						{
							// not recovered: Unmanaged memory load: [3CE34F8]
							object message = 0;
							Debug.LogError(message);
							if (createSessionCallback == null)
							{
								goto IL_1200;
							}
							// not recovered: Method not found @1833880
							name = session.Name;
							result = Result.InvalidState;
							goto IL_122b;
						}
						object obj4 = session + 32;
						bool flag3 = string.IsNullOrEmpty((string)obj4);
						bool flag4 = !flag3;
						object obj5 = !flag4;
						object obj6 = ~obj5;
						object obj7;
						if (obj6 == null)
						{
							// not recovered: Unmanaged memory load: [3CE3530]
							obj7 = 0;
						}
						else
						{
							obj7 = obj4;
						}
						Utf8String utf8String = (string)obj7;
						List<System.__Canon>.Enumerator enumerator2 = default;
						object obj8 = (nint)(&enumerator2) | (nint)8;
						// not recovered: Method not found @1833880
						Utf8String utf8String2 = session.Name;
						// not recovered: Method not found @1833880
						EOSManager.EOSSingleton instance2 = EOSManager.Instance;
						bool flag5 = instance2 == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						sessionsManagerCreateSessionCallback = null;
						_Canon = (System.__Canon)(object)utf8String2;
						if (!flag5)
						{
							object obj9 = obj;
							// not recovered: Unmanaged memory load: [v1153 @ X0_v52+98]
							object obj10 = 0;
							// not recovered: Unmanaged memory load: [v1155 @ X8_v32+10]
							_Canon = (System.__Canon)0;
							CreateSessionModificationOptions options = default;
							object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 24));
							// not recovered: Method not found @1833880
							bool flag6 = (object)sessionsInterface == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							sessionsManagerCreateSessionCallback = null;
							if (!flag6)
							{
								Result result2 = sessionsInterface.CreateSessionModification(ref options, out outSessionModificationHandle);
								if (result2 != Result.Success)
								{
									// not recovered: Unmanaged memory load: [3CD87B0]
									object obj12 = 0;
									// not recovered: Method not found @1833988
									// not recovered: Unmanaged memory load: [3CE3510]
									object format = 0;
									// not recovered: Unmanaged memory load: [3CE3330]
									object arg = 0;
									// not recovered: Unmanaged memory load: [3CE3518]
									object obj13 = 0;
									obj14 = obj13;
									object obj15 = default;
									string message2 = string.Format((string)format, arg, obj13, obj15);
									Debug.LogError(message2);
									bool flag7 = createSessionCallback == null;
									object obj16 = !flag7;
									num = unchecked((nint)null);
									obj17 = obj15;
									enumerator = (List<System.__Canon>.Enumerator)0;
									Result result3 = result2;
									result4 = result2;
									if (obj16 != null)
									{
										goto IL_07ad;
									}
									goto IL_1200;
								}
								bool flag8 = (object)outSessionModificationHandle == null;
								flag9 = false;
								enumerator = (List<System.__Canon>.Enumerator)0;
								sessionsManagerCreateSessionCallback = (SessionsManagerCreateSessionCallback)(&outSessionModificationHandle);
								_Canon = (System.__Canon)(&options);
								if (!flag8)
								{
									SessionModificationSetPermissionLevelOptions options2 = default;
									Result result5 = outSessionModificationHandle.SetPermissionLevel(ref options2);
									if (result5 != Result.Success)
									{
										// not recovered: Unmanaged memory load: [3CD87B0]
										object obj18 = 0;
										// not recovered: Method not found @1833988
										// not recovered: Unmanaged memory load: [3CE3528]
										format2 = 0;
										enumerator = (List<System.__Canon>.Enumerator)0;
										Result result3 = result5;
										result4 = result5;
										goto IL_1253;
									}
									bool flag10 = (object)outSessionModificationHandle == null;
									flag9 = false;
									enumerator = (List<System.__Canon>.Enumerator)0;
									sessionsManagerCreateSessionCallback = null;
									_Canon = (System.__Canon)(&options2);
									if (!flag10)
									{
										SessionModificationSetJoinInProgressAllowedOptions options3 = default;
										Result result6 = outSessionModificationHandle.SetJoinInProgressAllowed(ref options3);
										if (result6 != Result.Success)
										{
											// not recovered: Unmanaged memory load: [3CD87B0]
											object obj19 = 0;
											// not recovered: Method not found @1833988
											// not recovered: Unmanaged memory load: [3CE3538]
											format2 = 0;
											enumerator = (List<System.__Canon>.Enumerator)0;
											Result result3 = result6;
											result4 = result6;
											goto IL_1253;
										}
										bool flag11 = (object)outSessionModificationHandle == null;
										flag9 = false;
										enumerator = (List<System.__Canon>.Enumerator)0;
										sessionsManagerCreateSessionCallback = null;
										_Canon = (System.__Canon)(&options3);
										if (!flag11)
										{
											SessionModificationSetInvitesAllowedOptions options4 = default;
											Result result7 = outSessionModificationHandle.SetInvitesAllowed(ref options4);
											if (result7 != Result.Success)
											{
												// not recovered: Unmanaged memory load: [3CD87B0]
												object obj20 = 0;
												// not recovered: Method not found @1833988
												// not recovered: Unmanaged memory load: [3CE3520]
												format2 = 0;
												enumerator = (List<System.__Canon>.Enumerator)0;
												Result result3 = result7;
												result4 = result7;
												goto IL_1253;
											}
											// not recovered: Unmanaged memory load: [3CD9990]
											object obj21 = 0;
											List<System.__Canon>.Enumerator enumerator3 = default;
											bool? flag12 = (bool?)(object)(&enumerator3);
											Utf8String utf8String3 = (string)obj21;
											// not recovered: Method not found @1833880
											bool flag13 = string.IsNullOrEmpty((string)obj4);
											bool flag14 = !flag13;
											object obj22 = !flag14;
											object obj23 = ~obj22;
											object obj24;
											if (obj23 == null)
											{
												// not recovered: Unmanaged memory load: [3CE3530]
												obj24 = 0;
											}
											else
											{
												obj24 = obj4;
											}
											Utf8String asUtf = (string)obj24;
											AttributeDataValue attributeDataValue = default;
											attributeDataValue.AsUtf8 = asUtf;
											object obj25 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref enumerator3, 48));
											_ = 0;
											_ = 0;
											// not recovered: Method not found @1833880
											object obj26 = default;
											AttributeData? attributeData = (AttributeData)(&obj26);
											// not recovered: Method not found @3AE3D60
											SessionModificationAddAttributeOptions options5 = default;
											object obj27 = (nint)(&options5) | (nint)8;
											// not recovered: Method not found @1833880
											bool flag15 = (object)outSessionModificationHandle == null;
											sessionModificationAddAttributeOptions = (SessionModificationAddAttributeOptions)0;
											List<System.__Canon>.Enumerator enumerator4 = (List<System.__Canon>.Enumerator)0;
											List<System.__Canon>.Enumerator enumerator5 = (List<System.__Canon>.Enumerator)0;
											flag9 = false;
											enumerator = (List<System.__Canon>.Enumerator)0;
											sessionsManagerCreateSessionCallback = (SessionsManagerCreateSessionCallback)72;
											_Canon = null;
											if (!flag15)
											{
												Result result8 = outSessionModificationHandle.AddAttribute(ref options5);
												if (result8 != Result.Success)
												{
													// not recovered: Unmanaged memory load: [3CD87B0]
													object obj28 = 0;
													// not recovered: Method not found @1833988
													// not recovered: Unmanaged memory load: [3CE3508]
													format2 = 0;
													sessionModificationAddAttributeOptions = (SessionModificationAddAttributeOptions)0;
													enumerator4 = (List<System.__Canon>.Enumerator)0;
													enumerator5 = (List<System.__Canon>.Enumerator)0;
													enumerator = (List<System.__Canon>.Enumerator)0;
													Result result3 = result8;
													result4 = result8;
													goto IL_1253;
												}
												bool flag16 = session.Attributes == null;
												sessionModificationAddAttributeOptions = (SessionModificationAddAttributeOptions)0;
												enumerator4 = (List<System.__Canon>.Enumerator)0;
												enumerator5 = (List<System.__Canon>.Enumerator)0;
												flag9 = false;
												enumerator = (List<System.__Canon>.Enumerator)0;
												sessionsManagerCreateSessionCallback = null;
												_Canon = (System.__Canon)(&options5);
												if (!flag16)
												{
													object obj29 = (nint)(&enumerator3) | (nint)8;
													List<System.__Canon>.Enumerator enumerator6 = ((List<System.__Canon>)(object)session.Attributes).GetEnumerator();
													SessionModificationAddAttributeOptions sessionModificationAddAttributeOptions2 = (SessionModificationAddAttributeOptions)0;
													SessionModificationAddAttributeOptions sessionModificationAddAttributeOptions3 = (SessionModificationAddAttributeOptions)0;
													SessionModificationAddAttributeOptions sessionModificationAddAttributeOptions4 = (SessionModificationAddAttributeOptions)0;
													enumerator4 = (List<System.__Canon>.Enumerator)0;
													enumerator5 = (List<System.__Canon>.Enumerator)0;
													object obj30 = (object)(&enumerator7);
													List<System.__Canon>.Enumerator enumerator8 = default;
													enumerator = enumerator8;
													sessionsManagerCreateSessionCallback = null;
													bool? flag17 = (bool?)(object)(&enumerator3);
													bool flag18 = enumerator7.MoveNext();
													bool flag19 = !flag18;
													_Canon = null;
													if (!flag19)
													{
														SessionModificationAddAttributeOptions sessionModificationAddAttributeOptions5 = (SessionModificationAddAttributeOptions)0;
														NullReferenceException ex = new NullReferenceException();
														_Canon = null;
														NullReferenceException ex2 = new NullReferenceException();
														NullReferenceException ex3 = new NullReferenceException();
														NullReferenceException ex4 = new NullReferenceException();
														if ((nint)_Canon == 2)
														{
															// not recovered: Method not found @3AE3D70
															// not recovered: Method not found @3AE3D80
														}
														else
														{
															bool flag20 = (nint)_Canon != 1;
															obj31 = (object)(&enumerator7);
															sessionModificationAddAttributeOptions = (SessionModificationAddAttributeOptions)0;
															flag9 = false;
															ex5 = ex4;
															if (flag20)
															{
																goto IL_132e;
															}
															// not recovered: Method not found @3AE3D70
															// not recovered: Method not found @3AE3D80
														}
													}
													// not recovered: Method not found @15D4A5C
													// not recovered: Method not found @1833880
													// not recovered: Unmanaged memory load: [3CE34F0]
													object obj32 = 0;
													object obj33 = default;
													OnUpdateSessionCallback onUpdateSessionCallback = new OnUpdateSessionCallback(this, (IntPtr)obj33);
													// not recovered: Unmanaged memory load: [3CE34E8]
													obj33 = 0;
													UpdateSessionOptions options6 = default;
													sessionsInterface.UpdateSession(ref options6, createSessionCallback, onUpdateSessionCallback);
													bool flag21 = (object)outSessionModificationHandle == null;
													obj31 = (object)(&enumerator7);
													sessionModificationAddAttributeOptions = (SessionModificationAddAttributeOptions)0;
													num = unchecked((nint)null);
													flag9 = (byte)(int)onUpdateSessionCallback != 0;
													sessionsManagerCreateSessionCallback = createSessionCallback;
													_Canon = (System.__Canon)(&options6);
													if (!flag21)
													{
														outSessionModificationHandle.Release();
														bool flag22 = CurrentSessions == null;
														obj31 = (object)(&enumerator7);
														sessionModificationAddAttributeOptions = (SessionModificationAddAttributeOptions)0;
														num = unchecked((nint)null);
														flag9 = (byte)(int)onUpdateSessionCallback != 0;
														sessionsManagerCreateSessionCallback = createSessionCallback;
														_Canon = null;
														if (!flag22)
														{
															// not recovered: Unmanaged memory load: [3CE34D0]
															object obj34 = 0;
															_Canon = (System.__Canon)(object)session.Name;
															sessionsManagerCreateSessionCallback = (SessionsManagerCreateSessionCallback)obj34;
															if (((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).ContainsKey((System.__Canon)(object)session.Name))
															{
																bool flag23 = CurrentSessions == null;
																obj31 = (object)(&enumerator7);
																sessionModificationAddAttributeOptions = (SessionModificationAddAttributeOptions)0;
																num = unchecked((nint)null);
																flag9 = (byte)(int)onUpdateSessionCallback != 0;
																if (!flag23)
																{
																	// not recovered: Unmanaged memory load: [3CE34E0]
																	object obj35 = 0;
																	_Canon = (System.__Canon)(object)session.Name;
																	flag9 = (byte)(int)obj35 != 0;
																	((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions)[(System.__Canon)(object)session.Name] = (System.__Canon)(object)session;
																	sessionsManagerCreateSessionCallback = (SessionsManagerCreateSessionCallback)(object)session;
																	goto IL_10e4;
																}
															}
															else
															{
																bool flag24 = CurrentSessions == null;
																obj31 = (object)(&enumerator7);
																sessionModificationAddAttributeOptions = (SessionModificationAddAttributeOptions)0;
																num = unchecked((nint)null);
																flag9 = (byte)(int)onUpdateSessionCallback != 0;
																if (!flag24)
																{
																	// not recovered: Unmanaged memory load: [3CE34C8]
																	object obj36 = 0;
																	_Canon = (System.__Canon)(object)session.Name;
																	flag9 = (byte)(int)obj36 != 0;
																	((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).Add((System.__Canon)(object)session.Name, (System.__Canon)(object)session);
																	sessionsManagerCreateSessionCallback = (SessionsManagerCreateSessionCallback)(object)session;
																	goto IL_10e4;
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
				goto IL_119d;
			}
			// not recovered: Unmanaged memory load: [3CE3500]
			message3 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3548]
			message3 = 0;
		}
		Debug.LogError(message3);
		if (createSessionCallback == null)
		{
			goto IL_1200;
		}
		// not recovered: Method not found @1833880
		name = null;
		result = Result.InvalidParameters;
		goto IL_122b;
		IL_1200:
		return false;
		IL_122b:
		enumerator = (List<System.__Canon>.Enumerator)0;
		Result result9 = result;
		goto IL_12e1;
		IL_132e:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result10 = default;
		return result10;
		IL_119d:
		NullReferenceException ex6 = new NullReferenceException();
		ex5 = ex6;
		goto IL_132e;
		IL_12e1:
		// not recovered: Indirect call: createSessionCallback.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
		goto IL_1200;
		IL_07ad:
		// not recovered: Method not found @1833880
		result9 = result4;
		name = session.Name;
		goto IL_12e1;
		IL_1253:
		// not recovered: Unmanaged memory load: [3CE3330]
		object arg2 = 0;
		// not recovered: Unmanaged memory load: [3CE3518]
		object obj37 = 0;
		obj14 = obj37;
		object obj38 = default;
		string message4 = string.Format((string)format2, arg2, obj37, obj38);
		Debug.LogError(message4);
		bool flag25 = (object)outSessionModificationHandle == null;
		num = unchecked((nint)null);
		flag9 = (byte)(int)obj38 != 0;
		sessionsManagerCreateSessionCallback = (SessionsManagerCreateSessionCallback)obj37;
		_Canon = null;
		if (flag25)
		{
			goto IL_119d;
		}
		outSessionModificationHandle.Release();
		bool flag26 = createSessionCallback == null;
		num = unchecked((nint)null);
		obj17 = obj38;
		if (!flag26)
		{
			goto IL_07ad;
		}
		goto IL_1200;
		IL_10e4:
		bool flag27 = CurrentSessions == null;
		obj31 = (object)(&enumerator7);
		sessionModificationAddAttributeOptions = (SessionModificationAddAttributeOptions)0;
		num = unchecked((nint)null);
		if (!flag27)
		{
			// not recovered: Unmanaged memory load: [3CE34D8]
			object obj39 = 0;
			_Canon = (System.__Canon)(object)session.Name;
			sessionsManagerCreateSessionCallback = (SessionsManagerCreateSessionCallback)obj39;
			System.__Canon _Canon2 = ((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions)[(System.__Canon)(object)session.Name];
			bool flag28 = _Canon2 == null;
			obj31 = (object)(&enumerator7);
			sessionModificationAddAttributeOptions = (SessionModificationAddAttributeOptions)0;
			num = unchecked((nint)null);
			if (!flag28)
			{
				_ = 1;
				return true;
			}
		}
		goto IL_119d;
	}

	[Token(Token = "0x60001BF")]
	[Address(RVA = "0x1C152A8", Offset = "0x1C112A8", Length = "0x318")]
	private void OnUpdateSessionCompleteCallback_ForCreate(ref UpdateSessionCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		object obj3;
		object message;
		Utf8String utf8String;
		bool removeSessionOnFailure;
		if (data.ResultCode__BackingField != Result.Success)
		{
			if (data.ClientData__BackingField != null)
			{
				// not recovered: Unmanaged memory load: [3CE3550]
				object obj2 = 0;
				obj3 = ((obj != obj2) ? null : data.ClientData__BackingField);
			}
			else
			{
				obj3 = null;
			}
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj4 = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE34C0]
			object format = 0;
			// not recovered: Unmanaged memory load: [3CE3330]
			object arg = 0;
			// not recovered: Unmanaged memory load: [3CE3558]
			object arg2 = 0;
			object arg3 = default;
			string text = string.Format((string)format, arg, arg2, arg3);
			message = text;
		}
		else
		{
			if (data.ClientData__BackingField != null)
			{
				// not recovered: Unmanaged memory load: [3CE3550]
				object obj5 = 0;
				obj3 = ((obj != obj5) ? null : data.ClientData__BackingField);
			}
			else
			{
				obj3 = null;
			}
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v334 @ X0_v28+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v336 @ X8_v18+10]
			if ((Handle)0 != null)
			{
				string sessionName = data.SessionName__BackingField;
				// not recovered: Unmanaged memory load: [v336 @ X8_v18+10]
				RegisterPlayer(sessionName, (ProductUserId)0);
				utf8String = data.SessionName__BackingField;
				removeSessionOnFailure = false;
				goto IL_027e;
			}
			// not recovered: Unmanaged memory load: [3CE3560]
			object obj9 = 0;
			message = obj9;
		}
		Debug.LogError(message);
		utf8String = data.SessionName__BackingField;
		removeSessionOnFailure = true;
		goto IL_027e;
		IL_027e:
		bool success = data.ResultCode__BackingField == Result.Success;
		string sessionName2 = utf8String;
		string sessionId = data.SessionId__BackingField;
		OnSessionUpdateFinished(success, sessionName2, sessionId, removeSessionOnFailure);
		if (obj3 != null)
		{
			string text2 = data.SessionName__BackingField;
			// not recovered: Method not found @1833880
			// not recovered: Indirect call: [v79 @ X24_v3 (System.Object)+18] (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x60001C0")]
	[Address(RVA = "0x1C158C8", Offset = "0x1C118C8", Length = "0x8")]
	public SessionSearch GetCurrentSearch()
	{
		return CurrentSearch;
	}

	[Token(Token = "0x60001C1")]
	[Address(RVA = "0x1C158D0", Offset = "0x1C118D0", Length = "0x8")]
	public Dictionary<string, Session> GetCurrentSessions()
	{
		return CurrentSessions;
	}

	[Token(Token = "0x60001C2")]
	[Address(RVA = "0x1C158D8", Offset = "0x1C118D8", Length = "0x144")]
	public unsafe bool HasActiveLocalSessions()
	{
		bool flag = CurrentSessions == null;
		object obj = 66658304;
		object obj2;
		object obj3 = default;
		object obj4 = default;
		bool flag4 = default;
		NullReferenceException ex = default;
		bool flag5;
		NullReferenceException ex2;
		nint num = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CE3588]
			obj = 0;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = ((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).GetEnumerator();
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
			bool flag2 = enumerator2.MoveNext();
			bool flag3 = !flag2;
			obj2 = obj3;
			if (flag3)
			{
				// not recovered: Method not found @27AFA94
				obj4 = 0;
				flag4 = false;
				ex = (NullReferenceException)(&enumerator2);
				num = unchecked((nint)null);
				ex2 = (NullReferenceException)(&enumerator2);
				flag5 = flag2;
				goto IL_00a9;
			}
			NullReferenceException ex3 = new NullReferenceException();
			obj4 = 0;
			flag4 = false;
			ex = (NullReferenceException)(&enumerator2);
			num = unchecked((nint)null);
		}
		ex2 = new NullReferenceException();
		goto IL_0119;
		IL_0119:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex4;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj4 = 1;
			flag5 = flag4;
		}
		else
		{
			bool flag6 = num != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag6)
			{
				goto IL_027f;
			}
			// not recovered: Method not found @3AE3D70
			object obj5 = default;
			flag5 = (byte)(int)obj5 != 0;
			// not recovered: Method not found @3AE3D80
			flag4 = (byte)(int)obj5 != 0;
		}
		// not recovered: Method not found @27AFA94
		bool flag7 = !flag5;
		obj2 = obj3;
		num = unchecked((nint)null);
		ex2 = ex;
		if (flag7)
		{
			goto IL_00a9;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex4 = ex6;
		goto IL_027f;
		IL_027f:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_00a9:
		bool flag8 = obj4 == null;
		object obj6 = !flag8;
		obj3 = obj2;
		if (obj6 == null)
		{
			return flag5;
		}
		goto IL_0119;
	}

	[Token(Token = "0x60001C3")]
	[Address(RVA = "0x1C15A1C", Offset = "0x1C11A1C", Length = "0x274")]
	public bool HasPresenceSession()
	{
		if (~(userLoggedIn ? 1u : 0u) == 0)
		{
			object obj = this + 32;
			System.__Canon _Canon = (System.__Canon)obj;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [v52 @ X1_v4 (System.__Canon)+10]
				if ((nint)0 >= (nint)1)
				{
					if (CurrentSessions == null)
					{
						goto IL_034e;
					}
					// not recovered: Unmanaged memory load: [3CE34D0]
					object obj2 = 0;
					if (((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).ContainsKey((System.__Canon)obj))
					{
						goto IL_00b9;
					}
					// not recovered: Unmanaged memory load: [3CE0FF0]
					object obj3 = 0;
					object obj4 = obj3;
					// not recovered: Unmanaged memory load: [v297 @ X8_v34+98]
					object obj5 = 0;
					obj = obj5;
					// not recovered: Method not found @1833880
				}
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				if (instance != null)
				{
					// not recovered: Unmanaged memory load: [3CD8890]
					object obj6 = 0;
					object obj7 = obj6;
					// not recovered: Unmanaged memory load: [v117 @ X0_v16+98]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v132 @ X8_v19+10]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v132 @ X8_v19+10]
						if (!((ProductUserId)0).IsValid())
						{
							goto IL_02e0;
						}
						// not recovered: Method not found @1833880
						EOSManager.EOSSingleton instance2 = EOSManager.Instance;
						if (instance2 != null)
						{
							object obj9 = obj6;
							// not recovered: Unmanaged memory load: [v334 @ X0_v25+98]
							object obj10 = 0;
							// not recovered: Unmanaged memory load: [v133 @ X8_v23+38]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v133 @ X8_v23+38]
								SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
								if ((object)sessionsInterface != null)
								{
									CopySessionHandleForPresenceOptions options = default;
									Result result = sessionsInterface.CopySessionHandleForPresence(ref options, out var outSessionHandle);
									bool flag = result == Result.Success;
									object obj11 = !flag;
									if (obj11 == null)
									{
										bool flag2 = outSessionHandle == null;
										bool flag3 = !flag2;
										object obj12 = !flag3;
										if (obj12 == null)
										{
											if ((object)outSessionHandle == null)
											{
												goto IL_034e;
											}
											SessionDetailsCopyInfoOptions options2 = default;
											if (outSessionHandle.CopyInfo(ref options2, out var outSessionInfo) == Result.Success)
											{
												Utf8String utf8String2 = default;
												Utf8String utf8String = (((SessionDetailsInfo)outSessionInfo != (SessionDetailsInfo)(object)0) ? utf8String2 : null);
												string text = utf8String;
												obj = text;
												// not recovered: Method not found @1833880
												goto IL_00b9;
											}
										}
									}
									goto IL_02e0;
								}
							}
						}
					}
				}
			}
			goto IL_034e;
		}
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj13 = 0;
		object obj14 = obj13;
		// not recovered: Unmanaged memory load: [v56 @ X8_v8+98]
		object obj15 = 0;
		object obj16 = this + 32;
		obj16 = obj15;
		// not recovered: Method not found @1833880
		goto IL_02e0;
		IL_02e0:
		return false;
		IL_00b9:
		return true;
		IL_034e:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60001C4")]
	[Address(RVA = "0x1C15C90", Offset = "0x1C11C90", Length = "0x4C")]
	public bool IsPresenceSession(string id)
	{
		if (HasPresenceSession())
		{
			if (id != null)
			{
				return id.Equals(KnownPresenceSessionId, StringComparison.OrdinalIgnoreCase);
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x60001C5")]
	[Address(RVA = "0x1C15CDC", Offset = "0x1C11CDC", Length = "0x68")]
	public bool TryGetSession(string name, out Session session)
	{
		if (CurrentSessions != null)
		{
			return ((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).TryGetValue((System.__Canon)(object)name, out System.Runtime.CompilerServices.Unsafe.As<Session, System.__Canon>(ref session));
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60001C6")]
	[Address(RVA = "0x1C15D44", Offset = "0x1C11D44", Length = "0x1BC")]
	public unsafe bool TryGetSessionById(string id, out Session session)
	{
		bool flag = CurrentSessions == null;
		ref Session reference = ref session;
		object obj2 = default;
		object obj = obj2;
		string text = id;
		object obj4;
		object obj5 = default;
		NullReferenceException ex3 = default;
		bool result;
		ref Session reference2;
		NullReferenceException ex4;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CE3590]
			object obj3 = 0;
			text = (string)obj3;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).Values;
			bool flag2 = values == null;
			reference = ref session;
			obj = obj2;
			if (!flag2)
			{
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = values.GetEnumerator();
				reference = ref session;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = default;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
				while (true)
				{
					bool flag3 = enumerator2.MoveNext();
					Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4;
					if (flag3)
					{
						if (obj2 != null)
						{
							// not recovered: Unmanaged memory load: [v50 @ stack_-58+18]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v50 @ stack_-58+18]
								bool flag4 = ((string)0).Equals(id);
								bool flag5 = !flag4;
								reference = ref *(Session*)null;
								if (flag5)
								{
									continue;
								}
								reference2 = ref *(Session*)obj2;
								// not recovered: Method not found @1833880
								reference = ref *(Session*)null;
								obj4 = 4;
								goto IL_0390;
							}
						}
						else
						{
							NullReferenceException ex = new NullReferenceException();
						}
						NullReferenceException ex2 = new NullReferenceException();
						obj = 0;
						enumerator2 = enumerator3;
						obj5 = 0;
						enumerator4 = enumerator3;
						ex3 = (NullReferenceException)(&enumerator2);
						text = null;
						break;
					}
					obj4 = 5;
					goto IL_0390;
					IL_0390:
					// not recovered: Method not found @27B0764
					obj = 0;
					enumerator2 = enumerator3;
					obj5 = 0;
					enumerator4 = enumerator3;
					ex3 = (NullReferenceException)(&enumerator2);
					text = null;
					ex4 = (NullReferenceException)(&enumerator2);
					result = flag3;
					goto IL_0125;
				}
			}
		}
		ex4 = new NullReferenceException();
		goto IL_020d;
		IL_0125:
		bool flag6 = obj == null;
		object obj6 = !flag6;
		if (obj6 != null)
		{
			goto IL_020d;
		}
		if ((nint)obj4 != 5)
		{
			bool flag7 = obj4 == null;
			object obj7 = !flag7;
			if (obj7 != null)
			{
				goto IL_03df;
			}
		}
		reference2 = ref *(Session*)null;
		// not recovered: Method not found @1833880
		result = false;
		goto IL_03df;
		IL_03df:
		return result;
		IL_03e4:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_020d:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex5;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj4 = obj5;
		}
		else
		{
			bool flag8 = (nint)text != 1;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag8)
			{
				goto IL_03e4;
			}
			// not recovered: Method not found @3AE3D70
			object obj8 = default;
			obj4 = obj8;
			// not recovered: Method not found @3AE3D80
			obj5 = obj8;
		}
		// not recovered: Method not found @27B0764
		bool flag9 = obj4 == null;
		object obj9 = !flag9;
		if (obj9 == null)
		{
			text = null;
			ex4 = ex3;
			result = false;
			goto IL_0125;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		text = null;
		ex5 = ex7;
		goto IL_03e4;
	}

	[Token(Token = "0x60001C7")]
	[Address(RVA = "0x1C15F00", Offset = "0x1C11F00", Length = "0x64")]
	public unsafe bool TryGetPresenceSession(out Session foundSession)
	{
		ref Session reference = ref *(Session*)null;
		// not recovered: Method not found @1833880
		if (!HasPresenceSession() || string.IsNullOrEmpty(KnownPresenceSessionId))
		{
			return false;
		}
		return TryGetSessionById(KnownPresenceSessionId, out foundSession);
	}

	[Token(Token = "0x60001C8")]
	[Address(RVA = "0x1C15F64", Offset = "0x1C11F64", Length = "0x774")]
	public unsafe void Search(List<SessionAttribute> attributes, string bucketId = "SessionSample:Region")
	{
		bool flag = CurrentSearch == null;
		SessionSearchFindOptions sessionSearchFindOptions = (SessionSearchFindOptions)0;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		SessionSearchSetParameterOptions options = (SessionSearchSetParameterOptions)0;
		AttributeDataValue attributeDataValue = (AttributeDataValue)0;
		SessionSearchSetParameterOptions sessionSearchSetParameterOptions = (SessionSearchSetParameterOptions)0;
		SessionSearchSetParameterOptions sessionSearchSetParameterOptions2 = (SessionSearchSetParameterOptions)0;
		Epic.OnlineServices.Sessions.SessionSearch outSessionSearchHandle = null;
		string text = bucketId;
		List<SessionAttribute> list = attributes;
		object obj = 66658304;
		object arg;
		object arg2;
		string format;
		object obj15 = default;
		object obj16 = default;
		NullReferenceException ex = default;
		object obj17;
		NullReferenceException ex2;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			obj = 0;
			CurrentSearch.Release();
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag2 = instance == null;
			sessionSearchFindOptions = (SessionSearchFindOptions)0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			options = (SessionSearchSetParameterOptions)0;
			attributeDataValue = (AttributeDataValue)0;
			sessionSearchSetParameterOptions = (SessionSearchSetParameterOptions)0;
			sessionSearchSetParameterOptions2 = (SessionSearchSetParameterOptions)0;
			outSessionSearchHandle = null;
			text = bucketId;
			list = attributes;
			CreateSessionSearchOptions options2 = (CreateSessionSearchOptions)10;
			CreateSessionSearchOptions createSessionSearchOptions = (CreateSessionSearchOptions)10;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v659 @ X0_v50+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v309 @ X8_v26+38]
				bool flag3 = (nint)0 == 0;
				sessionSearchFindOptions = (SessionSearchFindOptions)0;
				enumerator = (List<System.__Canon>.Enumerator)0;
				options = (SessionSearchSetParameterOptions)0;
				attributeDataValue = (AttributeDataValue)0;
				sessionSearchSetParameterOptions = (SessionSearchSetParameterOptions)0;
				sessionSearchSetParameterOptions2 = (SessionSearchSetParameterOptions)0;
				outSessionSearchHandle = null;
				text = bucketId;
				list = attributes;
				options2 = (CreateSessionSearchOptions)10;
				createSessionSearchOptions = (CreateSessionSearchOptions)10;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [v309 @ X8_v26+38]
					SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
					bool flag4 = (object)sessionsInterface == null;
					sessionSearchFindOptions = (SessionSearchFindOptions)0;
					enumerator = (List<System.__Canon>.Enumerator)0;
					options = (SessionSearchSetParameterOptions)0;
					attributeDataValue = (AttributeDataValue)0;
					sessionSearchSetParameterOptions = (SessionSearchSetParameterOptions)0;
					sessionSearchSetParameterOptions2 = (SessionSearchSetParameterOptions)0;
					outSessionSearchHandle = null;
					text = bucketId;
					list = null;
					options2 = (CreateSessionSearchOptions)10;
					createSessionSearchOptions = (CreateSessionSearchOptions)10;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [3CD87B0]
						object obj4 = 0;
						// not recovered: Unmanaged memory load: [3CE3330]
						arg = 0;
						// not recovered: Unmanaged memory load: [3CE35C0]
						arg2 = 0;
						if (sessionsInterface.CreateSessionSearch(ref options2, out outSessionSearchHandle) != Result.Success)
						{
							// not recovered: Unmanaged memory load: [3CE35B0]
							object obj5 = 0;
							// not recovered: Method not found @1833988
							format = (string)obj5;
							goto IL_0d0a;
						}
						bool flag5 = CurrentSearch == null;
						sessionSearchFindOptions = (SessionSearchFindOptions)0;
						enumerator = (List<System.__Canon>.Enumerator)0;
						options = (SessionSearchSetParameterOptions)0;
						attributeDataValue = (AttributeDataValue)0;
						sessionSearchSetParameterOptions = (SessionSearchSetParameterOptions)0;
						sessionSearchSetParameterOptions2 = (SessionSearchSetParameterOptions)0;
						nint num = unchecked((nint)null);
						text = (string)(&outSessionSearchHandle);
						list = (List<SessionAttribute>)(&options2);
						options2 = (CreateSessionSearchOptions)10;
						createSessionSearchOptions = (CreateSessionSearchOptions)10;
						if (!flag5)
						{
							object obj6 = (object)(&sessionSearchSetParameterOptions);
							CurrentSearch.SetNewSearch(null);
							// not recovered: Unmanaged memory load: [3CD9990]
							object obj7 = 0;
							Utf8String utf8String = (string)obj7;
							// not recovered: Method not found @1833880
							bool flag6 = string.IsNullOrEmpty(bucketId);
							bool flag7 = !flag6;
							// not recovered: Unmanaged memory load: [3CE3530]
							object obj8 = 0;
							object obj9 = !flag7;
							object obj10 = ~obj9;
							string text2 = (string)((obj10 != null) ? bucketId : obj8);
							Utf8String asUtf = text2;
							attributeDataValue.AsUtf8 = asUtf;
							object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sessionSearchSetParameterOptions, 48));
							_ = 0;
							_ = 0;
							// not recovered: Method not found @1833880
							SessionSearchSetParameterOptions sessionSearchSetParameterOptions3 = default;
							AttributeData? attributeData = (AttributeData)(&sessionSearchSetParameterOptions3);
							// not recovered: Method not found @3AE3D60
							object obj12 = (nint)(&options) | (nint)8;
							// not recovered: Method not found @1833880
							bool flag8 = (object)outSessionSearchHandle == null;
							sessionSearchFindOptions = (SessionSearchFindOptions)0;
							enumerator = (List<System.__Canon>.Enumerator)0;
							SessionSearchSetParameterOptions sessionSearchSetParameterOptions4 = (SessionSearchSetParameterOptions)0;
							SessionSearchSetParameterOptions sessionSearchSetParameterOptions5 = (SessionSearchSetParameterOptions)0;
							SessionSearchSetParameterOptions sessionSearchSetParameterOptions6 = (SessionSearchSetParameterOptions)0;
							options = (SessionSearchSetParameterOptions)0;
							SessionSearchSetParameterOptions sessionSearchSetParameterOptions7 = (SessionSearchSetParameterOptions)0;
							SessionSearchSetParameterOptions sessionSearchSetParameterOptions8 = (SessionSearchSetParameterOptions)0;
							SessionSearchSetParameterOptions sessionSearchSetParameterOptions9 = (SessionSearchSetParameterOptions)0;
							sessionSearchSetParameterOptions2 = (SessionSearchSetParameterOptions)0;
							object obj13 = (object)(&sessionSearchSetParameterOptions);
							num = unchecked((nint)null);
							text = (string)72;
							list = null;
							options2 = (CreateSessionSearchOptions)10;
							createSessionSearchOptions = (CreateSessionSearchOptions)10;
							if (!flag8)
							{
								if (outSessionSearchHandle.SetParameter(ref options) != Result.Success)
								{
									// not recovered: Method not found @1833988
									// not recovered: Unmanaged memory load: [3CE35B8]
									object obj14 = 0;
									format = (string)obj14;
									goto IL_0d0a;
								}
								bool flag9 = attributes == null;
								sessionSearchFindOptions = (SessionSearchFindOptions)0;
								enumerator = (List<System.__Canon>.Enumerator)0;
								sessionSearchSetParameterOptions4 = (SessionSearchSetParameterOptions)0;
								sessionSearchSetParameterOptions5 = (SessionSearchSetParameterOptions)0;
								sessionSearchSetParameterOptions6 = (SessionSearchSetParameterOptions)0;
								options = (SessionSearchSetParameterOptions)0;
								sessionSearchSetParameterOptions7 = (SessionSearchSetParameterOptions)0;
								sessionSearchSetParameterOptions8 = (SessionSearchSetParameterOptions)0;
								sessionSearchSetParameterOptions9 = (SessionSearchSetParameterOptions)0;
								sessionSearchSetParameterOptions2 = (SessionSearchSetParameterOptions)0;
								obj13 = (object)(&sessionSearchSetParameterOptions);
								num = unchecked((nint)null);
								text = null;
								list = (List<SessionAttribute>)(&options);
								options2 = (CreateSessionSearchOptions)10;
								createSessionSearchOptions = (CreateSessionSearchOptions)10;
								if (!flag9)
								{
									obj13 = (nint)(&sessionSearchSetParameterOptions) | (nint)8;
									List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)attributes).GetEnumerator();
									sessionSearchSetParameterOptions4 = (SessionSearchSetParameterOptions)0;
									sessionSearchSetParameterOptions5 = (SessionSearchSetParameterOptions)0;
									sessionSearchSetParameterOptions6 = (SessionSearchSetParameterOptions)0;
									sessionSearchSetParameterOptions8 = (SessionSearchSetParameterOptions)0;
									sessionSearchSetParameterOptions9 = (SessionSearchSetParameterOptions)0;
									List<System.__Canon>.Enumerator enumerator3 = (List<System.__Canon>.Enumerator)attributeData;
									text = null;
									createSessionSearchOptions = (CreateSessionSearchOptions)(&enumerator);
									if (enumerator.MoveNext())
									{
										SessionSearchSetParameterOptions sessionSearchSetParameterOptions10 = (SessionSearchSetParameterOptions)0;
										sessionSearchFindOptions = (SessionSearchFindOptions)0;
										obj15 = 0;
										enumerator = (List<System.__Canon>.Enumerator)attributeData;
										obj16 = 0;
										ex = (NullReferenceException)(&enumerator);
										options = (SessionSearchSetParameterOptions)0;
										sessionSearchSetParameterOptions7 = (SessionSearchSetParameterOptions)0;
										sessionSearchSetParameterOptions2 = (SessionSearchSetParameterOptions)enumerator3;
										num = unchecked((nint)null);
										list = null;
										options2 = (CreateSessionSearchOptions)10;
										goto IL_0b4f;
									}
									num = unchecked((nint)null);
									obj17 = 15;
									// not recovered: Method not found @277284C
									sessionSearchFindOptions = (SessionSearchFindOptions)0;
									obj15 = 0;
									Result result = default;
									enumerator = (List<System.__Canon>.Enumerator)result;
									obj16 = 0;
									ex = (NullReferenceException)(&enumerator);
									options = (SessionSearchSetParameterOptions)0;
									sessionSearchSetParameterOptions7 = (SessionSearchSetParameterOptions)0;
									sessionSearchSetParameterOptions2 = (SessionSearchSetParameterOptions)enumerator3;
									list = null;
									options2 = (CreateSessionSearchOptions)10;
									ex2 = (NullReferenceException)(&enumerator);
									goto IL_0a53;
								}
							}
						}
					}
				}
			}
		}
		goto IL_0b41;
		IL_0b6b:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex3;
		if ((nint)list == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj15 = 1;
			obj17 = obj16;
		}
		else
		{
			bool flag10 = (nint)list != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag10)
			{
				goto IL_0e22;
			}
			// not recovered: Method not found @3AE3D70
			object obj18 = default;
			obj17 = obj18;
			// not recovered: Method not found @3AE3D80
			obj16 = obj18;
		}
		// not recovered: Method not found @277284C
		bool flag11 = obj17 == null;
		list = null;
		ex2 = ex;
		if (flag11)
		{
			goto IL_0a53;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		list = null;
		ex3 = ex5;
		goto IL_0e22;
		IL_0b4f:
		NullReferenceException ex6 = new NullReferenceException();
		ex2 = new NullReferenceException();
		goto IL_0b6b;
		IL_0a53:
		bool flag12 = obj15 == null;
		object obj19 = !flag12;
		if (obj19 == null)
		{
			if ((nint)obj17 != 15)
			{
				bool flag13 = obj17 == null;
				object obj20 = !flag13;
				if (obj20 != null)
				{
					return;
				}
			}
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			if (instance2 != null)
			{
				object obj21 = obj;
				// not recovered: Unmanaged memory load: [v1058 @ X0_v32+98]
				object obj22 = 0;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE35A0]
				object obj23 = 0;
				object obj24 = default;
				SessionSearchOnFindCallback completionDelegate = new SessionSearchOnFindCallback(this, (IntPtr)obj24);
				// not recovered: Unmanaged memory load: [3CE3598]
				obj24 = 0;
				bool flag14 = (object)outSessionSearchHandle == null;
				// not recovered: Unmanaged memory load: [v1060 @ X8_v15+10]
				sessionSearchFindOptions = (SessionSearchFindOptions)0;
				nint num = unchecked((nint)null);
				text = (string)obj24;
				list = (List<SessionAttribute>)(object)this;
				if (!flag14)
				{
					outSessionSearchHandle.Find(ref sessionSearchFindOptions, null, completionDelegate);
					return;
				}
			}
			goto IL_0b41;
		}
		goto IL_0b6b;
		IL_0e22:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0b41:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_0b4f;
		IL_0d0a:
		object arg3 = default;
		string message = string.Format(format, arg, arg2, arg3);
		Debug.LogError(message);
	}

	[Token(Token = "0x60001C9")]
	[Address(RVA = "0x1C166D8", Offset = "0x1C126D8", Length = "0x334")]
	public void SearchById(string sessionId, Action<SessionSearch> onSearchCompleted = null)
	{
		CurrentSearch.Release();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v218 @ X0_v11+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v125 @ X8_v8+38]
		SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
		// not recovered: Unmanaged memory load: [3CD87B0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CE3330]
		object arg = 0;
		// not recovered: Unmanaged memory load: [3CE35D0]
		object arg2 = 0;
		CreateSessionSearchOptions options = default;
		string format;
		if (sessionsInterface.CreateSessionSearch(ref options, out var outSessionSearchHandle) != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CE35D8]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			format = (string)obj5;
		}
		else
		{
			CurrentSearch.SetNewSearch(outSessionSearchHandle, onSearchCompleted);
			Utf8String utf8String = sessionId;
			// not recovered: Method not found @1833880
			SessionSearchSetSessionIdOptions options2 = default;
			if (outSessionSearchHandle.SetSessionId(ref options2) == Result.Success)
			{
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v305 @ X0_v38+98]
				object obj7 = 0;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE35A0]
				object obj8 = 0;
				object obj9 = default;
				SessionSearchOnFindCallback completionDelegate = new SessionSearchOnFindCallback(this, (IntPtr)obj9);
				// not recovered: Unmanaged memory load: [3CE3598]
				obj9 = 0;
				SessionSearchFindOptions options3 = default;
				outSessionSearchHandle.Find(ref options3, null, completionDelegate);
				return;
			}
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE35C8]
			object obj10 = 0;
			format = (string)obj10;
		}
		object arg3 = default;
		string message = string.Format(format, arg, arg2, arg3);
		Debug.LogError(message);
		// not recovered: Indirect call: onSearchCompleted.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
	}

	[Token(Token = "0x60001CA")]
	[Address(RVA = "0x1C16A0C", Offset = "0x1C12A0C", Length = "0x120")]
	private void OnFindSessionsCompleteCallback(ref SessionSearchFindCallbackInfo data)
	{
		if (data.ResultCode__BackingField.IsOperationComplete())
		{
			if (data.ResultCode__BackingField == Result.Success || data.ResultCode__BackingField == Result.NotFound)
			{
				OnSearchResultsReceived();
				return;
			}
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE34C0]
			object format = 0;
			// not recovered: Unmanaged memory load: [3CE3330]
			object arg = 0;
			// not recovered: Unmanaged memory load: [3CE35E0]
			object arg2 = 0;
			object arg3 = default;
			string message = string.Format((string)format, arg, arg2, arg3);
			Debug.LogError(message);
		}
	}

	[Token(Token = "0x60001CB")]
	[Address(RVA = "0x1C16B2C", Offset = "0x1C12B2C", Length = "0x3BC")]
	private unsafe void OnSearchResultsReceived(Action onSearchResultsRecevied = null)
	{
		SessionSearch currentSearch = CurrentSearch;
		Dictionary<System.__Canon, System.__Canon> dictionary;
		object obj4;
		SessionDetailsInfo? sessionDetailsInfo2;
		SessionDetails outSessionHandle;
		SessionDetailsInfo? sessionDetailsInfo3 = default;
		Session session;
		object message;
		object obj6;
		if (CurrentSearch != null)
		{
			if (!(currentSearch.SearchHandle == null))
			{
				bool flag = (object)currentSearch.SearchHandle == null;
				SessionDetailsInfo? sessionDetailsInfo = (SessionDetailsInfo?)(object)0;
				System.__Canon _Canon = null;
				Handle handle = null;
				if (!flag)
				{
					SessionSearchGetSearchResultCountOptions options = default;
					uint searchResultCount = currentSearch.SearchHandle.GetSearchResultCount(ref options);
					// not recovered: Unmanaged memory load: [3CE32E8]
					object obj = 0;
					dictionary = new Dictionary<System.__Canon, System.__Canon>();
					// not recovered: Unmanaged memory load: [3CE32F0]
					object obj2 = 0;
					handle = (Handle)obj2;
					bool flag2 = searchResultCount == 0;
					sessionDetailsInfo = (SessionDetailsInfo?)(object)0;
					_Canon = null;
					if (flag2)
					{
						goto IL_050e;
					}
					// not recovered: Unmanaged memory load: [3CE3320]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [3CE35E8]
					obj4 = 0;
					sessionDetailsInfo2 = (SessionDetailsInfo?)(object)0;
					sessionDetailsInfo = (SessionDetailsInfo?)(object)0;
					SessionDetailsCopyInfoOptions options2 = (SessionDetailsCopyInfoOptions)0;
					SessionSearchCopySearchResultByIndexOptions sessionSearchCopySearchResultByIndexOptions = (SessionSearchCopySearchResultByIndexOptions)0;
					SessionSearchCopySearchResultByIndexOptions options3 = (SessionSearchCopySearchResultByIndexOptions)0;
					while (true)
					{
						Result result = currentSearch.SearchHandle.CopySearchResultByIndex(ref options3, out outSessionHandle);
						bool flag3 = result == Result.Success;
						object obj5 = !flag3;
						sessionDetailsInfo3 = sessionDetailsInfo3;
						obj6 = 0;
						_Canon = (System.__Canon)(&outSessionHandle);
						handle = (Handle)(&options3);
						if (obj5 == null)
						{
							bool flag4 = outSessionHandle != null;
							bool flag5 = !flag4;
							sessionDetailsInfo3 = sessionDetailsInfo3;
							obj6 = 0;
							_Canon = null;
							handle = null;
							if (!flag5)
							{
								break;
							}
						}
						sessionSearchCopySearchResultByIndexOptions = (SessionSearchCopySearchResultByIndexOptions)(sessionSearchCopySearchResultByIndexOptions + 1);
						bool flag6 = sessionSearchCopySearchResultByIndexOptions != (SessionSearchCopySearchResultByIndexOptions)(object)searchResultCount;
						options3 = sessionSearchCopySearchResultByIndexOptions;
						if (flag6)
						{
							continue;
						}
						goto IL_050e;
					}
					bool flag7 = (object)outSessionHandle == null;
					obj6 = 0;
					_Canon = null;
					handle = null;
					if (!flag7)
					{
						Result result2 = outSessionHandle.CopyInfo(ref options2, out var outSessionInfo);
						session = new Session();
						if (result2 != Result.Success)
						{
							bool flag8 = session == null;
							object obj7 = !flag8;
							_Canon = (System.__Canon)(&outSessionInfo);
							handle = (Handle)(&options2);
							if (obj7 != null)
							{
								goto IL_02df;
							}
							obj6 = 0;
							_Canon = (System.__Canon)(&outSessionInfo);
							handle = (Handle)(&options2);
						}
						else
						{
							bool flag9 = session == null;
							obj6 = 0;
							_Canon = (System.__Canon)(&outSessionInfo);
							handle = (Handle)(&options2);
							if (!flag9)
							{
								// not recovered: Method not found @3AE3D60
								object obj8 = default;
								session.InitFromSessionInfo(outSessionHandle, (SessionDetailsInfo?)(object)(&obj8));
								_Canon = (System.__Canon)(&obj8);
								handle = outSessionHandle;
								goto IL_02df;
							}
						}
					}
				}
				goto IL_0542;
			}
			// not recovered: Unmanaged memory load: [3CE35F0]
			message = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE35F8]
			message = 0;
		}
		Debug.LogError(message);
		return;
		IL_0636:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0542:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0550;
		IL_0550:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex2 = new OutOfMemoryException();
		goto IL_0636;
		IL_050e:
		if (CurrentSearch != null)
		{
			CurrentSearch.OnSearchResultReceived((Dictionary<Session, SessionDetails>)(object)dictionary);
			return;
		}
		goto IL_0542;
		IL_02df:
		session.SearchResults = true;
		bool flag10 = dictionary == null;
		obj6 = 0;
		if (!flag10)
		{
			obj6 = obj4;
			dictionary.Add((System.__Canon)(object)session, (System.__Canon)(object)outSessionHandle);
			bool flag11 = CurrentSessions == null;
			System.__Canon _Canon = (System.__Canon)(object)outSessionHandle;
			Handle handle = (Handle)(object)session;
			if (!flag11)
			{
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = ((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).GetEnumerator();
				_Canon = (System.__Canon)(object)outSessionHandle;
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
				object obj9 = default;
				SessionDetailsInfo? sessionDetailsInfo5 = default;
				SessionDetailsInfo? sessionDetailsInfo4;
				SessionDetailsInfo? sessionDetailsInfo;
				NullReferenceException ex3;
				while (true)
				{
					bool flag12 = enumerator2.MoveNext();
					bool flag13 = !flag12;
					Session session2 = session;
					if (!flag13)
					{
						if (obj9 == null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v581 @ stack_-E8+18]
						bool flag14 = (string)0 == session.Id;
						bool flag15 = !flag14;
						_Canon = null;
						if (flag15)
						{
							continue;
						}
						session2 = (Session)(session + 16);
						session2 = (Session)sessionDetailsInfo3;
						// not recovered: Method not found @1833880
						_Canon = null;
					}
					// not recovered: Method not found @27AFA94
					sessionDetailsInfo4 = sessionDetailsInfo3;
					sessionDetailsInfo = sessionDetailsInfo5;
					ex3 = (NullReferenceException)(&sessionDetailsInfo2);
					handle = null;
					ex = (NullReferenceException)(&sessionDetailsInfo2);
					goto IL_0550;
				}
				NullReferenceException ex4 = new NullReferenceException();
				sessionDetailsInfo4 = sessionDetailsInfo3;
				sessionDetailsInfo = sessionDetailsInfo5;
				ex3 = (NullReferenceException)(&sessionDetailsInfo2);
				handle = null;
				ex2 = (OutOfMemoryException)(object)ex4;
				goto IL_0636;
			}
		}
		goto IL_0542;
	}

	[Token(Token = "0x60001CC")]
	[Address(RVA = "0x1C16EE8", Offset = "0x1C12EE8", Length = "0x344")]
	public void RefreshSession(string localSessionName)
	{
		if (!TryGetSession(localSessionName, out var _))
		{
			return;
		}
		object obj = 0;
		// not recovered: Unmanaged memory load: [v55 @ X8_v4+18]
		bool flag = string.IsNullOrEmpty((string)0);
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 != null)
		{
			return;
		}
		P2PSessionRefreshSessionSearch__BackingField.Release();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v226 @ X0_v16+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v160 @ X8_v12+38]
		SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
		CreateSessionSearchOptions options = default;
		object format;
		if (sessionsInterface.CreateSessionSearch(ref options, out var outSessionSearchHandle) != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj6 = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE3608]
			format = 0;
		}
		else
		{
			P2PSessionRefreshSessionSearch__BackingField.SetNewSearch(outSessionSearchHandle);
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v161 @ X8_v18+18]
			Utf8String utf8String = (string)0;
			// not recovered: Method not found @1833880
			SessionSearchSetSessionIdOptions options2 = default;
			if (outSessionSearchHandle.SetSessionId(ref options2) == Result.Success)
			{
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				object obj8 = obj3;
				// not recovered: Unmanaged memory load: [v297 @ X0_v40+98]
				object obj9 = 0;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE35A0]
				object obj10 = 0;
				object obj11 = default;
				SessionSearchOnFindCallback completionDelegate = new SessionSearchOnFindCallback(this, (IntPtr)obj11);
				// not recovered: Unmanaged memory load: [3CE3600]
				obj11 = 0;
				SessionSearchFindOptions options3 = default;
				outSessionSearchHandle.Find(ref options3, localSessionName, completionDelegate);
				return;
			}
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj12 = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE3618]
			format = 0;
		}
		// not recovered: Unmanaged memory load: [3CE3330]
		object arg = 0;
		// not recovered: Unmanaged memory load: [3CE3610]
		object arg2 = 0;
		object arg3 = default;
		string message = string.Format((string)format, arg, arg2, arg3);
		Debug.LogError(message);
	}

	[Token(Token = "0x60001CD")]
	[Address(RVA = "0x1C1722C", Offset = "0x1C1322C", Length = "0x34C")]
	private unsafe void OnRefreshSessionFindSessionsCompleteCallback(ref SessionSearchFindCallbackInfo info)
	{
		object obj = info.ClientData__BackingField;
		object format;
		object message;
		if (info.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj2 = 0;
			if (obj == obj2)
			{
				SessionSearch sessionSearch = P2PSessionRefreshSessionSearch__BackingField;
				object obj9;
				if (P2PSessionRefreshSessionSearch__BackingField != null)
				{
					if (!(sessionSearch.SearchHandle == null))
					{
						SessionSearchGetSearchResultCountOptions options = default;
						if (sessionSearch.SearchHandle.GetSearchResultCount(ref options) == 0)
						{
							return;
						}
						SessionSearchCopySearchResultByIndexOptions options2 = default;
						Result result = sessionSearch.SearchHandle.CopySearchResultByIndex(ref options2, out var outSessionHandle);
						bool flag = result == Result.Success;
						object obj3 = !flag;
						object obj4 = (object)(&outSessionHandle);
						if (obj3 == null)
						{
							bool flag2 = outSessionHandle == null;
							bool flag3 = !flag2;
							obj4 = 0;
							if (flag3)
							{
								SessionDetailsCopyInfoOptions options3 = default;
								Result result2 = outSessionHandle.CopyInfo(ref options3, out var outSessionInfo);
								bool flag4 = result2 == Result.Success;
								object obj5 = !flag4;
								if (obj5 == null && (SessionDetailsInfo)outSessionInfo != (SessionDetailsInfo)(object)0)
								{
									SessionDetailsInfo value = outSessionInfo.Value;
									Utf8String utf8String = default;
									string id = utf8String;
									if (TryGetSessionById(id, out var session))
									{
										// not recovered: Method not found @3AE3D60
										object obj6 = default;
										session.InitFromSessionInfo(outSessionHandle, (SessionDetailsInfo?)(object)(&obj6));
										Action<Session, SessionDetails> action = UIOnSessionRefresh__BackingField;
										if (UIOnSessionRefresh__BackingField != null)
										{
											// not recovered: Indirect call: v290.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
										}
										if (OnPresenceChange != null)
										{
											OnPresenceChange.Invoke();
										}
									}
									return;
								}
								// not recovered: Unmanaged memory load: [3CD87B0]
								object obj7 = 0;
								// not recovered: Method not found @1833988
								// not recovered: Unmanaged memory load: [3CE3628]
								format = 0;
								goto IL_036e;
							}
						}
						// not recovered: Unmanaged memory load: [3CD87B0]
						object obj8 = 0;
						// not recovered: Method not found @1833988
						// not recovered: Unmanaged memory load: [3CE3620]
						format = 0;
						goto IL_036e;
					}
					// not recovered: Unmanaged memory load: [3CE3640]
					obj9 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE3648]
					obj9 = 0;
				}
				message = obj9;
				goto IL_03ac;
			}
		}
		// not recovered: Unmanaged memory load: [3CE3630]
		object obj10 = 0;
		message = obj10;
		goto IL_03ac;
		IL_036e:
		// not recovered: Unmanaged memory load: [3CE3330]
		object arg = 0;
		// not recovered: Unmanaged memory load: [3CE3638]
		object arg2 = 0;
		object arg3 = default;
		string message2 = string.Format((string)format, arg, arg2, arg3);
		Debug.LogError(message2);
		return;
		IL_03ac:
		Debug.LogError(message);
	}

	[Token(Token = "0x60001CE")]
	[Address(RVA = "0x1C17578", Offset = "0x1C13578", Length = "0x1A4")]
	public void DestroySession(string name, SessionsManagerDestroySessionCallback destroySessionCallback = null)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v118 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE3650]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CE3660]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE3658]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v96 @ X8_v8+38]
		SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
		Utf8String utf8String = name;
		// not recovered: Method not found @1833880
		DestroySessionClientData clientData = new DestroySessionClientData(destroySessionCallback, name);
		OnDestroySessionCallback completionDelegate = new OnDestroySessionCallback(this, (IntPtr)obj6);
		DestroySessionOptions options = default;
		sessionsInterface.DestroySession(ref options, clientData, completionDelegate);
	}

	[Token(Token = "0x60001CF")]
	[Address(RVA = "0x1C17760", Offset = "0x1C13760", Length = "0x2E0")]
	private unsafe void OnDestroySessionCompleteCallback(ref DestroySessionCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		object message3;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE3650]
			object obj2 = 0;
			nint num = (nint)obj;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v140 @ X9_v3 (Il2CppClass<System.Object>)+128]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v141 @ X8_v12+128]
			bool flag = num2 < 0;
			object obj4 = !flag;
			object obj5 = ~obj4;
			if (obj5 == null)
			{
				// not recovered: Unmanaged memory load: [v140 @ X9_v3 (Il2CppClass<System.Object>)+A8]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v141 @ X8_v12+128]
				object obj6 = num3 + 0;
				// not recovered: Unmanaged memory load: [v212 @ X9_v6-8]
				if (0 == (nint)obj3)
				{
					// not recovered: Unmanaged memory load: [v50 @ X21_v4 (System.Object)+18]
					Result result2 = default;
					if (string.IsNullOrEmpty((string)0))
					{
						// not recovered: Unmanaged memory load: [3CE3678]
						object message = 0;
						Debug.LogError(message);
						// not recovered: Unmanaged memory load: [v50 @ X21_v4 (System.Object)+10]
						object obj7 = 0;
						// not recovered: Unmanaged memory load: [v50 @ X21_v4 (System.Object)+10]
						if ((nint)0 == 0)
						{
							return;
						}
						Result result = data.ResultCode__BackingField;
						object obj8 = 0;
						object obj9 = (object)(&result2);
					}
					else
					{
						if (data.ResultCode__BackingField != Result.Success)
						{
							// not recovered: Unmanaged memory load: [3CD87B0]
							object obj10 = 0;
							// not recovered: Method not found @1833988
							// not recovered: Unmanaged memory load: [3CE34C0]
							object format = 0;
							// not recovered: Unmanaged memory load: [3CE3330]
							object arg = 0;
							// not recovered: Unmanaged memory load: [3CE3468]
							object obj11 = 0;
							object obj12 = default;
							string message2 = string.Format((string)format, arg, obj11, obj12);
							Debug.LogError(message2);
							nint num4 = (nint)obj11;
							object obj13 = obj12;
							result2 = data.ResultCode__BackingField;
						}
						else
						{
							if (~(userLoggedIn ? 1u : 0u) == 0)
							{
								// not recovered: Unmanaged memory load: [v50 @ X21_v4 (System.Object)+18]
								InformOnDestroy((string)0);
							}
							// not recovered: Unmanaged memory load: [3CE3580]
							object obj14 = 0;
							object obj13 = obj14;
							Dictionary<string, Session> currentSessions = CurrentSessions;
							// not recovered: Unmanaged memory load: [v50 @ X21_v4 (System.Object)+18]
							bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)(object)currentSessions).TryGetValue((System.__Canon)0, out System.__Canon value);
							bool flag3 = !flag2;
							nint num4 = (nint)(&value);
							if (!flag3)
							{
								// not recovered: Unmanaged memory load: [3CE3578]
								object obj15 = 0;
								num4 = (nint)obj15;
								Dictionary<string, Session> currentSessions2 = CurrentSessions;
								// not recovered: Unmanaged memory load: [v50 @ X21_v4 (System.Object)+18]
								bool flag4 = ((Dictionary<System.__Canon, System.__Canon>)(object)currentSessions2).Remove((System.__Canon)0);
							}
							if (OnPresenceChange != null)
							{
								OnPresenceChange.Invoke();
							}
						}
						// not recovered: Unmanaged memory load: [v50 @ X21_v4 (System.Object)+10]
						object obj7 = 0;
						// not recovered: Unmanaged memory load: [v50 @ X21_v4 (System.Object)+10]
						if ((nint)0 == 0)
						{
							return;
						}
						// not recovered: Unmanaged memory load: [v50 @ X21_v4 (System.Object)+18]
						object obj8 = 0;
						Result result = data.ResultCode__BackingField;
						// not recovered: Unmanaged memory load: [v50 @ X21_v4 (System.Object)+18]
						result2 = Result.Success;
						object obj9 = (object)(&result2);
					}
					// not recovered: Method not found @1833880
					// not recovered: Indirect call: [v125 @ X20_v5+18] (should have been resolved before IL gen)
					return;
				}
			}
			// not recovered: Unmanaged memory load: [3CE3670]
			message3 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3668]
			message3 = 0;
		}
		Debug.LogError(message3);
	}

	[Token(Token = "0x60001D0")]
	[Address(RVA = "0x1C13F70", Offset = "0x1C0FF70", Length = "0x108")]
	public unsafe void LeaveAllSessions()
	{
		object obj = default;
		object obj2 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		nint num = default;
		if (CurrentSessions != null)
		{
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = ((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).GetEnumerator();
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
			while (enumerator2.MoveNext())
			{
				DestroySession(null);
			}
			// not recovered: Method not found @27AFA94
			obj = 0;
			obj2 = 0;
			ex = (NullReferenceException)(&enumerator2);
			num = unchecked((nint)null);
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_0077;
		}
		ex2 = new NullReferenceException();
		goto IL_00ae;
		IL_0077:
		bool flag = obj == null;
		object obj3 = !flag;
		if (obj3 == null)
		{
			return;
		}
		goto IL_00ae;
		IL_01dc:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_00ae:
		// not recovered: Method not found @186C100
		object obj4;
		OutOfMemoryException ex3;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj4 = obj2;
		}
		else
		{
			bool flag2 = num != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag2)
			{
				goto IL_01dc;
			}
			// not recovered: Method not found @3AE3D70
			object obj5 = default;
			obj4 = obj5;
			// not recovered: Method not found @3AE3D80
			obj2 = obj5;
		}
		// not recovered: Method not found @27AFA94
		bool flag3 = obj4 == null;
		num = unchecked((nint)null);
		ex2 = ex;
		if (flag3)
		{
			goto IL_0077;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex3 = ex5;
		goto IL_01dc;
	}

	[Token(Token = "0x60001D1")]
	[Address(RVA = "0x1C17A40", Offset = "0x1C13A40", Length = "0x274")]
	public unsafe void JoinSession(SessionDetails sessionHandle, bool presenceSession, Action<Result> callback = null)
	{
		// not recovered: Unmanaged memory load: [3CE3680]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj2 + 16;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 24;
		obj4 = sessionHandle;
		// not recovered: Method not found @1833880
		object obj5 = obj2 + 32;
		obj5 = callback;
		// not recovered: Method not found @1833880
		JoinSessionOptions options = default;
		object obj6 = (nint)(&options) | (nint)8;
		// not recovered: Method not found @1833880
		string text = GenerateJoinedSessionName();
		Utf8String utf8String = text;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v214 @ X0_v29+98]
		object obj9 = 0;
		object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 16));
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		object obj11 = obj7;
		// not recovered: Unmanaged memory load: [v235 @ X0_v36+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [3CE3688]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [3CE3690]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v122 @ X8_v16+38]
		SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
		OnJoinSessionCallback completionDelegate = new OnJoinSessionCallback(obj2, (IntPtr)obj14);
		sessionsInterface.JoinSession(ref options, null, completionDelegate);
	}

	[Token(Token = "0x60001D2")]
	[Address(RVA = "0x1C17D64", Offset = "0x1C13D64", Length = "0x14C")]
	private void OnJoinSessionListener(ref JoinSessionCallbackInfo data, SessionDetails sessionHandle, Action<Result> callback = null)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE34C0]
			object format = 0;
			// not recovered: Unmanaged memory load: [3CE3330]
			object arg = 0;
			// not recovered: Unmanaged memory load: [3CE36A0]
			object arg2 = 0;
			object arg3 = default;
			string message = string.Format((string)format, arg, arg2, arg3);
			Debug.LogError(message);
			if (callback != null)
			{
				// not recovered: Indirect call: [callback @ X3 (System.Action`1<Epic.OnlineServices.Result>)+18] (should have been resolved before IL gen)
			}
		}
		else
		{
			OnJoinSessionFinished(sessionHandle, callback);
		}
	}

	[Token(Token = "0x60001D3")]
	[Address(RVA = "0x1C17EB0", Offset = "0x1C13EB0", Length = "0x224")]
	private unsafe void OnJoinSessionFinished(SessionDetails joinedSessionDetailsHandle, Action<Result> callback = null)
	{
		SessionDetailsInfo? outSessionInfo = default;
		object obj = (object)(&outSessionInfo);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		obj = 0;
		SessionDetailsCopyInfoOptions options = default;
		Result result = joinedSessionDetailsHandle.CopyInfo(ref options, out outSessionInfo);
		bool flag = result == Result.Success;
		object obj2 = !flag;
		if (obj2 == null && (SessionDetailsInfo)outSessionInfo != (SessionDetailsInfo)(object)0)
		{
			SessionDetailsInfo value = outSessionInfo.Value;
			Utf8String utf8String = default;
			string name = utf8String;
			string localSessionName;
			if (TryGetSession(name, out var session))
			{
				localSessionName = session.Name;
				// not recovered: Method not found @3AE3D60
				object obj3 = default;
				session.InitFromSessionInfo(joinedSessionDetailsHandle, (SessionDetailsInfo?)(object)(&obj3));
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CE3320]
				object obj4 = 0;
				Session session2 = new Session();
				string text = GenerateJoinedSessionName(noIncrement: true);
				object obj5 = session2 + 16;
				obj5 = text;
				// not recovered: Method not found @1833880
				localSessionName = (string)obj5;
				// not recovered: Method not found @3AE3D60
				object obj6 = default;
				session2.InitFromSessionInfo(joinedSessionDetailsHandle, (SessionDetailsInfo?)(object)(&obj6));
				((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions)[(System.__Canon)(object)session2.Name] = (System.__Canon)(object)session2;
			}
			if (OnPresenceChange != null)
			{
				OnPresenceChange.Invoke();
			}
			// not recovered: Unmanaged memory load: [3CE3398]
			object messageDetail = 0;
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj7 = 0;
			string text2 = (string)obj7;
			InformSessionOwnerWithMessage(localSessionName, (string)messageDetail, (string)obj7);
			if (callback == null)
			{
				return;
			}
			Result result2 = Result.Success;
		}
		else
		{
			bool flag2 = callback == null;
			object obj8 = !flag2;
			string text2 = null;
			Result result2 = result;
			if (obj8 == null)
			{
				return;
			}
		}
		// not recovered: Indirect call: [callback @ X2 (System.Action`1<Epic.OnlineServices.Result>)+18] (should have been resolved before IL gen)
	}

	[Token(Token = "0x60001D4")]
	[Address(RVA = "0x1C17CBC", Offset = "0x1C13CBC", Length = "0xA8")]
	private string GenerateJoinedSessionName(bool noIncrement = false)
	{
		// not recovered: Unmanaged memory load: [3CE3698]
		object format = 0;
		// not recovered: Unmanaged memory load: [3CE3588]
		object arg = 0;
		bool flag = !noIncrement;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = JoinedSessionIndex + 1;
			ulong joinedSessionIndex = (ulong)(long)(obj2 & 9);
			JoinedSessionIndex = joinedSessionIndex;
		}
		// not recovered: Unmanaged memory load: [3CD9288]
		object obj3 = 0;
		// not recovered: Method not found @1833988
		object arg2 = default;
		return string.Format((string)format, arg, arg2);
	}

	[Token(Token = "0x60001D5")]
	[Address(RVA = "0x1C18620", Offset = "0x1C14620", Length = "0xE8")]
	private void JoinPresenceSessionById(string sessionId)
	{
		// not recovered: Unmanaged memory load: [3CE36F0]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CE36F8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE3700]
		object obj4 = 0;
		object obj5 = obj2 + 16;
		obj5 = sessionId;
		// not recovered: Method not found @1833880
		object obj6 = obj2 + 24;
		obj6 = this;
		// not recovered: Method not found @1833880
		Action<System.__Canon> onSearchCompleted = new Action<System.__Canon>(obj2, (IntPtr)obj4);
		SearchById((string)obj5, (Action<SessionSearch>)onSearchCompleted);
	}

	[Token(Token = "0x60001D6")]
	[Address(RVA = "0x1C18710", Offset = "0x1C14710", Length = "0x134")]
	private void OnJoinGameAcceptedByEventId(ulong uiEventId)
	{
		SessionDetails sessionDetails = MakeSessionHandleByEventId(uiEventId);
		bool flag = sessionDetails != null;
		if (flag)
		{
			JoinSession(sessionDetails, presenceSession: true);
			return;
		}
		// not recovered: Unmanaged memory load: [3CE3708]
		object format = 0;
		// not recovered: Unmanaged memory load: [3CE3330]
		object arg = 0;
		// not recovered: Unmanaged memory load: [3CE3710]
		object arg2 = 0;
		((EOSSessionsManager)flag).AcknowledgeEventId(uiEventId, Result.UnexpectedError);
		// not recovered: Unmanaged memory load: [3CD9288]
		object obj = 0;
		// not recovered: Method not found @1833988
		object arg3 = default;
		string message = string.Format((string)format, arg, arg2, arg3);
		Debug.LogError(message);
	}

	[Token(Token = "0x60001D7")]
	[Address(RVA = "0x1C18844", Offset = "0x1C14844", Length = "0xF8")]
	public SessionDetails MakeSessionHandleByEventId(ulong uiEventId)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		if (instance != null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v78 @ X0_v10+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v62 @ X8_v8+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v62 @ X8_v8+38]
				SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
				if ((object)sessionsInterface != null)
				{
					CopySessionHandleByUiEventIdOptions options = default;
					Result result = sessionsInterface.CopySessionHandleByUiEventId(ref options, out var outSessionHandle);
					bool flag = result == Result.Success;
					object obj4 = !flag;
					SessionDetails result2 = null;
					if (obj4 == null)
					{
						bool flag2 = outSessionHandle != null;
						bool flag3 = !flag2;
						object obj5 = !flag3;
						object obj6 = ~obj5;
						result2 = ((obj6 != null) ? null : outSessionHandle);
					}
					return result2;
				}
			}
		}
		return (SessionDetails)(object)new NullReferenceException();
	}

	[Token(Token = "0x60001D8")]
	[Address(RVA = "0x1C1893C", Offset = "0x1C1493C", Length = "0x8")]
	public void OnJoinSessionAcceptedListener(ref JoinSessionAcceptedCallbackInfo data)
	{
		OnJoinGameAcceptedByEventId(data.UiEventId__BackingField);
	}

	[Token(Token = "0x60001D9")]
	[Address(RVA = "0x1C18944", Offset = "0x1C14944", Length = "0x1E8")]
	public void StartSession(string name)
	{
		// not recovered: Unmanaged memory load: [3CE3580]
		object obj = 0;
		if (((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).TryGetValue((System.__Canon)(object)name, out System.__Canon _))
		{
			Utf8String utf8String = name;
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v178 @ X0_v23+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v74 @ X8_v21+38]
			SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
			// not recovered: Unmanaged memory load: [3CE3720]
			object obj5 = 0;
			object obj6 = default;
			OnStartSessionCallback completionDelegate = new OnStartSessionCallback(this, (IntPtr)obj6);
			// not recovered: Unmanaged memory load: [3CE3718]
			obj6 = 0;
			StartSessionOptions options = default;
			sessionsInterface.StartSession(ref options, name, completionDelegate);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3728]
			object message = 0;
			Debug.LogError(message);
		}
	}

	[Token(Token = "0x60001DA")]
	[Address(RVA = "0x1C18B2C", Offset = "0x1C14B2C", Length = "0x2B8")]
	private unsafe void OnStartSessionCompleteCallBack(ref StartSessionCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		string text = (string)data.ClientData__BackingField;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj = 0;
			if (text == obj)
			{
				if (data.ResultCode__BackingField != Result.Success)
				{
					// not recovered: Unmanaged memory load: [3CD4F58]
					object obj2 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Unmanaged memory load: [3CE3330]
					object obj3 = 0;
					bool flag = obj3 == null;
					object obj4 = 4;
					object[] array = default;
					IndexOutOfRangeException ex = default;
					object obj5;
					if (!flag)
					{
						nint num = (nint)array;
						// not recovered: Unmanaged memory load: [v259 @ X8_v38 (Il2CppClass<System.Object[]>)+40]
						obj4 = 0;
						// not recovered: Method not found @1833984
						bool flag2 = ex == null;
						// not recovered: Unmanaged memory load: [v259 @ X8_v38 (Il2CppClass<System.Object[]>)+40]
						obj5 = 0;
						if (flag2)
						{
							goto IL_04a0;
						}
					}
					if (array.Length != 0)
					{
						obj4 = obj3;
						object obj6 = array + 32;
						obj6 = obj3;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE3730]
						object obj7 = 0;
						if (obj7 != null)
						{
							nint num2 = (nint)array;
							// not recovered: Unmanaged memory load: [v321 @ X8_v37 (Il2CppClass<System.Object[]>)+40]
							obj4 = 0;
							// not recovered: Method not found @1833984
							bool flag3 = ex == null;
							// not recovered: Unmanaged memory load: [v321 @ X8_v37 (Il2CppClass<System.Object[]>)+40]
							obj5 = 0;
							if (flag3)
							{
								goto IL_04a0;
							}
						}
						object obj8 = array.Length & 0xFFFFFFFEL;
						if (obj8 != null)
						{
							object obj9 = array + 40;
							obj9 = obj7;
							// not recovered: Method not found @1833880
							nint num3 = (nint)array;
							// not recovered: Unmanaged memory load: [v322 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
							obj5 = 0;
							// not recovered: Method not found @1833984
							if (ex == null)
							{
								goto IL_04a0;
							}
							bool flag4 = array.Length < 2;
							object obj10 = !flag4;
							object obj11 = array.Length - 2;
							bool flag5 = obj11 == null;
							object obj12 = ~obj10;
							object obj13 = obj12 | flag5;
							// not recovered: Unmanaged memory load: [v322 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
							obj4 = 0;
							if (obj13 == null)
							{
								object obj14 = array + 48;
								obj14 = data.ClientData__BackingField;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CD87B0]
								object obj15 = 0;
								// not recovered: Method not found @1833988
								object obj16 = default;
								bool flag6 = obj16 == null;
								object obj17 = default;
								obj4 = (object)(&obj17);
								if (!flag6)
								{
									nint num4 = (nint)array;
									// not recovered: Unmanaged memory load: [v323 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
									obj4 = 0;
									// not recovered: Method not found @1833984
									bool flag7 = ex == null;
									// not recovered: Unmanaged memory load: [v323 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
									obj5 = 0;
									if (flag7)
									{
										goto IL_04a0;
									}
								}
								object obj18 = array.Length & 0xFFFFFFFCL;
								if (obj18 != null)
								{
									object obj19 = array + 56;
									obj19 = obj16;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [3CE3740]
									object format = 0;
									string message = string.Format((string)format, array);
									Debug.LogError(message);
									return;
								}
							}
						}
					}
					ex = new IndexOutOfRangeException();
					obj5 = obj4;
					goto IL_04a0;
				}
				// not recovered: Unmanaged memory load: [3CE33F0]
				object messageDetail = 0;
				// not recovered: Unmanaged memory load: [3CD4A78]
				object additionalPayload = 0;
				InformSessionMembers((string)data.ClientData__BackingField, (string)messageDetail, (string)additionalPayload);
				return;
			}
			InvalidCastException ex2 = new InvalidCastException();
			throw new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [3CE3738]
		object message2 = 0;
		Debug.LogError(message2);
		return;
		IL_04a0:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60001DB")]
	[Address(RVA = "0x1C193FC", Offset = "0x1C153FC", Length = "0x200")]
	public void EndSession(string name)
	{
		// not recovered: Unmanaged memory load: [3CE3580]
		object obj = 0;
		if (((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).TryGetValue((System.__Canon)(object)name, out System.__Canon _))
		{
			Utf8String utf8String = name;
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v188 @ X0_v25+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v74 @ X8_v21+38]
			SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
			// not recovered: Unmanaged memory load: [3CE3780]
			object obj5 = 0;
			object obj6 = default;
			OnEndSessionCallback completionDelegate = new OnEndSessionCallback(this, (IntPtr)obj6);
			// not recovered: Unmanaged memory load: [3CE3778]
			obj6 = 0;
			EndSessionOptions options = default;
			sessionsInterface.EndSession(ref options, name, completionDelegate);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3788]
			object obj7 = 0;
			string message = (string)obj7 + name;
			Debug.LogError(message);
		}
	}

	[Token(Token = "0x60001DC")]
	[Address(RVA = "0x1C195FC", Offset = "0x1C155FC", Length = "0x280")]
	private unsafe void OnEndSessionCompleteCallback(ref EndSessionCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		string text = (string)data.ClientData__BackingField;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj = 0;
			if (text != obj)
			{
				InvalidCastException ex = new InvalidCastException();
				throw new NullReferenceException();
			}
			bool flag = data.ResultCode__BackingField == Result.Success;
			object obj2 = !flag;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [3CE33D8]
				object messageDetail = 0;
				// not recovered: Unmanaged memory load: [3CD4A78]
				object additionalPayload = 0;
				InformSessionMembers((string)data.ClientData__BackingField, (string)messageDetail, (string)additionalPayload);
				return;
			}
		}
		else if (data.ResultCode__BackingField == Result.Success)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj3 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [3CE3330]
		object obj4 = 0;
		bool flag2 = obj4 == null;
		object obj5 = 4;
		object[] array = default;
		IndexOutOfRangeException ex2 = default;
		object obj6;
		if (!flag2)
		{
			nint num = (nint)array;
			// not recovered: Unmanaged memory load: [v254 @ X8_v29 (Il2CppClass<System.Object[]>)+40]
			obj5 = 0;
			// not recovered: Method not found @1833984
			bool flag3 = ex2 == null;
			// not recovered: Unmanaged memory load: [v254 @ X8_v29 (Il2CppClass<System.Object[]>)+40]
			obj6 = 0;
			if (flag3)
			{
				goto IL_04d3;
			}
		}
		if (array.Length != 0)
		{
			obj5 = obj4;
			object obj7 = array + 32;
			obj7 = obj4;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE3790]
			object obj8 = 0;
			if (obj8 != null)
			{
				nint num2 = (nint)array;
				// not recovered: Unmanaged memory load: [v319 @ X8_v28 (Il2CppClass<System.Object[]>)+40]
				obj5 = 0;
				// not recovered: Method not found @1833984
				bool flag4 = ex2 == null;
				// not recovered: Unmanaged memory load: [v319 @ X8_v28 (Il2CppClass<System.Object[]>)+40]
				obj6 = 0;
				if (flag4)
				{
					goto IL_04d3;
				}
			}
			object obj9 = array.Length & 0xFFFFFFFEL;
			if (obj9 != null)
			{
				obj5 = obj8;
				object obj10 = array + 40;
				obj10 = obj8;
				// not recovered: Method not found @1833880
				if (data.ClientData__BackingField != null)
				{
					nint num3 = (nint)array;
					// not recovered: Unmanaged memory load: [v320 @ X8_v27 (Il2CppClass<System.Object[]>)+40]
					obj5 = 0;
					// not recovered: Method not found @1833984
					bool flag5 = ex2 == null;
					// not recovered: Unmanaged memory load: [v320 @ X8_v27 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					if (flag5)
					{
						goto IL_04d3;
					}
				}
				bool flag6 = array.Length < 2;
				object obj11 = !flag6;
				object obj12 = array.Length - 2;
				bool flag7 = obj12 == null;
				object obj13 = ~obj11;
				object obj14 = obj13 | flag7;
				if (obj14 == null)
				{
					object obj15 = array + 48;
					obj15 = data.ClientData__BackingField;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj16 = 0;
					// not recovered: Method not found @1833988
					object obj17 = default;
					bool flag8 = obj17 == null;
					object obj18 = default;
					obj5 = (object)(&obj18);
					if (!flag8)
					{
						nint num4 = (nint)array;
						// not recovered: Unmanaged memory load: [v321 @ X8_v26 (Il2CppClass<System.Object[]>)+40]
						obj5 = 0;
						// not recovered: Method not found @1833984
						bool flag9 = ex2 == null;
						// not recovered: Unmanaged memory load: [v321 @ X8_v26 (Il2CppClass<System.Object[]>)+40]
						obj6 = 0;
						if (flag9)
						{
							goto IL_04d3;
						}
					}
					object obj19 = array.Length & 0xFFFFFFFCL;
					if (obj19 != null)
					{
						object obj20 = array + 56;
						obj20 = obj17;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE3740]
						object format = 0;
						string message = string.Format((string)format, array);
						Debug.LogError(message);
						return;
					}
				}
			}
		}
		ex2 = new IndexOutOfRangeException();
		obj6 = obj5;
		goto IL_04d3;
		IL_04d3:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60001DD")]
	[Address(RVA = "0x1C155C0", Offset = "0x1C115C0", Length = "0x1CC")]
	public unsafe void RegisterPlayer(string sessionName, ProductUserId userIdToRegister)
	{
		// not recovered: Unmanaged memory load: [3CE2350]
		object obj = 0;
		Utf8String utf8String = sessionName;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = default;
		if (obj2 != null)
		{
			object obj3 = obj2 + 32;
			obj3 = userIdToRegister;
			// not recovered: Method not found @1833880
			RegisterPlayersOptions options = default;
			object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v174 @ X0_v25+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v98 @ X8_v12+38]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [3CE3570]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [3CE3568]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v98 @ X8_v12+38]
					SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
					OnRegisterPlayersCallback completionDelegate = new OnRegisterPlayersCallback(this, (IntPtr)obj9);
					if ((object)sessionsInterface != null)
					{
						sessionsInterface.RegisterPlayers(ref options, sessionName, completionDelegate);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60001DE")]
	[Address(RVA = "0x1C1987C", Offset = "0x1C1587C", Length = "0x194")]
	public unsafe void RegisterPlayers(string sessionName, ProductUserId[] userIdsToRegister)
	{
		if (userIdsToRegister.Length != 0)
		{
			Utf8String utf8String = sessionName;
			// not recovered: Method not found @1833880
			RegisterPlayersOptions options = default;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v166 @ X0_v19+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CE3570]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CE3568]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v74 @ X8_v13+38]
			SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
			OnRegisterPlayersCallback completionDelegate = new OnRegisterPlayersCallback(this, (IntPtr)obj6);
			sessionsInterface.RegisterPlayers(ref options, sessionName, completionDelegate);
		}
	}

	[Token(Token = "0x60001DF")]
	[Address(RVA = "0x1C19A10", Offset = "0x1C15A10", Length = "0x148")]
	private void OnRegisterCompleteCallback(ref RegisterPlayersCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE34C0]
			object format = 0;
			// not recovered: Unmanaged memory load: [3CE3330]
			object arg = 0;
			// not recovered: Unmanaged memory load: [3CE3798]
			object arg2 = 0;
			object arg3 = default;
			string message = string.Format((string)format, arg, arg2, arg3);
			Debug.LogError(message);
			return;
		}
		string text = (string)data.ClientData__BackingField;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj2 = 0;
			if (text == obj2)
			{
				RefreshSession((string)data.ClientData__BackingField);
				InformUsersOfRegistrationStatusChange((string)data.ClientData__BackingField);
			}
		}
	}

	[Token(Token = "0x60001E0")]
	[Address(RVA = "0x1C19DA4", Offset = "0x1C15DA4", Length = "0x1CC")]
	public unsafe void UnregisterPlayer(string sessionName, ProductUserId userIdToUnRegister)
	{
		// not recovered: Unmanaged memory load: [3CE2350]
		object obj = 0;
		Utf8String utf8String = sessionName;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = default;
		if (obj2 != null)
		{
			object obj3 = obj2 + 32;
			obj3 = userIdToUnRegister;
			// not recovered: Method not found @1833880
			UnregisterPlayersOptions options = default;
			object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v174 @ X0_v25+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v98 @ X8_v12+38]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [3CE37A8]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [3CE37A0]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v98 @ X8_v12+38]
					SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
					OnUnregisterPlayersCallback completionDelegate = new OnUnregisterPlayersCallback(this, (IntPtr)obj9);
					if ((object)sessionsInterface != null)
					{
						sessionsInterface.UnregisterPlayers(ref options, sessionName, completionDelegate);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60001E1")]
	[Address(RVA = "0x1C19F70", Offset = "0x1C15F70", Length = "0x194")]
	public unsafe void UnregisterPlayers(string sessionName, ProductUserId[] userIdsToUnRegister)
	{
		if (userIdsToUnRegister.Length != 0)
		{
			Utf8String utf8String = sessionName;
			// not recovered: Method not found @1833880
			UnregisterPlayersOptions options = default;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v166 @ X0_v19+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CE37A8]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CE37A0]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v74 @ X8_v13+38]
			SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
			OnUnregisterPlayersCallback completionDelegate = new OnUnregisterPlayersCallback(this, (IntPtr)obj6);
			sessionsInterface.UnregisterPlayers(ref options, sessionName, completionDelegate);
		}
	}

	[Token(Token = "0x60001E2")]
	[Address(RVA = "0x1C1A104", Offset = "0x1C16104", Length = "0x148")]
	private void OnUnregisterCompleteCallback(ref UnregisterPlayersCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE34C0]
			object format = 0;
			// not recovered: Unmanaged memory load: [3CE3330]
			object arg = 0;
			// not recovered: Unmanaged memory load: [3CE37B0]
			object arg2 = 0;
			object arg3 = default;
			string message = string.Format((string)format, arg, arg2, arg3);
			Debug.LogError(message);
			return;
		}
		string text = (string)data.ClientData__BackingField;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj2 = 0;
			if (text == obj2)
			{
				RefreshSession((string)data.ClientData__BackingField);
				InformUsersOfRegistrationStatusChange((string)data.ClientData__BackingField);
			}
		}
	}

	[Token(Token = "0x60001E3")]
	[Address(RVA = "0x1C1A24C", Offset = "0x1C1624C", Length = "0xB9C")]
	public unsafe bool ModifySession(Session session, Action callback = null)
	{
		SessionsInterface sessionsInterface;
		object obj4;
		System.__Canon value;
		SessionModification outSessionModificationHandle;
		object message;
		object format2;
		List<System.__Canon>.Enumerator enumerator;
		nint num;
		Action action;
		Session session2;
		if (session != null)
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag = instance == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			action = callback;
			session2 = session;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v572 @ X0_v25+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v395 @ X8_v20+38]
				bool flag2 = (nint)0 == 0;
				enumerator = (List<System.__Canon>.Enumerator)0;
				action = callback;
				session2 = session;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [v395 @ X8_v20+38]
					sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
					if (sessionsInterface == null)
					{
						// not recovered: Unmanaged memory load: [3CE3808]
						obj4 = 0;
						goto IL_12b3;
					}
					bool flag3 = CurrentSessions == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					action = null;
					session2 = null;
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [3CE3580]
						object obj5 = 0;
						num = (nint)obj5;
						if (!((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).TryGetValue((System.__Canon)(object)session.Name, out value))
						{
							// not recovered: Unmanaged memory load: [3CE3810]
							obj4 = 0;
							goto IL_12b3;
						}
						Utf8String utf8String = session.Name;
						// not recovered: Method not found @1833880
						bool flag4 = (object)sessionsInterface == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						action = (Action)(&value);
						session2 = (Session)(object)utf8String;
						if (!flag4)
						{
							UpdateSessionModificationOptions options = default;
							if (sessionsInterface.UpdateSessionModification(ref options, out outSessionModificationHandle) != Result.Success)
							{
								// not recovered: Unmanaged memory load: [3CD87B0]
								object obj6 = 0;
								// not recovered: Method not found @1833988
								// not recovered: Unmanaged memory load: [3CE37E0]
								object format = 0;
								// not recovered: Unmanaged memory load: [3CE3330]
								object arg = 0;
								// not recovered: Unmanaged memory load: [3CE3800]
								object arg2 = 0;
								object arg3 = default;
								string text = string.Format((string)format, arg, arg2, arg3);
								message = text;
								goto IL_12c0;
							}
							bool flag5 = value == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							num = unchecked((nint)null);
							action = (Action)(&outSessionModificationHandle);
							session2 = (Session)(&options);
							if (!flag5)
							{
								uint maxPlayers = session.MaxPlayers;
								// not recovered: Unmanaged memory load: [v112 @ stack_-68_v8 (System.__Canon)+28]
								bool flag6 = (nint)(int)maxPlayers == 0;
								action = (Action)(&outSessionModificationHandle);
								session2 = (Session)(&options);
								System.__Canon _Canon = value;
								if (flag6)
								{
									goto IL_12ce;
								}
								bool flag7 = (object)outSessionModificationHandle == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								num = unchecked((nint)null);
								action = (Action)(&outSessionModificationHandle);
								session2 = (Session)(&options);
								if (!flag7)
								{
									SessionModificationSetMaxPlayersOptions options2 = default;
									if (outSessionModificationHandle.SetMaxPlayers(ref options2) != Result.Success)
									{
										// not recovered: Unmanaged memory load: [3CD87B0]
										object obj7 = 0;
										// not recovered: Method not found @1833988
										// not recovered: Unmanaged memory load: [3CE37F8]
										format2 = 0;
										goto IL_12f7;
									}
									bool flag8 = value == null;
									enumerator = (List<System.__Canon>.Enumerator)0;
									num = unchecked((nint)null);
									action = null;
									session2 = (Session)(&options2);
									if (!flag8)
									{
										_ = session.MaxPlayers;
										action = null;
										session2 = (Session)(&options2);
										_Canon = value;
										goto IL_12ce;
									}
								}
							}
						}
					}
				}
			}
			goto IL_1259;
		}
		// not recovered: Unmanaged memory load: [3CE37F0]
		obj4 = 0;
		goto IL_12b3;
		IL_12b3:
		message = obj4;
		goto IL_12c0;
		IL_140a:
		bool allowJoinInProgress = session.AllowJoinInProgress;
		// not recovered: Unmanaged memory load: [v956 @ X8_v38 (System.__Canon)+30]
		if ((nint)(allowJoinInProgress ? 1 : 0) != 0)
		{
			bool flag9 = (object)outSessionModificationHandle == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			num = unchecked((nint)null);
			if (!flag9)
			{
				SessionModificationSetJoinInProgressAllowedOptions options3 = default;
				if (outSessionModificationHandle.SetJoinInProgressAllowed(ref options3) != Result.Success)
				{
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj8 = 0;
					// not recovered: Method not found @1833988
					// not recovered: Unmanaged memory load: [3CE3538]
					format2 = 0;
					goto IL_12f7;
				}
				bool flag10 = value == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				num = unchecked((nint)null);
				action = null;
				session2 = (Session)(&options3);
				if (!flag10)
				{
					_ = session.AllowJoinInProgress;
					action = null;
					session2 = (Session)(&options3);
					goto IL_1335;
				}
			}
			goto IL_1259;
		}
		goto IL_1335;
		IL_12f7:
		// not recovered: Unmanaged memory load: [3CE3330]
		object arg4 = 0;
		// not recovered: Unmanaged memory load: [3CE3800]
		object obj9 = 0;
		object obj10 = default;
		string message2 = string.Format((string)format2, arg4, obj9, obj10);
		Debug.LogError(message2);
		bool flag11 = (object)outSessionModificationHandle == null;
		enumerator = (List<System.__Canon>.Enumerator)0;
		object obj11 = 0;
		num = (nint)obj10;
		action = (Action)obj9;
		session2 = null;
		if (!flag11)
		{
			outSessionModificationHandle.Release();
			goto IL_026c;
		}
		goto IL_1259;
		IL_1335:
		bool flag12 = session.Attributes == null;
		enumerator = (List<System.__Canon>.Enumerator)0;
		num = unchecked((nint)null);
		NullReferenceException ex17;
		if (!flag12)
		{
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)session.Attributes).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CE37D8]
			object obj12 = 0;
			SessionModificationAddAttributeOptions sessionModificationAddAttributeOptions = default;
			object obj13 = (nint)(&sessionModificationAddAttributeOptions) | (nint)8;
			// not recovered: Unmanaged memory load: [3CE37C0]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [3CE37D0]
			object obj15 = 0;
			AttributeDataValue attributeDataValue = (AttributeDataValue)0;
			List<System.__Canon>.Enumerator enumerator3 = default;
			enumerator = enumerator3;
			num = unchecked((nint)null);
			List<System.__Canon>.Enumerator enumerator4 = default;
			object obj18 = default;
			bool? flag23 = default;
			object obj31 = default;
			SessionModificationAddAttributeOptions options4 = default;
			object[] array = default;
			object obj45 = default;
			UpdateSessionOptions options5 = default;
			while (true)
			{
				bool flag13 = enumerator4.MoveNext();
				bool flag14 = !flag13;
				session2 = null;
				object obj19;
				Predicate<System.__Canon> predicate2;
				Utf8String utf8String3;
				if (!flag14)
				{
					object obj16 = new object();
					if (obj16 != null)
					{
						object obj17 = obj16 + 16;
						obj17 = obj18;
						// not recovered: Method not found @1833880
						bool flag15 = value == null;
						obj19 = obj18;
						if (!flag15)
						{
							Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj16, (IntPtr)obj15);
							// not recovered: Unmanaged memory load: [v112 @ stack_-68_v8 (System.__Canon)+40]
							bool flag16 = (nint)0 == 0;
							num = unchecked((nint)null);
							action = (Action)obj15;
							obj19 = obj16;
							if (flag16)
							{
								goto IL_0fb1;
							}
							// not recovered: Unmanaged memory load: [v112 @ stack_-68_v8 (System.__Canon)+40]
							System.__Canon _Canon2 = ((List<System.__Canon>)0).Find(predicate);
							object obj20 = obj17;
							if (_Canon2 != null)
							{
								bool flag17 = _Canon2 == obj17;
								num = unchecked((nint)null);
								action = null;
								if (flag17)
								{
									continue;
								}
							}
							bool flag18 = obj17 == null;
							num = unchecked((nint)null);
							action = null;
							predicate2 = predicate;
							if (flag18)
							{
								goto IL_0ff1;
							}
							// not recovered: Unmanaged memory load: [v1078 @ X8_v74+18]
							Utf8String utf8String2 = (string)0;
							// not recovered: Method not found @1833880
							object obj21 = obj17;
							bool flag19 = obj17 == null;
							num = unchecked((nint)null);
							action = null;
							predicate2 = (Predicate<System.__Canon>)(object)utf8String2;
							if (flag19)
							{
								goto IL_0fe3;
							}
							// not recovered: Unmanaged memory load: [v1312 @ X8_v75+10]
							if ((nint)0 <= (nint)1)
							{
								// not recovered: Unmanaged memory load: [v1312 @ X8_v75+10]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v1312 @ X8_v75+10]
									bool flag20 = (nint)0 != 1;
									num = unchecked((nint)null);
									if (!flag20)
									{
										object obj22 = obj17;
										bool flag21 = obj17 == null;
										enumerator = (List<System.__Canon>.Enumerator)0;
										num = unchecked((nint)null);
										action = null;
										utf8String3 = utf8String2;
										if (flag21)
										{
											goto IL_105b;
										}
										// not recovered: Unmanaged memory load: [v1723 @ X8_v104+20]
										attributeDataValue.AsInt64 = (long?)(object)0;
										obj13 = attributeDataValue;
										_ = 0;
										_ = 0;
										_ = 0;
										object obj23 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sessionModificationAddAttributeOptions, 48));
										// not recovered: Method not found @1833880
										num = unchecked((nint)null);
									}
								}
								else
								{
									object obj24 = obj17;
									bool flag22 = obj17 == null;
									enumerator = (List<System.__Canon>.Enumerator)0;
									num = unchecked((nint)null);
									action = null;
									predicate2 = (Predicate<System.__Canon>)(object)utf8String2;
									if (flag22)
									{
										goto IL_1029;
									}
									object obj25 = (Nullable)flag23 & -65536;
									// not recovered: Unmanaged memory load: [v1546 @ X8_v100+40]
									flag23 = (attributeDataValue.AsBool = (bool?)(object)(obj25 | 0));
									obj13 = attributeDataValue;
									_ = 0;
									_ = 0;
									_ = 0;
									object obj26 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sessionModificationAddAttributeOptions, 48));
									// not recovered: Method not found @1833880
									num = unchecked((nint)null);
								}
							}
							else
							{
								// not recovered: Unmanaged memory load: [v1312 @ X8_v75+10]
								if ((nint)0 != 2)
								{
									// not recovered: Unmanaged memory load: [v1312 @ X8_v75+10]
									bool flag25 = (nint)0 != 3;
									num = unchecked((nint)null);
									if (!flag25)
									{
										object obj27 = obj17;
										bool flag26 = obj17 == null;
										enumerator = (List<System.__Canon>.Enumerator)0;
										num = unchecked((nint)null);
										action = null;
										utf8String3 = utf8String2;
										if (flag26)
										{
											goto IL_103f;
										}
										// not recovered: Unmanaged memory load: [v1606 @ X8_v97+48]
										Utf8String asUtf = (string)0;
										attributeDataValue.AsUtf8 = asUtf;
										obj13 = attributeDataValue;
										_ = 0;
										_ = 0;
										_ = 0;
										object obj28 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sessionModificationAddAttributeOptions, 48));
										// not recovered: Method not found @1833880
										num = unchecked((nint)null);
									}
								}
								else
								{
									object obj29 = obj17;
									bool flag27 = obj17 == null;
									enumerator = (List<System.__Canon>.Enumerator)0;
									num = unchecked((nint)null);
									action = null;
									utf8String3 = utf8String2;
									if (flag27)
									{
										goto IL_104d;
									}
									// not recovered: Unmanaged memory load: [v1664 @ X8_v94+30]
									attributeDataValue.AsDouble = (double?)(object)0;
									obj13 = attributeDataValue;
									_ = 0;
									_ = 0;
									_ = 0;
									object obj30 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sessionModificationAddAttributeOptions, 48));
									// not recovered: Method not found @1833880
									num = unchecked((nint)null);
								}
							}
							AttributeData? attributeData = (AttributeData)(&obj31);
							// not recovered: Method not found @3AE3D60
							object obj32 = (nint)(&options4) | (nint)8;
							// not recovered: Method not found @1833880
							bool flag28 = obj17 == null;
							SessionModificationAddAttributeOptions sessionModificationAddAttributeOptions2 = (SessionModificationAddAttributeOptions)0;
							SessionModificationAddAttributeOptions sessionModificationAddAttributeOptions3 = (SessionModificationAddAttributeOptions)0;
							enumerator = (List<System.__Canon>.Enumerator)0;
							action = (Action)72;
							obj19 = null;
							if (flag28)
							{
								goto IL_0fcd;
							}
							bool flag29 = (object)outSessionModificationHandle == null;
							sessionModificationAddAttributeOptions2 = (SessionModificationAddAttributeOptions)0;
							sessionModificationAddAttributeOptions3 = (SessionModificationAddAttributeOptions)0;
							enumerator = (List<System.__Canon>.Enumerator)0;
							action = (Action)72;
							obj19 = null;
							if (flag29)
							{
								goto IL_0fbf;
							}
							Result result = outSessionModificationHandle.AddAttribute(ref options4);
							bool flag30 = result == Result.Success;
							object obj33 = !flag30;
							if (obj33 == null)
							{
								object obj34 = obj17;
								bool flag31 = obj17 == null;
								sessionModificationAddAttributeOptions2 = (SessionModificationAddAttributeOptions)0;
								sessionModificationAddAttributeOptions3 = (SessionModificationAddAttributeOptions)0;
								enumerator = (List<System.__Canon>.Enumerator)0;
								action = null;
								predicate2 = (Predicate<System.__Canon>)(&options4);
								if (!flag31)
								{
									bool flag32 = _Canon2 == null;
									sessionModificationAddAttributeOptions2 = (SessionModificationAddAttributeOptions)0;
									sessionModificationAddAttributeOptions3 = (SessionModificationAddAttributeOptions)0;
									enumerator = (List<System.__Canon>.Enumerator)0;
									action = null;
									predicate2 = (Predicate<System.__Canon>)(&options4);
									if (flag32)
									{
										goto IL_0fff;
									}
									// not recovered: Unmanaged memory load: [v1400 @ X8_v91+48]
									predicate2 = (Predicate<System.__Canon>)0;
									object obj35 = _Canon2 + 72;
									// not recovered: Unmanaged memory load: [v1400 @ X8_v91+48]
									obj35 = 0;
									// not recovered: Method not found @1833880
									object obj36 = obj17;
									bool flag33 = obj17 == null;
									sessionModificationAddAttributeOptions2 = (SessionModificationAddAttributeOptions)0;
									sessionModificationAddAttributeOptions3 = (SessionModificationAddAttributeOptions)0;
									enumerator = (List<System.__Canon>.Enumerator)0;
									action = null;
									if (!flag33)
									{
										// not recovered: Unmanaged memory load: [v1445 @ X8_v92+50]
										_ = 0;
										sessionModificationAddAttributeOptions2 = (SessionModificationAddAttributeOptions)0;
										sessionModificationAddAttributeOptions3 = (SessionModificationAddAttributeOptions)0;
										enumerator = (List<System.__Canon>.Enumerator)0;
										action = null;
										continue;
									}
									goto IL_100d;
								}
								goto IL_101b;
							}
							// not recovered: Unmanaged memory load: [3CD4F58]
							object obj37 = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							bool flag34 = array == null;
							sessionModificationAddAttributeOptions2 = (SessionModificationAddAttributeOptions)0;
							sessionModificationAddAttributeOptions3 = (SessionModificationAddAttributeOptions)0;
							enumerator = (List<System.__Canon>.Enumerator)0;
							action = null;
							utf8String3 = (Utf8String)4;
							if (flag34)
							{
								goto IL_1069;
							}
							// not recovered: Unmanaged memory load: [3CE3330]
							object obj38 = 0;
							// not recovered: Method not found @15D4A90
							// not recovered: Method not found @15D4AC4
							// not recovered: Unmanaged memory load: [3CE3800]
							object obj39 = 0;
							// not recovered: Method not found @15D4A90
							action = (Action)obj39;
							// not recovered: Method not found @15D4AC4
							object obj40 = obj17;
							bool flag35 = obj17 == null;
							sessionModificationAddAttributeOptions2 = (SessionModificationAddAttributeOptions)0;
							sessionModificationAddAttributeOptions3 = (SessionModificationAddAttributeOptions)0;
							enumerator = (List<System.__Canon>.Enumerator)0;
							utf8String3 = (Utf8String)1;
							if (flag35)
							{
								goto IL_1077;
							}
							// not recovered: Method not found @15D4A90
							// not recovered: Method not found @15D4AC4
							// not recovered: Unmanaged memory load: [3CD87B0]
							object obj41 = 0;
							// not recovered: Method not found @1833988
							// not recovered: Method not found @15D4A90
							// not recovered: Method not found @15D4AC4
							// not recovered: Unmanaged memory load: [3CE3540]
							object format3 = 0;
							string message3 = string.Format((string)format3, array);
							Debug.LogError(message3);
							bool flag36 = (object)outSessionModificationHandle == null;
							sessionModificationAddAttributeOptions2 = (SessionModificationAddAttributeOptions)0;
							sessionModificationAddAttributeOptions3 = (SessionModificationAddAttributeOptions)0;
							enumerator = (List<System.__Canon>.Enumerator)0;
							action = null;
							session2 = null;
							if (!flag36)
							{
								break;
							}
							goto IL_108d;
						}
					}
					else
					{
						NullReferenceException ex = new NullReferenceException();
						obj19 = null;
					}
					NullReferenceException ex2 = new NullReferenceException();
					goto IL_0fb1;
				}
				goto IL_1122;
				IL_0ff1:
				NullReferenceException ex3 = new NullReferenceException();
				goto IL_0fff;
				IL_0fe3:
				NullReferenceException ex4 = new NullReferenceException();
				goto IL_0ff1;
				IL_1077:
				NullReferenceException ex5 = new NullReferenceException();
				session2 = (Session)(object)utf8String3;
				goto IL_108d;
				IL_101b:
				NullReferenceException ex6 = new NullReferenceException();
				goto IL_1029;
				IL_103f:
				NullReferenceException ex7 = new NullReferenceException();
				goto IL_104d;
				IL_1029:
				NullReferenceException ex8 = new NullReferenceException();
				utf8String3 = (Utf8String)(object)predicate2;
				goto IL_103f;
				IL_105b:
				NullReferenceException ex9 = new NullReferenceException();
				goto IL_1069;
				IL_1069:
				NullReferenceException ex10 = new NullReferenceException();
				goto IL_1077;
				IL_104d:
				NullReferenceException ex11 = new NullReferenceException();
				goto IL_105b;
				IL_1122:
				// not recovered: Method not found @15D4A5C
				object obj42;
				if (callback != null)
				{
					bool flag37 = UIOnSessionModified == null;
					obj42 = (object)(&enumerator4);
					if (flag37)
					{
						goto IL_1259;
					}
					// not recovered: Unmanaged memory load: [3CE37C8]
					object obj43 = 0;
					action = (Action)obj43;
					((Queue<System.__Canon>)(object)UIOnSessionModified).Enqueue((System.__Canon)(object)callback);
				}
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE34F0]
				object obj44 = 0;
				OnUpdateSessionCallback onUpdateSessionCallback = new OnUpdateSessionCallback(this, (IntPtr)obj45);
				// not recovered: Unmanaged memory load: [3CE37B8]
				obj45 = 0;
				sessionsInterface.UpdateSession(ref options5, null, onUpdateSessionCallback);
				session.UpdateInProgress = true;
				bool flag38 = (object)outSessionModificationHandle == null;
				obj42 = (object)(&enumerator4);
				obj11 = 0;
				num = (nint)onUpdateSessionCallback;
				action = null;
				session2 = (Session)(&options5);
				if (!flag38)
				{
					outSessionModificationHandle.Release();
					return true;
				}
				goto IL_1259;
				IL_0fff:
				NullReferenceException ex12 = new NullReferenceException();
				goto IL_100d;
				IL_0fb1:
				NullReferenceException ex13 = new NullReferenceException();
				goto IL_0fbf;
				IL_100d:
				NullReferenceException ex14 = new NullReferenceException();
				goto IL_101b;
				IL_0fbf:
				NullReferenceException ex15 = new NullReferenceException();
				goto IL_0fcd;
				IL_108d:
				NullReferenceException ex16 = new NullReferenceException();
				if ((nint)session2 == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
				}
				else
				{
					bool flag39 = (nint)session2 != 1;
					obj42 = (object)(&enumerator4);
					ex17 = ex16;
					if (flag39)
					{
						goto IL_1394;
					}
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
				}
				goto IL_1122;
				IL_0fcd:
				NullReferenceException ex18 = new NullReferenceException();
				predicate2 = (Predicate<System.__Canon>)obj19;
				goto IL_0fe3;
			}
			outSessionModificationHandle.Release();
			// not recovered: Method not found @15D4A5C
			goto IL_026c;
		}
		goto IL_1259;
		IL_1394:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_12ce:
		OnlineSessionPermissionLevel permissionLevel = session.PermissionLevel;
		// not recovered: Unmanaged memory load: [v956 @ X8_v38 (System.__Canon)+34]
		if ((nint)permissionLevel != (nint)0)
		{
			bool flag40 = (object)outSessionModificationHandle == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			num = unchecked((nint)null);
			if (!flag40)
			{
				SessionModificationSetPermissionLevelOptions options6 = default;
				if (outSessionModificationHandle.SetPermissionLevel(ref options6) != Result.Success)
				{
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj46 = 0;
					// not recovered: Method not found @1833988
					// not recovered: Unmanaged memory load: [3CE37E8]
					format2 = 0;
					goto IL_12f7;
				}
				bool flag41 = value == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				num = unchecked((nint)null);
				action = null;
				session2 = (Session)(&options6);
				if (!flag41)
				{
					_ = session.PermissionLevel;
					action = null;
					session2 = (Session)(&options6);
					System.__Canon _Canon = value;
					goto IL_140a;
				}
			}
			goto IL_1259;
		}
		goto IL_140a;
		IL_026c:
		return false;
		IL_1259:
		NullReferenceException ex19 = new NullReferenceException();
		ex17 = ex19;
		goto IL_1394;
		IL_12c0:
		Debug.LogError(message);
		goto IL_026c;
	}

	[Token(Token = "0x60001E4")]
	[Address(RVA = "0x1C1ADF0", Offset = "0x1C16DF0", Length = "0x200")]
	private void OnUpdateSessionCompleteCallback(ref UpdateSessionCallbackInfo data)
	{
		object arg3 = default;
		while (data.ResultCode__BackingField.IsOperationComplete())
		{
			if (data.ResultCode__BackingField != Result.Success)
			{
				string sessionName = data.SessionName__BackingField;
				string sessionId = data.SessionId__BackingField;
				OnSessionUpdateFinished(success: false, sessionName, sessionId);
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj = 0;
				// not recovered: Method not found @1833988
				// not recovered: Unmanaged memory load: [3CE34C0]
				object format = 0;
				// not recovered: Unmanaged memory load: [3CE3330]
				object arg = 0;
				// not recovered: Unmanaged memory load: [3CE3820]
				object arg2 = 0;
				string message = string.Format((string)format, arg, arg2, arg3);
				Debug.LogError(message);
				break;
			}
			string sessionName2 = data.SessionName__BackingField;
			string sessionId2 = data.SessionId__BackingField;
			OnSessionUpdateFinished(success: true, sessionName2, sessionId2);
			Queue<System.__Canon> uIOnSessionModified = (Queue<System.__Canon>)(object)UIOnSessionModified;
			if (uIOnSessionModified._size < 1)
			{
				break;
			}
			System.__Canon _Canon = uIOnSessionModified.Dequeue();
			// not recovered: Unmanaged memory load: [v226 @ X0_v15 (System.__Canon)+40]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v226 @ X0_v15 (System.__Canon)+28]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v226 @ X0_v15 (System.__Canon)+18]
			object obj4 = 0;
			// not recovered: Indirect jump: v154 @ X2_v3 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x60001E5")]
	[Address(RVA = "0x1C1578C", Offset = "0x1C1178C", Length = "0x13C")]
	private void OnSessionUpdateFinished(bool success, string sessionName, string sessionId, bool removeSessionOnFailure = false)
	{
		// not recovered: Unmanaged memory load: [3CE3580]
		object obj = 0;
		if (((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).TryGetValue((System.__Canon)(object)sessionName, out System.__Canon value))
		{
			object obj2 = value + 16;
			obj2 = sessionName;
			// not recovered: Method not found @1833880
			((Session)(object)value).InitActiveSession();
			_ = 0;
			if (success)
			{
				object obj3 = value + 24;
				obj3 = sessionId;
				// not recovered: Method not found @1833880
			}
			else if (removeSessionOnFailure)
			{
				bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)CurrentSessions).Remove((System.__Canon)(object)sessionName);
			}
			// not recovered: Unmanaged memory load: [3CE33C0]
			object messageDetail = 0;
			// not recovered: Unmanaged memory load: [3CD4A78]
			object additionalPayload = 0;
			InformSessionMembers(sessionName, (string)messageDetail, (string)additionalPayload);
			if (OnPresenceChange != null)
			{
				OnPresenceChange.Invoke();
			}
		}
	}

	[Token(Token = "0x60001E6")]
	[Address(RVA = "0x1C12FCC", Offset = "0x1C0EFCC", Length = "0x220")]
	public void SubscribeToGameInvites()
	{
		if (~(subscribtedToGameInvites ? 1u : 0u) == 0)
		{
			// not recovered: Unmanaged memory load: [3CE3448]
			object message = 0;
			Debug.LogWarning(message);
			return;
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		SessionsInterface eOSSessionsInterface = instance.GetEOSSessionsInterface();
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		PresenceInterface eOSPresenceInterface = instance2.GetEOSPresenceInterface();
		// not recovered: Unmanaged memory load: [3CE3440]
		object obj = 0;
		object obj2 = default;
		OnSessionInviteReceivedCallback notificationFn = new OnSessionInviteReceivedCallback(this, (IntPtr)obj2);
		// not recovered: Unmanaged memory load: [3CE3428]
		obj2 = 0;
		AddNotifySessionInviteReceivedOptions options = default;
		ulong sessionInviteNotificationHandle = eOSSessionsInterface.AddNotifySessionInviteReceived(ref options, null, notificationFn);
		// not recovered: Unmanaged memory load: [3CE3438]
		object obj3 = 0;
		SessionInviteNotificationHandle = sessionInviteNotificationHandle;
		object obj4 = default;
		OnSessionInviteAcceptedCallback notificationFn2 = new OnSessionInviteAcceptedCallback(this, (IntPtr)obj4);
		// not recovered: Unmanaged memory load: [3CE3420]
		obj4 = 0;
		AddNotifySessionInviteAcceptedOptions options2 = default;
		ulong sessionInviteAcceptedNotificationHandle = eOSSessionsInterface.AddNotifySessionInviteAccepted(ref options2, null, notificationFn2);
		// not recovered: Unmanaged memory load: [3CE3430]
		object obj5 = 0;
		SessionInviteAcceptedNotificationHandle = sessionInviteAcceptedNotificationHandle;
		object obj6 = default;
		OnJoinSessionAcceptedCallback notificationFn3 = new OnJoinSessionAcceptedCallback(this, (IntPtr)obj6);
		// not recovered: Unmanaged memory load: [3CE3418]
		obj6 = 0;
		AddNotifyJoinSessionAcceptedOptions options3 = default;
		ulong sessionJoinGameNotificationHandle = eOSSessionsInterface.AddNotifyJoinSessionAccepted(ref options3, null, notificationFn3);
		SessionJoinGameNotificationHandle = sessionJoinGameNotificationHandle;
		subscribtedToGameInvites = true;
	}

	[Token(Token = "0x60001E7")]
	[Address(RVA = "0x1C13AAC", Offset = "0x1C0FAAC", Length = "0x1BC")]
	public void UnsubscribeFromGameInvites()
	{
		if (~(subscribtedToGameInvites ? 1u : 0u) == 0)
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v139 @ X0_v14+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v104 @ X8_v16+38]
			SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v157 @ X0_v21+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v105 @ X8_v20+38]
			PresenceInterface presenceInterface = ((PlatformInterface)0).GetPresenceInterface();
			if (SessionInviteNotificationHandle != 0)
			{
				sessionsInterface.RemoveNotifySessionInviteReceived(SessionInviteNotificationHandle);
				SessionInviteNotificationHandle = 0uL;
			}
			if (SessionInviteAcceptedNotificationHandle != 0)
			{
				sessionsInterface.RemoveNotifySessionInviteAccepted(SessionInviteAcceptedNotificationHandle);
				SessionInviteAcceptedNotificationHandle = 0uL;
			}
			if (SessionJoinGameNotificationHandle != 0)
			{
				sessionsInterface.RemoveNotifyJoinSessionAccepted(SessionJoinGameNotificationHandle);
				SessionJoinGameNotificationHandle = 0uL;
			}
			subscribtedToGameInvites = false;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3480]
			object message = 0;
			Debug.LogWarning(message);
		}
	}

	[Token(Token = "0x60001E8")]
	[Address(RVA = "0x1C1AFF0", Offset = "0x1C16FF0", Length = "0x8")]
	public Dictionary<Session, SessionDetails> GetInvites()
	{
		return Invites;
	}

	[Token(Token = "0x60001E9")]
	[Address(RVA = "0x1C1AFF8", Offset = "0x1C16FF8", Length = "0x8")]
	public Session GetCurrentInvite()
	{
		return CurrentInvite;
	}

	[Token(Token = "0x60001EA")]
	[Address(RVA = "0x1C1B000", Offset = "0x1C17000", Length = "0x298")]
	public unsafe void InviteToSession(string sessionName, ProductUserId friendId)
	{
		object message;
		if (friendId.IsValid())
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v74 @ X0_v17+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v86 @ X8_v16+10]
			if (((ProductUserId)0).IsValid())
			{
				SendInviteOptions options = default;
				object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
				// not recovered: Method not found @1833880
				object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 16));
				// not recovered: Method not found @1833880
				Utf8String utf8String = sessionName;
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v243 @ X0_v37+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v88 @ X8_v28+38]
				SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
				// not recovered: Unmanaged memory load: [3CE3830]
				object obj8 = 0;
				object obj9 = default;
				OnSendInviteCallback completionDelegate = new OnSendInviteCallback(this, (IntPtr)obj9);
				// not recovered: Unmanaged memory load: [3CE3828]
				obj9 = 0;
				sessionsInterface.SendInvite(ref options, null, completionDelegate);
				return;
			}
			// not recovered: Unmanaged memory load: [3CE3838]
			message = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3840]
			message = 0;
		}
		Debug.LogError(message);
	}

	[Token(Token = "0x60001EB")]
	[Address(RVA = "0x1C1B298", Offset = "0x1C17298", Length = "0xF8")]
	private void OnSendInviteCompleteCallback(ref SendInviteCallbackInfo data)
	{
		if (data.ResultCode__BackingField.IsOperationComplete() && data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE34C0]
			object format = 0;
			// not recovered: Unmanaged memory load: [3CE3330]
			object arg = 0;
			// not recovered: Unmanaged memory load: [3CE3848]
			object arg2 = 0;
			object arg3 = default;
			string message = string.Format((string)format, arg, arg2, arg3);
			Debug.LogError(message);
		}
	}

	[Token(Token = "0x60001EC")]
	[Address(RVA = "0x1C1B390", Offset = "0x1C17390", Length = "0x94")]
	public void SetInviteSession(Session session, SessionDetails sessionDetails)
	{
		// not recovered: Unmanaged memory load: [3CE35E8]
		object obj = 0;
		((Dictionary<System.__Canon, System.__Canon>)(object)Invites).Add((System.__Canon)(object)session, (System.__Canon)(object)sessionDetails);
		object obj2 = this + 48;
		if (obj2 != null)
		{
			PopLobbyInvite();
			return;
		}
		obj2 = session;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60001ED")]
	[Address(RVA = "0x1C1B4F8", Offset = "0x1C174F8", Length = "0x11C")]
	public SessionDetails MakeSessionHandleByInviteId(string inviteId)
	{
		Utf8String utf8String = inviteId;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		if (instance != null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v95 @ X0_v16+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v79 @ X8_v9+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v79 @ X8_v9+38]
				SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
				if ((object)sessionsInterface != null)
				{
					CopySessionHandleByInviteIdOptions options = default;
					if (sessionsInterface.CopySessionHandleByInviteId(ref options, out var outSessionHandle) == Result.Success)
					{
						return outSessionHandle;
					}
					return null;
				}
			}
		}
		return (SessionDetails)(object)new NullReferenceException();
	}

	[Token(Token = "0x60001EE")]
	[Address(RVA = "0x1C1B614", Offset = "0x1C17614", Length = "0xD8")]
	public void AcceptLobbyInvite(bool invitePresenceToggled)
	{
		if (CurrentInvite != null && ((Dictionary<System.__Canon, System.__Canon>)(object)Invites).TryGetValue((System.__Canon)(object)CurrentInvite, out System.__Canon value))
		{
			JoinSession((SessionDetails)(object)value, invitePresenceToggled);
			PopLobbyInvite();
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3860]
			object message = 0;
			Debug.LogError(message);
		}
	}

	[Token(Token = "0x60001EF")]
	[Address(RVA = "0x1C1B6EC", Offset = "0x1C176EC", Length = "0x4")]
	public void DeclineLobbyInvite()
	{
		PopLobbyInvite();
	}

	[Token(Token = "0x60001F0")]
	[Address(RVA = "0x1C1B424", Offset = "0x1C17424", Length = "0xD4")]
	private void PopLobbyInvite()
	{
		object obj = this + 48;
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [3CE3850]
			object obj2 = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)Invites).Remove((System.__Canon)obj);
			obj = 0;
			// not recovered: Method not found @1833880
		}
		// not recovered: Method not found @26BEC84
		object obj3 = default;
		if ((nint)obj3 >= 1)
		{
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = ((Dictionary<System.__Canon, System.__Canon>)(object)Invites).GetEnumerator();
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
			bool flag2 = enumerator2.MoveNext();
			object obj4 = default;
			obj = obj4;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60001F1")]
	[Address(RVA = "0x1C1B6F0", Offset = "0x1C176F0", Length = "0x180")]
	public void OnSessionInviteReceivedListener(ref SessionInviteReceivedCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CE3868]
		object format = 0;
		// not recovered: Unmanaged memory load: [3CE3330]
		object arg = 0;
		// not recovered: Unmanaged memory load: [3CE3870]
		object arg2 = 0;
		string text = data.InviteId__BackingField;
		SessionDetails sessionDetails = ((EOSSessionsManager)(object)text).MakeSessionHandleByInviteId(text);
		bool flag = sessionDetails == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CE3320]
			object obj2 = 0;
			Session session = new Session();
			if (session.InitFromInfoOfSessionDetails(sessionDetails))
			{
				SetInviteSession(session, sessionDetails);
				return;
			}
		}
		string message = string.Format((string)format, arg, arg2, data.InviteId__BackingField);
		Debug.LogError(message);
	}

	[Token(Token = "0x60001F2")]
	[Address(RVA = "0x1C1B870", Offset = "0x1C17870", Length = "0x108")]
	public void OnSessionInviteAcceptedListener(ref SessionInviteAcceptedCallbackInfo data)
	{
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v87 @ X0_v12+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v71 @ X8_v8+38]
		SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
		CopySessionHandleByInviteIdOptions options = default;
		Result result = sessionsInterface.CopySessionHandleByInviteId(ref options, out var outSessionHandle);
		bool flag = result == Result.Success;
		object obj4 = !flag;
		if (obj4 == null)
		{
			JoinSession(outSessionHandle, presenceSession: true);
		}
	}

	[Token(Token = "0x60001F3")]
	[Address(RVA = "0x1C131EC", Offset = "0x1C0F1EC", Length = "0x3DC")]
	private unsafe void SubscribeToSessionMessageConnectionRequests()
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [3CE3408]
		object socketName = 0;
		SocketId socketId = default;
		socketId.SocketName = (string)socketName;
		_ = 0;
		_ = 0;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v243 @ X0_v13+98]
		object obj5 = 0;
		// not recovered: Method not found @1833880
		object obj6 = default;
		SocketId? socketId2 = (SocketId)(&obj6);
		object obj8 = default;
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj8, 24));
		_ = 0;
		_ = 0;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		object obj9 = obj3;
		// not recovered: Unmanaged memory load: [v328 @ X0_v23+98]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [3CD8928]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [3CE3450]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v215 @ X8_v14+38]
		P2PInterface p2PInterface = ((PlatformInterface)0).GetP2PInterface();
		OnIncomingConnectionRequestCallback connectionRequestHandler = new OnIncomingConnectionRequestCallback(this, (IntPtr)obj12);
		AddNotifyPeerConnectionRequestOptions options = default;
		ulong num = p2PInterface.AddNotifyPeerConnectionRequest(ref options, null, connectionRequestHandler);
		P2PSessionPeerRequestConnectionNotificationId__BackingField = num;
		_ = 0;
		_ = 0;
		EOSManager.EOSSingleton instance3 = EOSManager.Instance;
		object obj13 = obj3;
		// not recovered: Unmanaged memory load: [v354 @ X0_v34+98]
		object obj14 = 0;
		// not recovered: Method not found @1833880
		object obj15 = default;
		SocketId? socketId3 = (SocketId)(&obj15);
		object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 24));
		_ = 0;
		_ = 0;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance4 = EOSManager.Instance;
		object obj17 = obj3;
		// not recovered: Unmanaged memory load: [v384 @ X0_v44+98]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [3CD9C90]
		object obj19 = 0;
		// not recovered: Unmanaged memory load: [3CE3458]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [v218 @ X8_v24+38]
		P2PInterface p2PInterface2 = ((PlatformInterface)0).GetP2PInterface();
		OnRemoteConnectionClosedCallback connectionClosedHandler = new OnRemoteConnectionClosedCallback(this, (IntPtr)obj20);
		AddNotifyPeerConnectionClosedOptions options2 = default;
		ulong num2 = p2PInterface2.AddNotifyPeerConnectionClosed(ref options2, null, connectionClosedHandler);
		P2PSessionPeerDisconnectConnectionNotificationId__BackingField = num2;
	}

	[Token(Token = "0x60001F4")]
	[Address(RVA = "0x1C13C68", Offset = "0x1C0FC68", Length = "0x308")]
	private unsafe void UnsubscribeToSessionMessageConnectionRequests()
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj3 = 0;
		object obj6;
		object obj8;
		object obj9;
		if (P2PSessionPeerRequestConnectionNotificationId__BackingField != 0)
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v223 @ X0_v61+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v198 @ X8_v32+38]
			P2PInterface p2PInterface = ((PlatformInterface)0).GetP2PInterface();
			p2PInterface.RemoveNotifyPeerConnectionRequest(P2PSessionPeerRequestConnectionNotificationId__BackingField);
			P2PSessionPeerRequestConnectionNotificationId__BackingField = 0uL;
			obj6 = this + 144;
			bool flag = obj6 == null;
			object obj7 = !flag;
			if (obj7 == null)
			{
				obj8 = 0;
				goto IL_01e9;
			}
		}
		else
		{
			obj6 = this + 144;
			if (obj6 == null)
			{
				_ = 0;
				obj9 = 0;
				goto IL_0224;
			}
		}
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		object obj10 = obj3;
		// not recovered: Unmanaged memory load: [v288 @ X0_v43+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v199 @ X8_v24+38]
		P2PInterface p2PInterface2 = ((PlatformInterface)0).GetP2PInterface();
		p2PInterface2.RemoveNotifyPeerConnectionClosed((ulong)(long)obj6);
		obj6 = 0;
		obj8 = 0;
		goto IL_01e9;
		IL_01e9:
		_ = 0;
		obj9 = 0;
		goto IL_0224;
		IL_0224:
		EOSManager.EOSSingleton instance3 = EOSManager.Instance;
		object obj12 = obj3;
		// not recovered: Unmanaged memory load: [v291 @ X0_v7+98]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [3CE3408]
		object socketName = 0;
		// not recovered: Method not found @1833880
		SocketId socketId = default;
		socketId.SocketName = (string)socketName;
		object obj14 = default;
		SocketId? socketId2 = (SocketId)(&obj14);
		object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 24));
		_ = 0;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance4 = EOSManager.Instance;
		object obj16 = obj3;
		// not recovered: Unmanaged memory load: [v338 @ X0_v20+98]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v201 @ X8_v15+38]
		P2PInterface p2PInterface3 = ((PlatformInterface)0).GetP2PInterface();
		CloseConnectionsOptions options = default;
		Result result = p2PInterface3.CloseConnections(ref options);
	}

	[Token(Token = "0x60001F5")]
	[Address(RVA = "0x1C180D4", Offset = "0x1C140D4", Length = "0x54C")]
	private unsafe void InformSessionOwnerWithMessage(string localSessionName, string messageDetail, string additionalPayload = "")
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		obj = 0;
		_ = 0;
		object obj3;
		object obj4;
		string message;
		IndexOutOfRangeException ex = default;
		if (TryGetSession(localSessionName, out var session))
		{
			bool flag = session == null;
			string text = additionalPayload;
			string text2 = (string)(&session);
			string text3 = localSessionName;
			if (!flag)
			{
				if (session.ActiveSession == null)
				{
					// not recovered: Unmanaged memory load: [3CE36D8]
					obj3 = 0;
					// not recovered: Unmanaged memory load: [3CE36A8]
					obj4 = 0;
					goto IL_0972;
				}
				bool flag2 = (object)session.ActiveSession == null;
				text = additionalPayload;
				text2 = null;
				text3 = null;
				if (!flag2)
				{
					ActiveSessionCopyInfoOptions options = default;
					if (session.ActiveSession.CopyInfo(ref options, out var outActiveSessionInfo) != Result.Success)
					{
						// not recovered: Unmanaged memory load: [3CD4F58]
						object obj5 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						object[] array = default;
						bool flag3 = array == null;
						text = null;
						text2 = (string)(&outActiveSessionInfo);
						text3 = (string)4;
						if (!flag3)
						{
							// not recovered: Unmanaged memory load: [3CE3330]
							object obj6 = 0;
							bool flag4 = obj6 == null;
							string text4 = (string)4;
							if (!flag4)
							{
								nint num = (nint)array;
								// not recovered: Unmanaged memory load: [v266 @ X8_v50 (Il2CppClass<System.Object[]>)+40]
								text4 = (string)0;
								// not recovered: Method not found @1833984
								bool flag5 = ex == null;
								text = null;
								text2 = (string)(&outActiveSessionInfo);
								// not recovered: Unmanaged memory load: [v266 @ X8_v50 (Il2CppClass<System.Object[]>)+40]
								text3 = (string)0;
								if (flag5)
								{
									goto IL_08d6;
								}
							}
							bool flag6 = array.Length == 0;
							text = null;
							text2 = (string)(&outActiveSessionInfo);
							text3 = text4;
							if (!flag6)
							{
								string text5 = (string)obj6;
								object obj7 = array + 32;
								obj7 = obj6;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CE36B0]
								object obj8 = 0;
								if (obj8 != null)
								{
									nint num2 = (nint)array;
									// not recovered: Unmanaged memory load: [v267 @ X8_v49 (Il2CppClass<System.Object[]>)+40]
									text5 = (string)0;
									// not recovered: Method not found @1833984
									bool flag7 = ex == null;
									text = null;
									text2 = (string)(&outActiveSessionInfo);
									// not recovered: Unmanaged memory load: [v267 @ X8_v49 (Il2CppClass<System.Object[]>)+40]
									text3 = (string)0;
									if (flag7)
									{
										goto IL_08d6;
									}
								}
								object obj9 = array.Length & 0xFFFFFFFEL;
								bool flag8 = obj9 == null;
								text = null;
								text2 = (string)(&outActiveSessionInfo);
								text3 = text5;
								if (!flag8)
								{
									string text6 = (string)obj8;
									object obj10 = array + 40;
									obj10 = obj8;
									// not recovered: Method not found @1833880
									if (localSessionName != null)
									{
										nint num3 = (nint)array;
										// not recovered: Unmanaged memory load: [v268 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
										text6 = (string)0;
										// not recovered: Method not found @1833984
										bool flag9 = ex == null;
										text = null;
										text2 = (string)(&outActiveSessionInfo);
										// not recovered: Unmanaged memory load: [v268 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
										text3 = (string)0;
										if (flag9)
										{
											goto IL_08d6;
										}
									}
									bool flag10 = array.Length < 2;
									object obj11 = !flag10;
									object obj12 = array.Length - 2;
									bool flag11 = obj12 == null;
									object obj13 = ~obj11;
									object obj14 = obj13 | flag11;
									text = null;
									text2 = (string)(&outActiveSessionInfo);
									text3 = text6;
									if (obj14 == null)
									{
										object obj15 = array + 48;
										obj15 = localSessionName;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [3CD87B0]
										object obj16 = 0;
										// not recovered: Method not found @1833988
										object obj17 = default;
										bool flag12 = obj17 == null;
										object obj18 = default;
										string text7 = (string)(&obj18);
										if (!flag12)
										{
											nint num4 = (nint)array;
											// not recovered: Unmanaged memory load: [v269 @ X8_v47 (Il2CppClass<System.Object[]>)+40]
											text7 = (string)0;
											// not recovered: Method not found @1833984
											bool flag13 = ex == null;
											text = null;
											text2 = (string)(&outActiveSessionInfo);
											// not recovered: Unmanaged memory load: [v269 @ X8_v47 (Il2CppClass<System.Object[]>)+40]
											text3 = (string)0;
											if (flag13)
											{
												goto IL_08d6;
											}
										}
										object obj19 = array.Length & 0xFFFFFFFCL;
										bool flag14 = obj19 == null;
										text = null;
										text2 = (string)(&outActiveSessionInfo);
										text3 = text7;
										if (!flag14)
										{
											object obj20 = array + 56;
											obj20 = obj17;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CE36D0]
											object format = 0;
											message = string.Format((string)format, array);
											goto IL_05a5;
										}
									}
								}
							}
							goto IL_08c8;
						}
					}
					else
					{
						ActiveSessionInfo value = outActiveSessionInfo.Value;
						object obj21 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 24));
						// not recovered: Method not found @3AE3D60
						SessionDetailsInfo? sessionDetailsInfo = default;
						if ((SessionDetailsInfo)sessionDetailsInfo == (SessionDetailsInfo)(object)0)
						{
							// not recovered: Unmanaged memory load: [3CE36E0]
							object obj22 = 0;
							// not recovered: Unmanaged memory load: [3CE36C0]
							object obj23 = 0;
							message = (string)obj22 + localSessionName + (string)obj23;
							goto IL_05a5;
						}
						ActiveSessionInfo value2 = outActiveSessionInfo.Value;
						// not recovered: Method not found @3AE3D60
						object obj24 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 24));
						// not recovered: Method not found @3AE3D60
						SessionDetailsInfo value3 = sessionDetailsInfo.Value;
						ProductUserId productUserId = default;
						bool flag15 = (object)productUserId == null;
						text = null;
						text2 = (string)88;
						text3 = null;
						if (!flag15)
						{
							if (!productUserId.IsValid())
							{
								return;
							}
							EOSManager.EOSSingleton instance = EOSManager.Instance;
							bool flag16 = instance == null;
							text = null;
							text2 = (string)88;
							text3 = null;
							if (!flag16)
							{
								// not recovered: Unmanaged memory load: [3CD8890]
								object obj25 = 0;
								object obj26 = obj25;
								// not recovered: Unmanaged memory load: [v517 @ X0_v45+98]
								object obj27 = 0;
								// not recovered: Unmanaged memory load: [v128 @ X8_v24+10]
								bool flag17 = (nint)0 == 0;
								text = null;
								text2 = (string)88;
								text3 = null;
								if (!flag17)
								{
									// not recovered: Unmanaged memory load: [v128 @ X8_v24+10]
									bool flag18 = ((Handle)0).Equals(productUserId);
									bool flag19 = !flag18;
									object obj28 = !flag19;
									if (obj28 != null)
									{
										return;
									}
									// not recovered: Unmanaged memory load: [3CD4F58]
									object obj29 = 0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									bool flag20 = session == null;
									text = null;
									text2 = null;
									text3 = (string)4;
									if (!flag20)
									{
										object[] array2 = default;
										bool flag21 = array2 == null;
										text = null;
										text2 = null;
										text3 = (string)4;
										if (!flag21)
										{
											// not recovered: Method not found @15D4A90
											// not recovered: Method not found @15D4AC4
											EOSManager.EOSSingleton instance2 = EOSManager.Instance;
											bool flag22 = instance2 == null;
											text = null;
											text2 = session.Id;
											text3 = null;
											if (!flag22)
											{
												// not recovered: Method not found @1C23BD0
												// not recovered: Method not found @15D4A90
												// not recovered: Method not found @15D4AC4
												// not recovered: Method not found @15D4A90
												// not recovered: Method not found @15D4AC4
												// not recovered: Method not found @15D4A90
												// not recovered: Method not found @15D4AC4
												// not recovered: Unmanaged memory load: [3CE36C8]
												object format2 = 0;
												string text8 = string.Format((string)format2, array2);
												((EOSSessionsManager)(object)text8).SendP2PMessage(text8, productUserId);
												return;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_08c8;
		}
		// not recovered: Unmanaged memory load: [3CE36E8]
		obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE36B8]
		obj4 = 0;
		goto IL_0972;
		IL_08d6:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_08c8:
		ex = new IndexOutOfRangeException();
		goto IL_08d6;
		IL_0972:
		string message2 = (string)obj3 + localSessionName + (string)obj4;
		Debug.LogWarning(message2);
		return;
		IL_05a5:
		Debug.LogError(message);
	}

	[Token(Token = "0x60001F6")]
	[Address(RVA = "0x1C18DE4", Offset = "0x1C14DE4", Length = "0x618")]
	private unsafe void InformSessionMembers(string localSessionName, string messageDetail, string additionalPayload = "")
	{
		object obj;
		object obj2;
		string message;
		NullReferenceException ex = default;
		ActiveSessionInfo? activeSessionInfo;
		if (TryGetSession(localSessionName, out var session))
		{
			bool flag = session == null;
			string text = additionalPayload;
			ProductUserId productUserId = (ProductUserId)(&session);
			string text2 = localSessionName;
			if (!flag)
			{
				if (!session.DoesLocalUserOwnSession())
				{
					return;
				}
				bool flag2 = session == null;
				text = additionalPayload;
				productUserId = (ProductUserId)(&session);
				text2 = localSessionName;
				if (!flag2)
				{
					if (session.ActiveSession == null)
					{
						// not recovered: Unmanaged memory load: [3CE3770]
						obj = 0;
						// not recovered: Unmanaged memory load: [3CE36A8]
						obj2 = 0;
						goto IL_0a98;
					}
					bool flag3 = (object)session.ActiveSession == null;
					text = additionalPayload;
					productUserId = null;
					text2 = null;
					if (!flag3)
					{
						ActiveSessionCopyInfoOptions options = default;
						Result result = session.ActiveSession.CopyInfo(ref options, out var outActiveSessionInfo);
						Result result2 = default;
						if (result != Result.Success)
						{
							// not recovered: Unmanaged memory load: [3CD4F58]
							object obj3 = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							object[] array = default;
							bool flag4 = array == null;
							text = null;
							productUserId = (ProductUserId)(&outActiveSessionInfo);
							text2 = (string)4;
							if (!flag4)
							{
								// not recovered: Unmanaged memory load: [3CE3330]
								object obj4 = 0;
								bool flag5 = obj4 == null;
								string text3 = (string)4;
								if (!flag5)
								{
									nint num = (nint)array;
									// not recovered: Unmanaged memory load: [v555 @ X8_v54 (Il2CppClass<System.Object[]>)+40]
									text3 = (string)0;
									// not recovered: Method not found @1833984
									bool flag6 = ex == null;
									activeSessionInfo = (ActiveSessionInfo?)(object)0;
									text = null;
									productUserId = (ProductUserId)(&outActiveSessionInfo);
									// not recovered: Unmanaged memory load: [v555 @ X8_v54 (Il2CppClass<System.Object[]>)+40]
									text2 = (string)0;
									if (flag6)
									{
										goto IL_09f1;
									}
								}
								bool flag7 = array.Length == 0;
								text = null;
								productUserId = (ProductUserId)(&outActiveSessionInfo);
								text2 = text3;
								if (!flag7)
								{
									string text4 = (string)obj4;
									object obj5 = array + 32;
									obj5 = obj4;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [3CE3748]
									object obj6 = 0;
									if (obj6 != null)
									{
										nint num2 = (nint)array;
										// not recovered: Unmanaged memory load: [v556 @ X8_v53 (Il2CppClass<System.Object[]>)+40]
										text4 = (string)0;
										// not recovered: Method not found @1833984
										bool flag8 = ex == null;
										activeSessionInfo = (ActiveSessionInfo?)(object)0;
										text = null;
										productUserId = (ProductUserId)(&outActiveSessionInfo);
										// not recovered: Unmanaged memory load: [v556 @ X8_v53 (Il2CppClass<System.Object[]>)+40]
										text2 = (string)0;
										if (flag8)
										{
											goto IL_09f1;
										}
									}
									object obj7 = array.Length & 0xFFFFFFFEL;
									bool flag9 = obj7 == null;
									text = null;
									productUserId = (ProductUserId)(&outActiveSessionInfo);
									text2 = text4;
									if (!flag9)
									{
										string text5 = (string)obj6;
										object obj8 = array + 40;
										obj8 = obj6;
										// not recovered: Method not found @1833880
										if (localSessionName != null)
										{
											nint num3 = (nint)array;
											// not recovered: Unmanaged memory load: [v557 @ X8_v52 (Il2CppClass<System.Object[]>)+40]
											text5 = (string)0;
											// not recovered: Method not found @1833984
											bool flag10 = ex == null;
											activeSessionInfo = (ActiveSessionInfo?)(object)0;
											text = null;
											productUserId = (ProductUserId)(&outActiveSessionInfo);
											// not recovered: Unmanaged memory load: [v557 @ X8_v52 (Il2CppClass<System.Object[]>)+40]
											text2 = (string)0;
											if (flag10)
											{
												goto IL_09f1;
											}
										}
										bool flag11 = array.Length < 2;
										object obj9 = !flag11;
										object obj10 = array.Length - 2;
										bool flag12 = obj10 == null;
										object obj11 = ~obj9;
										object obj12 = obj11 | flag12;
										text = null;
										productUserId = (ProductUserId)(&outActiveSessionInfo);
										text2 = text5;
										if (obj12 == null)
										{
											object obj13 = array + 48;
											obj13 = localSessionName;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CD87B0]
											object obj14 = 0;
											// not recovered: Method not found @1833988
											object obj15 = default;
											bool flag13 = obj15 == null;
											string text6 = (string)(&result2);
											if (!flag13)
											{
												nint num4 = (nint)array;
												// not recovered: Unmanaged memory load: [v558 @ X8_v51 (Il2CppClass<System.Object[]>)+40]
												text6 = (string)0;
												// not recovered: Method not found @1833984
												bool flag14 = ex == null;
												activeSessionInfo = (ActiveSessionInfo?)(object)0;
												result2 = result;
												text = null;
												productUserId = (ProductUserId)(&outActiveSessionInfo);
												// not recovered: Unmanaged memory load: [v558 @ X8_v51 (Il2CppClass<System.Object[]>)+40]
												text2 = (string)0;
												if (flag14)
												{
													goto IL_09f1;
												}
											}
											object obj16 = array.Length & 0xFFFFFFFCL;
											bool flag15 = obj16 == null;
											result2 = result;
											text = null;
											productUserId = (ProductUserId)(&outActiveSessionInfo);
											text2 = text6;
											if (!flag15)
											{
												object obj17 = array + 56;
												obj17 = obj15;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [3CE3760]
												object format = 0;
												message = string.Format((string)format, array);
												goto IL_0118;
											}
										}
									}
								}
								goto IL_09be;
							}
						}
						else
						{
							ActiveSessionInfo value = outActiveSessionInfo.Value;
							ActiveSessionInfo? activeSessionInfo2 = default;
							text2 = (string)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref activeSessionInfo2, 24));
							// not recovered: Method not found @3AE3D60
							SessionDetailsInfo? sessionDetailsInfo = default;
							if ((SessionDetailsInfo)sessionDetailsInfo == (SessionDetailsInfo)(object)0)
							{
								// not recovered: Unmanaged memory load: [3CE3758]
								obj = 0;
								// not recovered: Unmanaged memory load: [3CE3768]
								obj2 = 0;
								goto IL_0a98;
							}
							bool flag16 = session == null;
							text = null;
							productUserId = (ProductUserId)88;
							if (!flag16)
							{
								if (!session.DoesLocalUserOwnSession())
								{
									return;
								}
								bool flag17 = session == null;
								text = null;
								productUserId = (ProductUserId)88;
								if (!flag17)
								{
									if (!session.TryGetRegisteredUsers(out var userIds))
									{
										return;
									}
									// not recovered: Unmanaged memory load: [3CD4F58]
									object obj18 = 0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									ActiveSessionInfo value2 = outActiveSessionInfo.Value;
									// not recovered: Method not found @3AE3D60
									object obj19 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref activeSessionInfo2, 24));
									// not recovered: Method not found @3AE3D60
									SessionDetailsInfo value3 = sessionDetailsInfo.Value;
									object[] array2 = default;
									bool flag18 = array2 == null;
									text = null;
									productUserId = (ProductUserId)88;
									text2 = null;
									if (!flag18)
									{
										// not recovered: Method not found @15D4A90
										// not recovered: Method not found @15D4AC4
										EOSManager.EOSSingleton instance = EOSManager.Instance;
										bool flag19 = instance == null;
										text = null;
										ProductUserId productUserId2 = default;
										productUserId = productUserId2;
										text2 = null;
										if (!flag19)
										{
											// not recovered: Method not found @1C23BD0
											// not recovered: Method not found @15D4A90
											// not recovered: Method not found @15D4AC4
											// not recovered: Method not found @15D4A90
											// not recovered: Method not found @15D4AC4
											// not recovered: Method not found @15D4A90
											// not recovered: Method not found @15D4AC4
											// not recovered: Unmanaged memory load: [3CE36C8]
											object format2 = 0;
											string message2 = string.Format((string)format2, array2);
											bool flag20 = userIds == null;
											text = null;
											productUserId = null;
											text2 = (string)(object)array2;
											if (!flag20)
											{
												List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)userIds).GetEnumerator();
												// not recovered: Unmanaged memory load: [3CD8890]
												object obj20 = 0;
												productUserId = null;
												List<System.__Canon>.Enumerator enumerator2 = default;
												ActiveSessionInfo? activeSessionInfo3 = default;
												Handle handle = default;
												while (true)
												{
													bool flag21 = enumerator2.MoveNext();
													bool flag22 = !flag21;
													activeSessionInfo = activeSessionInfo3;
													result2 = (Result)(int)(&enumerator2);
													text = null;
													string text7 = null;
													if (!flag22)
													{
														EOSManager.EOSSingleton instance2 = EOSManager.Instance;
														bool flag23 = instance2 == null;
														activeSessionInfo = activeSessionInfo3;
														result2 = (Result)(int)(&enumerator2);
														text = null;
														text2 = null;
														if (flag23)
														{
															break;
														}
														object obj21 = obj20;
														// not recovered: Unmanaged memory load: [v754 @ X0_v94+98]
														object obj22 = 0;
														// not recovered: Unmanaged memory load: [v523 @ X8_v36+10]
														bool flag24 = (nint)0 == 0;
														activeSessionInfo = activeSessionInfo3;
														result2 = (Result)(int)(&enumerator2);
														text = null;
														text2 = null;
														if (!flag24)
														{
															// not recovered: Unmanaged memory load: [v523 @ X8_v36+10]
															bool flag25 = ((Handle)0).Equals(handle);
															bool flag26 = !flag25;
															object obj23 = !flag26;
															productUserId = null;
															if (obj23 == null)
															{
																((EOSSessionsManager)flag25).SendP2PMessage(message2, (ProductUserId)handle);
																productUserId = (ProductUserId)handle;
															}
															continue;
														}
														goto IL_09e3;
													}
													// not recovered: Method not found @15D4A5C
													return;
												}
												goto IL_09d5;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_09be;
		}
		// not recovered: Unmanaged memory load: [3CE3750]
		obj = 0;
		// not recovered: Unmanaged memory load: [3CE36B8]
		obj2 = 0;
		goto IL_0a98;
		IL_09d5:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_09e3;
		IL_09f1:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex4 = new ArgumentNullException();
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0118:
		Debug.LogError(message);
		return;
		IL_09e3:
		ex = new NullReferenceException();
		goto IL_09f1;
		IL_09be:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		activeSessionInfo = (ActiveSessionInfo?)(object)0;
		goto IL_09d5;
		IL_0a98:
		message = (string)obj + localSessionName + (string)obj2;
		goto IL_0118;
	}

	[Token(Token = "0x60001F7")]
	[Address(RVA = "0x1C1B978", Offset = "0x1C17978", Length = "0x334")]
	private unsafe void SendP2PMessage(string message, ProductUserId userToSendTo)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [3CE3408]
		object socketName = 0;
		SocketId socketId = default;
		socketId.SocketName = (string)socketName;
		_ = 0;
		_ = 0;
		_ = 0;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v209 @ X0_v13+98]
		object obj5 = 0;
		// not recovered: Method not found @1833880
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
		// not recovered: Method not found @1833880
		object obj7 = default;
		SocketId? socketId2 = (SocketId)(&obj7);
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
		// not recovered: Method not found @1833880
		Encoding uTF = Encoding.UTF8;
		nint num = (nint)uTF;
		// not recovered: Indirect call: [v185 @ X8_v13 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
		// not recovered: Method not found @2724808
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 64));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @3AE3D60
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		object obj10 = obj3;
		// not recovered: Unmanaged memory load: [v303 @ X0_v33+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v186 @ X8_v17+38]
		P2PInterface p2PInterface = ((PlatformInterface)0).GetP2PInterface();
		SendPacketOptions options = default;
		if (p2PInterface.SendPacket(ref options) != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [3CE3878]
			object format = 0;
			// not recovered: Unmanaged memory load: [3CE3330]
			object arg = 0;
			// not recovered: Unmanaged memory load: [3CE3880]
			object arg2 = 0;
			// not recovered: Method not found @1833988
			object arg3 = default;
			string message2 = string.Format((string)format, arg, arg2, arg3);
			Debug.LogError(message2);
		}
	}

	[Token(Token = "0x60001F8")]
	[Address(RVA = "0x1C12534", Offset = "0x1C0E534", Length = "0x9F0")]
	private unsafe void HandleReceivedP2PMessages()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag = instance == null;
		GetNextReceivedPacketSizeOptions getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)0;
		if (!flag)
		{
			GetNextReceivedPacketSizeOptions options = default;
			object obj = (object)(&options);
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v539 @ X0_v22+98]
			object obj4 = 0;
			ReceivePacketOptions receivePacketOptions = default;
			object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref receivePacketOptions, 8));
			// not recovered: Method not found @1833880
			byte? b = 15;
			receivePacketOptions.RequestedChannel = (byte?)(object)0;
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			bool flag2 = instance2 == null;
			getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)receivePacketOptions;
			b = (byte?)(object)0;
			ProductUserId productUserId = null;
			if (!flag2)
			{
				object obj6 = obj2;
				// not recovered: Unmanaged memory load: [v833 @ X0_v31+98]
				object obj7 = 0;
				GetNextReceivedPacketSizeOptions getNextReceivedPacketSizeOptions2 = default;
				object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref getNextReceivedPacketSizeOptions2, 8));
				// not recovered: Method not found @1833880
				byte? b2 = 15;
				getNextReceivedPacketSizeOptions2.RequestedChannel = (byte?)(object)0;
				obj = getNextReceivedPacketSizeOptions2;
				EOSManager.EOSSingleton instance3 = EOSManager.Instance;
				bool flag3 = instance3 == null;
				getNextReceivedPacketSizeOptions = getNextReceivedPacketSizeOptions2;
				b = (byte?)(object)0;
				productUserId = null;
				if (!flag3)
				{
					object obj10 = default;
					object obj9 = obj10;
					object obj12 = default;
					object obj11 = obj12;
					ref uint reference2 = default;
					ref uint reference = ref reference2;
					ArraySegment<byte> arraySegment2 = default;
					ArraySegment<byte> arraySegment = arraySegment2;
					object obj14 = default;
					object obj13 = obj14;
					object obj16 = default;
					object obj15 = obj16;
					object obj17 = 0;
					object obj18 = 0;
					object obj19 = 0;
					object obj20 = 0;
					GetNextReceivedPacketSizeOptions getNextReceivedPacketSizeOptions3 = getNextReceivedPacketSizeOptions2;
					ProductUserId productUserId2 = null;
					object obj21 = 0;
					SocketId socketId = default;
					ReceivePacketOptions options2 = default;
					ProductUserId outPeerId = default;
					SocketId outSocketId = default;
					ArraySegment<byte> arraySegment3 = default;
					object obj32 = default;
					string text = default;
					GroupCollection groupCollection = default;
					GroupCollection groupCollection2 = default;
					GroupCollection groupCollection3 = default;
					GroupCollection groupCollection4 = default;
					GroupCollection groupCollection5 = default;
					object arg3 = default;
					object obj55;
					do
					{
						object obj22 = obj2;
						// not recovered: Unmanaged memory load: [v890 @ X0_v41+98]
						object obj23 = 0;
						// not recovered: Unmanaged memory load: [v432 @ X8_v35+38]
						bool flag4 = (nint)0 == 0;
						obj10 = obj9;
						obj12 = obj11;
						reference2 = ref reference;
						arraySegment2 = arraySegment;
						obj14 = obj13;
						obj16 = obj15;
						object obj24 = obj17;
						getNextReceivedPacketSizeOptions = getNextReceivedPacketSizeOptions3;
						b = (byte?)(object)0;
						productUserId = productUserId2;
						if (flag4)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v432 @ X8_v35+38]
						P2PInterface p2PInterface = ((PlatformInterface)0).GetP2PInterface();
						bool flag5 = (object)p2PInterface == null;
						obj10 = obj9;
						obj12 = obj11;
						reference2 = ref reference;
						arraySegment2 = arraySegment;
						obj14 = obj13;
						obj16 = obj15;
						obj24 = obj17;
						getNextReceivedPacketSizeOptions = getNextReceivedPacketSizeOptions3;
						b = (byte?)(object)0;
						productUserId = productUserId2;
						if (flag5)
						{
							break;
						}
						Result nextReceivedPacketSize = p2PInterface.GetNextReceivedPacketSize(ref options, out var outPacketSizeBytes);
						bool flag6 = nextReceivedPacketSize == Result.Success;
						object obj25 = !flag6;
						if (obj25 != null || outPacketSizeBytes == 0)
						{
							return;
						}
						// not recovered: Unmanaged memory load: [3CD48C8]
						object obj26 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						bool flag7 = obj19 == null;
						object obj27 = !flag7;
						if (obj27 == null)
						{
							obj19 = 1;
						}
						// not recovered: Method not found @2724808
						bool flag8 = obj21 == null;
						object obj28 = !flag8;
						if (obj28 == null)
						{
							obj21 = 1;
						}
						// not recovered: Unmanaged memory load: [3CE3408]
						object socketName = 0;
						socketId.SocketName = (string)socketName;
						EOSManager.EOSSingleton instance4 = EOSManager.Instance;
						bool flag9 = instance4 == null;
						obj10 = obj9;
						obj12 = obj11;
						reference2 = ref reference;
						arraySegment2 = arraySegment;
						obj14 = 0;
						obj16 = 0;
						obj24 = obj17;
						getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
						b = (byte?)(object)0;
						productUserId = null;
						if (flag9)
						{
							break;
						}
						object obj29 = obj2;
						// not recovered: Unmanaged memory load: [v963 @ X0_v55+98]
						object obj30 = 0;
						// not recovered: Unmanaged memory load: [v434 @ X8_v45+38]
						bool flag10 = (nint)0 == 0;
						obj10 = obj9;
						obj12 = obj11;
						reference2 = ref reference;
						arraySegment2 = arraySegment;
						obj14 = 0;
						obj16 = 0;
						obj24 = obj17;
						getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
						b = (byte?)(object)0;
						productUserId = null;
						if (flag10)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v434 @ X8_v45+38]
						P2PInterface p2PInterface2 = ((PlatformInterface)0).GetP2PInterface();
						bool flag11 = (object)p2PInterface2 == null;
						obj10 = obj9;
						obj12 = obj11;
						reference2 = ref reference;
						arraySegment2 = arraySegment;
						obj14 = 0;
						obj16 = 0;
						obj24 = obj17;
						getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
						b = (byte?)(object)0;
						productUserId = null;
						if (flag11)
						{
							break;
						}
						Result result = p2PInterface2.ReceivePacket(ref options2, ref outPeerId, ref outSocketId, out var outChannel, arraySegment3, out *(uint*)null);
						bool flag12 = result == Result.Success;
						object obj31 = !flag12;
						obj10 = (object)(&obj32);
						obj12 = (object)(&outChannel);
						reference2 = ref *(uint*)null;
						arraySegment2 = arraySegment3;
						obj14 = 0;
						obj16 = (object)(&outSocketId);
						obj24 = obj17;
						getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
						b = (byte?)(object)0;
						productUserId = (ProductUserId)(&outPeerId);
						object message;
						string text2;
						if (obj31 == null)
						{
							bool flag13 = (object)outPeerId == null;
							obj10 = (object)(&obj32);
							obj12 = (object)(&outChannel);
							reference2 = ref *(uint*)null;
							arraySegment2 = arraySegment3;
							obj14 = 0;
							obj16 = (object)(&outSocketId);
							obj24 = obj17;
							getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
							b = (byte?)(object)0;
							productUserId = (ProductUserId)(&outPeerId);
							if (flag13)
							{
								break;
							}
							if (!outPeerId.IsValid())
							{
								bool flag14 = obj17 == null;
								object obj33 = !flag14;
								if (obj33 == null)
								{
								}
								// not recovered: Unmanaged memory load: [3CE33B8]
								object obj34 = 0;
								message = obj34;
								goto IL_1661;
							}
							Encoding uTF = Encoding.UTF8;
							bool flag15 = uTF == null;
							obj10 = (object)(&obj32);
							obj12 = (object)(&outChannel);
							reference2 = ref *(uint*)null;
							arraySegment2 = arraySegment3;
							obj14 = 0;
							obj16 = (object)(&outSocketId);
							obj24 = obj17;
							getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
							b = (byte?)(object)0;
							productUserId = (ProductUserId)(&outPeerId);
							if (flag15)
							{
								break;
							}
							nint num = (nint)uTF;
							// not recovered: Unmanaged memory load: [v435 @ X8_v53 (Il2CppClass<System.Text.Encoding>)+358]
							productUserId = (ProductUserId)0;
							// not recovered: Indirect call: [v435 @ X8_v53 (Il2CppClass<System.Text.Encoding>)+350] (should have been resolved before IL gen)
							bool flag16 = text == null;
							obj10 = (object)(&obj32);
							obj12 = (object)(&outChannel);
							reference2 = ref *(uint*)null;
							arraySegment2 = arraySegment3;
							obj14 = 0;
							obj16 = (object)(&outSocketId);
							obj24 = obj17;
							getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
							b = (byte?)(object)0;
							if (flag16)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [3CE33E8]
							object value = 0;
							object obj53;
							if (text.StartsWith((string)value))
							{
								bool flag17 = obj20 == null;
								object obj35 = !flag17;
								if (obj35 == null)
								{
									obj20 = 1;
								}
								// not recovered: Unmanaged memory load: [3CE33A8]
								object pattern = 0;
								Match match = Regex.Match(text, (string)pattern);
								bool flag18 = match == null;
								obj10 = (object)(&obj32);
								obj12 = (object)(&outChannel);
								reference2 = ref *(uint*)null;
								arraySegment2 = arraySegment3;
								obj14 = 0;
								obj16 = (object)(&outSocketId);
								obj24 = obj17;
								getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
								b = (byte?)(object)0;
								productUserId = null;
								if (flag18)
								{
									break;
								}
								nint num2 = (nint)match;
								// not recovered: Indirect call: [v437 @ X8_v62 (Il2CppClass<System.Text.RegularExpressions.Match>)+180] (should have been resolved before IL gen)
								bool flag19 = groupCollection == null;
								obj10 = (object)(&obj32);
								obj12 = (object)(&outChannel);
								reference2 = ref *(uint*)null;
								arraySegment2 = arraySegment3;
								obj14 = 0;
								obj16 = (object)(&outSocketId);
								obj24 = obj17;
								getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
								b = (byte?)(object)0;
								productUserId = null;
								if (flag19)
								{
									break;
								}
								int count = groupCollection.Count;
								if (count == 5)
								{
									nint num3 = (nint)match;
									// not recovered: Indirect call: [v438 @ X8_v65 (Il2CppClass<System.Text.RegularExpressions.Match>)+180] (should have been resolved before IL gen)
									bool flag20 = groupCollection2 == null;
									obj10 = (object)(&obj32);
									obj12 = (object)(&outChannel);
									reference2 = ref *(uint*)null;
									arraySegment2 = arraySegment3;
									obj14 = 0;
									obj16 = (object)(&outSocketId);
									obj24 = obj17;
									getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
									b = (byte?)(object)0;
									productUserId = null;
									if (flag20)
									{
										break;
									}
									Group obj36 = groupCollection2[1];
									bool flag21 = obj36 == null;
									obj10 = (object)(&obj32);
									obj12 = (object)(&outChannel);
									reference2 = ref *(uint*)null;
									arraySegment2 = arraySegment3;
									obj14 = 0;
									obj16 = (object)(&outSocketId);
									obj24 = obj17;
									getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
									b = (byte?)(object)0;
									productUserId = null;
									if (flag21)
									{
										break;
									}
									string value2 = obj36.Value;
									nint num4 = (nint)match;
									// not recovered: Indirect call: [v439 @ X8_v66 (Il2CppClass<System.Text.RegularExpressions.Match>)+180] (should have been resolved before IL gen)
									bool flag22 = groupCollection3 == null;
									obj10 = (object)(&obj32);
									obj12 = (object)(&outChannel);
									reference2 = ref *(uint*)null;
									arraySegment2 = arraySegment3;
									obj14 = 0;
									obj16 = (object)(&outSocketId);
									obj24 = obj17;
									getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
									b = (byte?)(object)0;
									productUserId = null;
									if (flag22)
									{
										break;
									}
									Group obj37 = groupCollection3[2];
									bool flag23 = obj37 == null;
									obj10 = (object)(&obj32);
									obj12 = (object)(&outChannel);
									reference2 = ref *(uint*)null;
									arraySegment2 = arraySegment3;
									obj14 = 0;
									obj16 = (object)(&outSocketId);
									obj24 = obj17;
									getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
									b = (byte?)(object)0;
									productUserId = null;
									if (flag23)
									{
										break;
									}
									string value3 = obj37.Value;
									nint num5 = (nint)match;
									// not recovered: Indirect call: [v440 @ X8_v67 (Il2CppClass<System.Text.RegularExpressions.Match>)+180] (should have been resolved before IL gen)
									bool flag24 = groupCollection4 == null;
									obj10 = (object)(&obj32);
									obj12 = (object)(&outChannel);
									reference2 = ref *(uint*)null;
									arraySegment2 = arraySegment3;
									obj14 = 0;
									obj16 = (object)(&outSocketId);
									obj24 = obj17;
									getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
									b = (byte?)(object)0;
									productUserId = null;
									if (flag24)
									{
										break;
									}
									Group obj38 = groupCollection4[3];
									bool flag25 = obj38 == null;
									obj10 = (object)(&obj32);
									obj12 = (object)(&outChannel);
									reference2 = ref *(uint*)null;
									arraySegment2 = arraySegment3;
									obj14 = 0;
									obj16 = (object)(&outSocketId);
									obj24 = obj17;
									getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
									b = (byte?)(object)0;
									productUserId = null;
									if (flag25)
									{
										break;
									}
									string value4 = obj38.Value;
									nint num6 = (nint)match;
									// not recovered: Indirect call: [v441 @ X8_v68 (Il2CppClass<System.Text.RegularExpressions.Match>)+180] (should have been resolved before IL gen)
									bool flag26 = groupCollection5 == null;
									obj10 = (object)(&obj32);
									obj12 = (object)(&outChannel);
									reference2 = ref *(uint*)null;
									arraySegment2 = arraySegment3;
									obj14 = 0;
									obj16 = (object)(&outSocketId);
									obj24 = obj17;
									getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
									b = (byte?)(object)0;
									productUserId = null;
									if (flag26)
									{
										break;
									}
									Group obj39 = groupCollection5[4];
									bool flag27 = obj39 == null;
									obj10 = (object)(&obj32);
									obj12 = (object)(&outChannel);
									reference2 = ref *(uint*)null;
									arraySegment2 = arraySegment3;
									obj14 = 0;
									obj16 = (object)(&outSocketId);
									obj24 = obj17;
									getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
									b = (byte?)(object)0;
									productUserId = null;
									if (flag27)
									{
										break;
									}
									string value5 = obj39.Value;
									if (TryGetSessionById(value2, out var session))
									{
										bool flag28 = obj18 == null;
										object obj40 = !flag28;
										if (obj40 == null)
										{
											obj18 = 1;
										}
										Utf8String productUserIdString = value3;
										ProductUserId productUserId3 = ProductUserId.FromString(productUserIdString);
										if (value4 != null)
										{
											if (value4._stringLength <= 6)
											{
												if (value4._stringLength != 4)
												{
													if (value4._stringLength == 5)
													{
														char c = value4[0];
														int num7 = c & 0xFFFF;
														if (num7 != 69)
														{
															if (num7 == 76)
															{
																// not recovered: Unmanaged memory load: [3CD4A18]
																object obj41 = 0;
																if (value4 == (string)obj41)
																{
																	bool flag29 = session == null;
																	obj10 = (object)(&obj32);
																	obj12 = (object)(&outChannel);
																	reference2 = ref *(uint*)null;
																	arraySegment2 = arraySegment3;
																	obj14 = 0;
																	obj16 = (object)(&outSocketId);
																	obj24 = obj17;
																	getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
																	b = (byte?)(object)0;
																	productUserId = null;
																	if (flag29)
																	{
																		break;
																	}
																	UnregisterPlayer(session.Name, productUserId3);
																	productUserId = productUserId3;
																	goto IL_1211;
																}
															}
														}
														else
														{
															// not recovered: Unmanaged memory load: [3CE33D8]
															object obj42 = 0;
															if (value4 == (string)obj42)
															{
																bool flag30 = session == null;
																obj10 = (object)(&obj32);
																obj12 = (object)(&outChannel);
																reference2 = ref *(uint*)null;
																arraySegment2 = arraySegment3;
																obj14 = 0;
																obj16 = (object)(&outSocketId);
																obj24 = obj17;
																getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
																b = (byte?)(object)0;
																productUserId = null;
																if (flag30)
																{
																	break;
																}
																EndSession(session.Name);
																productUserId = null;
																goto IL_1211;
															}
														}
													}
												}
												else
												{
													// not recovered: Unmanaged memory load: [3CE3398]
													object obj43 = 0;
													if (value4 == (string)obj43)
													{
														bool flag31 = session == null;
														obj10 = (object)(&obj32);
														obj12 = (object)(&outChannel);
														reference2 = ref *(uint*)null;
														arraySegment2 = arraySegment3;
														obj14 = 0;
														obj16 = (object)(&outSocketId);
														obj24 = obj17;
														getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
														b = (byte?)(object)0;
														productUserId = null;
														if (flag31)
														{
															break;
														}
														RegisterPlayer(session.Name, productUserId3);
														bool flag32 = session == null;
														obj10 = (object)(&obj32);
														obj12 = (object)(&outChannel);
														reference2 = ref *(uint*)null;
														arraySegment2 = arraySegment3;
														obj14 = 0;
														obj16 = (object)(&outSocketId);
														obj24 = obj17;
														getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
														b = (byte?)(object)0;
														productUserId = productUserId3;
														if (flag32)
														{
															break;
														}
														InformUserOfCurrentSessionStatus(session.Name, productUserId3);
														productUserId = productUserId3;
														goto IL_1211;
													}
												}
											}
											else if (value4._stringLength != 7)
											{
												if (value4._stringLength == 22)
												{
													// not recovered: Unmanaged memory load: [3CE3400]
													object obj44 = 0;
													if (value4 == (string)obj44)
													{
														HandleRegistrationChangeMessage(value2, value5);
														productUserId = (ProductUserId)(object)value5;
														goto IL_1211;
													}
												}
											}
											else
											{
												char c2 = value4[0];
												int num8 = c2 & 0xFFFF;
												if (num8 != 68)
												{
													if (num8 != 82)
													{
														if (num8 == 83)
														{
															// not recovered: Unmanaged memory load: [3CE33F0]
															object obj45 = 0;
															if (value4 == (string)obj45)
															{
																bool flag33 = session == null;
																obj10 = (object)(&obj32);
																obj12 = (object)(&outChannel);
																reference2 = ref *(uint*)null;
																arraySegment2 = arraySegment3;
																obj14 = 0;
																obj16 = (object)(&outSocketId);
																obj24 = obj17;
																getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
																b = (byte?)(object)0;
																productUserId = null;
																if (flag33)
																{
																	break;
																}
																StartSession(session.Name);
																productUserId = null;
																goto IL_1211;
															}
														}
													}
													else
													{
														// not recovered: Unmanaged memory load: [3CE33C0]
														object obj46 = 0;
														if (value4 == (string)obj46)
														{
															bool flag34 = session == null;
															obj10 = (object)(&obj32);
															obj12 = (object)(&outChannel);
															reference2 = ref *(uint*)null;
															arraySegment2 = arraySegment3;
															obj14 = 0;
															obj16 = (object)(&outSocketId);
															obj24 = obj17;
															getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
															b = (byte?)(object)0;
															productUserId = null;
															if (flag34)
															{
																break;
															}
															RefreshSession(session.Name);
															productUserId = null;
															goto IL_1211;
														}
													}
												}
												else
												{
													// not recovered: Unmanaged memory load: [3CE33F8]
													object obj47 = 0;
													if (value4 == (string)obj47)
													{
														bool flag35 = session == null;
														obj10 = (object)(&obj32);
														obj12 = (object)(&outChannel);
														reference2 = ref *(uint*)null;
														arraySegment2 = arraySegment3;
														obj14 = 0;
														obj16 = (object)(&outSocketId);
														obj24 = obj17;
														getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
														b = (byte?)(object)0;
														productUserId = null;
														if (flag35)
														{
															break;
														}
														DestroySession(session.Name);
														productUserId = null;
														goto IL_1211;
													}
												}
											}
										}
										// not recovered: Unmanaged memory load: [3CE33D0]
										object obj48 = 0;
										string message2 = (string)obj48 + text;
										bool flag36 = obj17 == null;
										object obj49 = !flag36;
										if (obj49 == null)
										{
											obj17 = 1;
										}
										Debug.LogError(message2);
										productUserId = null;
										goto IL_1211;
									}
									// not recovered: Unmanaged memory load: [3CD4A18]
									object obj50 = 0;
									if (!(value4 != (string)obj50))
									{
										return;
									}
									// not recovered: Unmanaged memory load: [3CE33C8]
									object obj51 = 0;
									// not recovered: Unmanaged memory load: [3CE3388]
									object obj52 = 0;
									text2 = (string)obj51 + value2 + (string)obj52 + text;
									obj24 = obj17;
									goto IL_13b3;
								}
								// not recovered: Unmanaged memory load: [3CE33A0]
								obj53 = 0;
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CE33B0]
								obj53 = 0;
							}
							text2 = (string)obj53 + text;
							obj24 = obj17;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD87B0]
							object obj54 = 0;
							// not recovered: Method not found @1833988
							// not recovered: Unmanaged memory load: [3CE3390]
							object format = 0;
							// not recovered: Unmanaged memory load: [3CE3330]
							object arg = 0;
							// not recovered: Unmanaged memory load: [3CE33E0]
							object arg2 = 0;
							text2 = string.Format((string)format, arg, arg2, arg3);
						}
						goto IL_13b3;
						IL_1211:
						EOSManager.EOSSingleton instance5 = EOSManager.Instance;
						bool flag37 = instance5 == null;
						obj55 = !flag37;
						obj10 = (object)(&obj32);
						obj12 = (object)(&outChannel);
						reference2 = ref *(uint*)null;
						arraySegment2 = arraySegment3;
						obj14 = 0;
						obj16 = (object)(&outSocketId);
						obj24 = obj17;
						getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)socketId;
						b = (byte?)(object)0;
						obj9 = (object)(&obj32);
						obj11 = (object)(&outChannel);
						reference = ref *(uint*)null;
						arraySegment = arraySegment3;
						obj13 = 0;
						obj15 = (object)(&outSocketId);
						getNextReceivedPacketSizeOptions3 = (GetNextReceivedPacketSizeOptions)socketId;
						productUserId2 = productUserId;
						continue;
						IL_1661:
						Debug.LogError(message);
						return;
						IL_13b3:
						bool flag38 = obj24 == null;
						object obj56 = !flag38;
						if (obj56 == null)
						{
						}
						message = text2;
						goto IL_1661;
					}
					while (obj55 != null);
				}
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x60001F9")]
	[Address(RVA = "0x1C1BCAC", Offset = "0x1C17CAC", Length = "0x370")]
	private void InformUserOfCurrentSessionStatus(string sessionName, ProductUserId userId)
	{
		string name = default;
		if (!TryGetSession(name, out var _))
		{
			return;
		}
		NullReferenceException ex = new NullReferenceException();
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60001FA")]
	[Address(RVA = "0x1C19B58", Offset = "0x1C15B58", Length = "0x24C")]
	private unsafe void InformUsersOfRegistrationStatusChange(string sessionName)
	{
		if (!TryGetSession(sessionName, out var session))
		{
			return;
		}
		Session session2 = null;
		object obj2 = default;
		object obj = obj2;
		List<ProductUserId> list = null;
		object obj3 = (object)(&session);
		string text = sessionName;
		StringBuilder stringBuilder = (StringBuilder)66658304;
		object obj5 = default;
		OutOfMemoryException ex3 = default;
		object obj6 = default;
		NullReferenceException ex4 = default;
		do
		{
			NullReferenceException ex = new NullReferenceException();
			while (true)
			{
				// not recovered: Method not found @186C100
				object obj4;
				OutOfMemoryException ex2;
				if ((nint)text == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj = 1;
					obj4 = obj5;
				}
				else
				{
					bool flag = (nint)text != 1;
					ex2 = ex3;
					if (flag)
					{
						goto IL_04d2;
					}
					// not recovered: Method not found @3AE3D70
					obj4 = obj6;
					// not recovered: Method not found @3AE3D80
					obj5 = obj6;
				}
				// not recovered: Method not found @277284C
				bool flag2 = obj4 == null;
				text = null;
				ex = ex4;
				if (flag2)
				{
					bool flag3 = obj == null;
					object obj7 = !flag3;
					if (obj7 == null)
					{
						break;
					}
					continue;
				}
				OutOfMemoryException ex5 = new OutOfMemoryException();
				ex2 = ex5;
				text = null;
				goto IL_04d2;
				IL_04d2:
				// not recovered: Method not found @15D4A5C
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
		}
		while (stringBuilder == null);
		nint num = (nint)stringBuilder;
		// not recovered: Indirect call: [v348 @ X8_v12 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CE3400]
		object messageDetail = 0;
		string additionalPayload = default;
		InformSessionMembers(sessionName, (string)messageDetail, additionalPayload);
	}

	[Token(Token = "0x60001FB")]
	[Address(RVA = "0x1C1C01C", Offset = "0x1C1801C", Length = "0x5B8")]
	private unsafe void HandleRegistrationChangeMessage(string sessionId, string userIdCSV)
	{
		if (!TryGetSessionById(sessionId, out var session))
		{
			return;
		}
		System.__Canon _Canon2 = default;
		System.__Canon _Canon = _Canon2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		StringSplitOptions stringSplitOptions = (StringSplitOptions)(int)(&session);
		List<ProductUserId> list = null;
		string text = sessionId;
		object obj2 = default;
		OutOfMemoryException ex9 = default;
		object obj3 = default;
		IndexOutOfRangeException ex10 = default;
		while (true)
		{
			NullReferenceException ex = new NullReferenceException();
			NullReferenceException ex2 = new NullReferenceException();
			NullReferenceException ex3 = new NullReferenceException();
			IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
			NullReferenceException ex5 = new NullReferenceException();
			IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
			IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
			object obj5;
			while (true)
			{
				// not recovered: Method not found @186C100
				object obj;
				OutOfMemoryException ex8;
				if ((nint)text == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					_Canon = (System.__Canon)1;
					obj = obj2;
				}
				else
				{
					bool flag = (nint)text != 1;
					ex8 = ex9;
					if (flag)
					{
						goto IL_0fce;
					}
					// not recovered: Method not found @3AE3D70
					obj = obj3;
					// not recovered: Method not found @3AE3D80
					obj2 = obj3;
				}
				// not recovered: Method not found @277284C
				bool flag2 = obj == null;
				object obj4 = !flag2;
				if (obj4 == null)
				{
					text = null;
					ex7 = ex10;
					obj5 = 0;
					bool flag3 = _Canon == null;
					object obj6 = !flag3;
					if (obj6 == null)
					{
						break;
					}
					continue;
				}
				OutOfMemoryException ex11 = new OutOfMemoryException();
				text = null;
				ex8 = ex11;
				goto IL_0fce;
				IL_0fce:
				// not recovered: Method not found @15D4A5C
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			if ((nint)obj5 != 12)
			{
				bool flag4 = obj5 == null;
				object obj7 = !flag4;
				if (obj7 != null)
				{
					break;
				}
			}
			Session session2 = null;
		}
	}

	[Token(Token = "0x60001FC")]
	[Address(RVA = "0x1C13770", Offset = "0x1C0F770", Length = "0x33C")]
	private unsafe void InformOnDestroy(string sessionName)
	{
		if (!TryGetSession(sessionName, out var session))
		{
			goto IL_0062;
		}
		bool flag = session == null;
		object obj = (object)(&session);
		string text = sessionName;
		object message;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			if (session.ActiveSession == null)
			{
				goto IL_0062;
			}
			bool flag2 = session == null;
			obj = 0;
			text = null;
			if (!flag2)
			{
				bool flag3 = (object)session.ActiveSession == null;
				obj = 0;
				text = null;
				if (!flag3)
				{
					ActiveSessionCopyInfoOptions options = default;
					Result result = session.ActiveSession.CopyInfo(ref options, out var outActiveSessionInfo);
					bool flag4 = result == Result.Success;
					object obj2 = !flag4;
					object obj4;
					if (obj2 == null && (ActiveSessionInfo)outActiveSessionInfo != (ActiveSessionInfo)(object)0)
					{
						ActiveSessionInfo value = outActiveSessionInfo.Value;
						object obj3 = default;
						if (obj3 != null)
						{
							bool flag5 = session == null;
							obj4 = 0;
							obj = (object)(&outActiveSessionInfo);
							text = null;
							if (!flag5)
							{
								bool flag6 = session.DoesLocalUserOwnSession();
								// not recovered: Unmanaged memory load: [3CD4A78]
								object additionalPayload = 0;
								if (flag6)
								{
									// not recovered: Unmanaged memory load: [3CE33F8]
									object messageDetail = 0;
									InformSessionMembers(sessionName, (string)messageDetail, (string)additionalPayload);
								}
								else
								{
									// not recovered: Unmanaged memory load: [3CD4A18]
									object messageDetail2 = 0;
									InformSessionOwnerWithMessage(sessionName, (string)messageDetail2, (string)additionalPayload);
								}
								return;
							}
							goto IL_06c5;
						}
					}
					// not recovered: Unmanaged memory load: [3CD4F58]
					object obj5 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					object[] array = default;
					bool flag7 = array == null;
					obj4 = 0;
					obj = (object)(&outActiveSessionInfo);
					text = (string)4;
					if (!flag7)
					{
						// not recovered: Unmanaged memory load: [3CE3330]
						object obj6 = 0;
						bool flag8 = obj6 == null;
						string text2 = (string)4;
						if (!flag8)
						{
							nint num = (nint)array;
							// not recovered: Unmanaged memory load: [v262 @ X8_v31 (Il2CppClass<System.Object[]>)+40]
							text2 = (string)0;
							// not recovered: Method not found @1833984
							bool flag9 = ex == null;
							obj4 = 0;
							obj = (object)(&outActiveSessionInfo);
							// not recovered: Unmanaged memory load: [v262 @ X8_v31 (Il2CppClass<System.Object[]>)+40]
							text = (string)0;
							if (flag9)
							{
								goto IL_06e1;
							}
						}
						bool flag10 = array.Length == 0;
						obj4 = 0;
						obj = (object)(&outActiveSessionInfo);
						text = text2;
						if (!flag10)
						{
							string text3 = (string)obj6;
							object obj7 = array + 32;
							obj7 = obj6;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CE3468]
							object obj8 = 0;
							if (obj8 != null)
							{
								nint num2 = (nint)array;
								// not recovered: Unmanaged memory load: [v263 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
								text3 = (string)0;
								// not recovered: Method not found @1833984
								bool flag11 = ex == null;
								obj4 = 0;
								obj = (object)(&outActiveSessionInfo);
								// not recovered: Unmanaged memory load: [v263 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
								text = (string)0;
								if (flag11)
								{
									goto IL_06e1;
								}
							}
							object obj9 = array.Length & 0xFFFFFFFEL;
							bool flag12 = obj9 == null;
							obj4 = 0;
							obj = (object)(&outActiveSessionInfo);
							text = text3;
							if (!flag12)
							{
								string text4 = (string)obj8;
								object obj10 = array + 40;
								obj10 = obj8;
								// not recovered: Method not found @1833880
								if (sessionName != null)
								{
									nint num3 = (nint)array;
									// not recovered: Unmanaged memory load: [v264 @ X8_v29 (Il2CppClass<System.Object[]>)+40]
									text4 = (string)0;
									// not recovered: Method not found @1833984
									bool flag13 = ex == null;
									obj4 = 0;
									obj = (object)(&outActiveSessionInfo);
									// not recovered: Unmanaged memory load: [v264 @ X8_v29 (Il2CppClass<System.Object[]>)+40]
									text = (string)0;
									if (flag13)
									{
										goto IL_06e1;
									}
								}
								bool flag14 = array.Length < 2;
								object obj11 = !flag14;
								object obj12 = array.Length - 2;
								bool flag15 = obj12 == null;
								object obj13 = ~obj11;
								object obj14 = obj13 | flag15;
								obj4 = 0;
								obj = (object)(&outActiveSessionInfo);
								text = text4;
								if (obj14 == null)
								{
									object obj15 = array + 48;
									obj15 = sessionName;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [3CD87B0]
									object obj16 = 0;
									// not recovered: Method not found @1833988
									object obj17 = default;
									bool flag16 = obj17 == null;
									object obj18 = default;
									string text5 = (string)(&obj18);
									if (!flag16)
									{
										nint num4 = (nint)array;
										// not recovered: Unmanaged memory load: [v265 @ X8_v28 (Il2CppClass<System.Object[]>)+40]
										text5 = (string)0;
										// not recovered: Method not found @1833984
										bool flag17 = ex == null;
										obj4 = 0;
										obj = (object)(&outActiveSessionInfo);
										// not recovered: Unmanaged memory load: [v265 @ X8_v28 (Il2CppClass<System.Object[]>)+40]
										text = (string)0;
										if (flag17)
										{
											goto IL_06e1;
										}
									}
									object obj19 = array.Length & 0xFFFFFFFCL;
									bool flag18 = obj19 == null;
									obj4 = 0;
									obj = (object)(&outActiveSessionInfo);
									text = text5;
									if (!flag18)
									{
										object obj20 = array + 56;
										obj20 = obj17;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [3CE3478]
										object format = 0;
										string text6 = string.Format((string)format, array);
										message = text6;
										goto IL_0726;
									}
								}
							}
						}
						goto IL_06d3;
					}
				}
			}
		}
		goto IL_06c5;
		IL_0726:
		Debug.LogError(message);
		return;
		IL_06c5:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_06d3;
		IL_0062:
		// not recovered: Unmanaged memory load: [3CE3470]
		object obj21 = 0;
		message = obj21;
		goto IL_0726;
		IL_06e1:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_06d3:
		ex = new IndexOutOfRangeException();
		goto IL_06e1;
	}

	[Token(Token = "0x60001FD")]
	[Address(RVA = "0x1C1C5D4", Offset = "0x1C185D4", Length = "0x40C")]
	private unsafe void OnIncomingSessionsConnectionRequest(ref OnIncomingConnectionRequestInfo data)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [3CE3408]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [data @ X1 (Epic.OnlineServices.P2P.OnIncomingConnectionRequestInfo&)+38]
		_ = 0;
		SocketId socketId = default;
		string text = (((SocketId)data.SocketId__BackingField == (SocketId)(object)0) ? null : socketId.SocketName);
		string text4;
		string text3;
		object obj6;
		SocketId socketId2;
		if (text != (string)obj3)
		{
			// not recovered: Unmanaged memory load: [3CE3890]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [data @ X1 (Epic.OnlineServices.P2P.OnIncomingConnectionRequestInfo&)+19]
			socketId2 = (SocketId)0;
			// not recovered: Unmanaged memory load: [3CE1340]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [data @ X1 (Epic.OnlineServices.P2P.OnIncomingConnectionRequestInfo&)+29]
			obj6 = 0;
			// not recovered: Unmanaged memory load: [data @ X1 (Epic.OnlineServices.P2P.OnIncomingConnectionRequestInfo&)+38]
			_ = 0;
			string text2;
			if ((SocketId)data.SocketId__BackingField != (SocketId)(object)0)
			{
				// not recovered: Unmanaged memory load: [v24 @ X22_v1+7]
				socketId2 = (SocketId)0;
				// not recovered: Unmanaged memory load: [v24 @ X22_v1+17]
				obj6 = 0;
				bool flag = (SocketId)data.SocketId__BackingField == (SocketId)(object)0;
				object obj7 = !flag;
				if (obj7 == null)
				{
				}
				string socketName = socketId.SocketName;
				text2 = socketName;
			}
			else
			{
				text2 = null;
			}
			text3 = (string)obj5;
			text4 = (string)obj4 + text2 + (string)obj5;
			object obj8 = null;
			goto IL_0385;
		}
		bool flag2 = (SocketId)data.SocketId__BackingField == (SocketId)(object)0;
		object obj9 = !flag2;
		if (obj9 == null)
		{
		}
		string text5 = (string)obj3;
		socketId.SocketName = (string)obj3;
		EOSManager.EOSSingleton eOSSingleton = EOSManager.Instance;
		bool flag3 = eOSSingleton == null;
		text3 = null;
		obj6 = 0;
		socketId2 = (SocketId)0;
		NullReferenceException ex;
		if (!flag3)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj10 = 0;
			object obj11 = obj10;
			// not recovered: Unmanaged memory load: [v526 @ X0_v22+98]
			object obj12 = 0;
			// not recovered: Method not found @1833880
			object obj14 = default;
			object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj14, 8));
			// not recovered: Method not found @1833880
			object obj15 = default;
			SocketId? socketId3 = (SocketId)(&obj15);
			object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj14, 32));
			// not recovered: Method not found @1833880
			eOSSingleton = EOSManager.Instance;
			bool flag4 = eOSSingleton == null;
			object obj17 = 0;
			text3 = null;
			text5 = null;
			obj6 = 0;
			// not recovered: Unmanaged memory load: [v528 @ X8_v18+10]
			socketId2 = (SocketId)0;
			if (!flag4)
			{
				object obj18 = obj10;
				// not recovered: Unmanaged memory load: [v560 @ X0_v34+98]
				object obj19 = 0;
				// not recovered: Unmanaged memory load: [v339 @ X8_v24+38]
				bool flag5 = (nint)0 == 0;
				obj17 = 0;
				text3 = null;
				text5 = null;
				obj6 = 0;
				// not recovered: Unmanaged memory load: [v528 @ X8_v18+10]
				socketId2 = (SocketId)0;
				// not recovered: Unmanaged memory load: [v339 @ X8_v24+38]
				eOSSingleton = (EOSManager.EOSSingleton)0;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [v339 @ X8_v24+38]
					P2PInterface p2PInterface = ((PlatformInterface)0).GetP2PInterface();
					bool flag6 = (object)p2PInterface == null;
					obj17 = 0;
					text3 = null;
					text5 = null;
					obj6 = 0;
					// not recovered: Unmanaged memory load: [v528 @ X8_v18+10]
					socketId2 = (SocketId)0;
					eOSSingleton = (EOSManager.EOSSingleton)(object)p2PInterface;
					if (!flag6)
					{
						AcceptConnectionOptions options = default;
						Result result = p2PInterface.AcceptConnection(ref options);
						bool flag7 = result == Result.Success;
						obj17 = 0;
						text3 = null;
						text5 = (string)(&options);
						obj6 = 0;
						// not recovered: Unmanaged memory load: [v528 @ X8_v18+10]
						socketId2 = (SocketId)0;
						ex = (NullReferenceException)result;
						if (!flag7)
						{
							// not recovered: Unmanaged memory load: [3CD87B0]
							object obj20 = 0;
							// not recovered: Method not found @1833988
							// not recovered: Unmanaged memory load: [3CE3898]
							object format = 0;
							// not recovered: Unmanaged memory load: [3CE3330]
							object arg = 0;
							// not recovered: Unmanaged memory load: [3CE38A0]
							object obj21 = 0;
							object obj22 = default;
							text4 = string.Format((string)format, arg, obj21, obj22);
							object obj8 = obj22;
							obj17 = 0;
							text3 = (string)obj21;
							obj6 = 0;
							// not recovered: Unmanaged memory load: [v528 @ X8_v18+10]
							socketId2 = (SocketId)0;
							goto IL_0385;
						}
						goto IL_03a0;
					}
				}
			}
		}
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		bool flag8 = num != 0;
		ex = (NullReferenceException)(object)eOSSingleton;
		if (!flag8)
		{
			ex = new NullReferenceException();
		}
		goto IL_0415;
		IL_0415:
		// not recovered: Method not found @3AE3E30
		return;
		IL_03a0:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		if (num2 == 0)
		{
			return;
		}
		goto IL_0415;
		IL_0385:
		Debug.LogError(text4);
		text5 = null;
		ex = (NullReferenceException)(object)text4;
		goto IL_03a0;
	}

	[Token(Token = "0x60001FE")]
	[Address(RVA = "0x1C1C9E0", Offset = "0x1C189E0", Length = "0x2C4")]
	private unsafe void OnIncomingSessionsDisconnect(ref OnRemoteConnectionClosedInfo data)
	{
		// not recovered: Unmanaged memory load: [3CE3408]
		object socketName = 0;
		SocketId socketId = default;
		socketId.SocketName = (string)socketName;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v183 @ X0_v13+98]
		object obj3 = 0;
		// not recovered: Method not found @1833880
		object obj5 = default;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 8));
		// not recovered: Method not found @1833880
		object obj6 = default;
		SocketId? socketId2 = (SocketId)(&obj6);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 32));
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v264 @ X0_v25+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v158 @ X8_v15+38]
		P2PInterface p2PInterface = ((PlatformInterface)0).GetP2PInterface();
		CloseConnectionOptions options = default;
		if (p2PInterface.CloseConnection(ref options) != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [3CE38B0]
			object format = 0;
			// not recovered: Unmanaged memory load: [3CE3330]
			object arg = 0;
			// not recovered: Unmanaged memory load: [3CE38A8]
			object arg2 = 0;
			// not recovered: Method not found @1833988
			object arg3 = default;
			string message = string.Format((string)format, arg, arg2, arg3);
			Debug.LogError(message);
		}
	}
}
