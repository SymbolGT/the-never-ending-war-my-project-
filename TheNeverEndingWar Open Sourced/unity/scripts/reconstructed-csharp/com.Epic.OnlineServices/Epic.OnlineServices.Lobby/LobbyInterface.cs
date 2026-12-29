using System;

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
		: base(innerHandle)
	{
	}

	[Token(Token = "0x60012E3")]
	[Address(RVA = "0x1B87D28", Offset = "0x1B83D28", Length = "0x188")]
	public unsafe ulong AddNotifyJoinLobbyAccepted(ref AddNotifyJoinLobbyAcceptedOptions options, object clientData, OnJoinLobbyAcceptedCallback notificationFn)
	{
		OnJoinLobbyAcceptedCallback onJoinLobbyAcceptedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onJoinLobbyAcceptedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyJoinLobbyAcceptedOptions reference = ref *(AddNotifyJoinLobbyAcceptedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onJoinLobbyAcceptedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyJoinLobbyAcceptedOptions*)obj3;
				if (!flag2)
				{
					OnJoinLobbyAcceptedCallbackInternal notificationFn2 = OnJoinLobbyAcceptedCallbackInternalImplementation.Delegate;
					AddNotifyJoinLobbyAcceptedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Lobby_AddNotifyJoinLobbyAccepted(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60012E4")]
	[Address(RVA = "0x1B87F64", Offset = "0x1B83F64", Length = "0x188")]
	public unsafe ulong AddNotifyLeaveLobbyRequested(ref AddNotifyLeaveLobbyRequestedOptions options, object clientData, OnLeaveLobbyRequestedCallback notificationFn)
	{
		OnLeaveLobbyRequestedCallback onLeaveLobbyRequestedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onLeaveLobbyRequestedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyLeaveLobbyRequestedOptions reference = ref *(AddNotifyLeaveLobbyRequestedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onLeaveLobbyRequestedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyLeaveLobbyRequestedOptions*)obj3;
				if (!flag2)
				{
					OnLeaveLobbyRequestedCallbackInternal notificationFn2 = OnLeaveLobbyRequestedCallbackInternalImplementation.Delegate;
					AddNotifyLeaveLobbyRequestedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Lobby_AddNotifyLeaveLobbyRequested(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60012E5")]
	[Address(RVA = "0x1B881A0", Offset = "0x1B841A0", Length = "0x188")]
	public unsafe ulong AddNotifyLobbyInviteAccepted(ref AddNotifyLobbyInviteAcceptedOptions options, object clientData, OnLobbyInviteAcceptedCallback notificationFn)
	{
		OnLobbyInviteAcceptedCallback onLobbyInviteAcceptedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onLobbyInviteAcceptedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyLobbyInviteAcceptedOptions reference = ref *(AddNotifyLobbyInviteAcceptedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onLobbyInviteAcceptedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyLobbyInviteAcceptedOptions*)obj3;
				if (!flag2)
				{
					OnLobbyInviteAcceptedCallbackInternal notificationFn2 = OnLobbyInviteAcceptedCallbackInternalImplementation.Delegate;
					AddNotifyLobbyInviteAcceptedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Lobby_AddNotifyLobbyInviteAccepted(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60012E6")]
	[Address(RVA = "0x1B883DC", Offset = "0x1B843DC", Length = "0x188")]
	public unsafe ulong AddNotifyLobbyInviteReceived(ref AddNotifyLobbyInviteReceivedOptions options, object clientData, OnLobbyInviteReceivedCallback notificationFn)
	{
		OnLobbyInviteReceivedCallback onLobbyInviteReceivedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onLobbyInviteReceivedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyLobbyInviteReceivedOptions reference = ref *(AddNotifyLobbyInviteReceivedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onLobbyInviteReceivedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyLobbyInviteReceivedOptions*)obj3;
				if (!flag2)
				{
					OnLobbyInviteReceivedCallbackInternal notificationFn2 = OnLobbyInviteReceivedCallbackInternalImplementation.Delegate;
					AddNotifyLobbyInviteReceivedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Lobby_AddNotifyLobbyInviteReceived(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60012E7")]
	[Address(RVA = "0x1B88618", Offset = "0x1B84618", Length = "0x188")]
	public unsafe ulong AddNotifyLobbyInviteRejected(ref AddNotifyLobbyInviteRejectedOptions options, object clientData, OnLobbyInviteRejectedCallback notificationFn)
	{
		OnLobbyInviteRejectedCallback onLobbyInviteRejectedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onLobbyInviteRejectedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyLobbyInviteRejectedOptions reference = ref *(AddNotifyLobbyInviteRejectedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onLobbyInviteRejectedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyLobbyInviteRejectedOptions*)obj3;
				if (!flag2)
				{
					OnLobbyInviteRejectedCallbackInternal notificationFn2 = OnLobbyInviteRejectedCallbackInternalImplementation.Delegate;
					AddNotifyLobbyInviteRejectedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Lobby_AddNotifyLobbyInviteRejected(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60012E8")]
	[Address(RVA = "0x1B88854", Offset = "0x1B84854", Length = "0x188")]
	public unsafe ulong AddNotifyLobbyMemberStatusReceived(ref AddNotifyLobbyMemberStatusReceivedOptions options, object clientData, OnLobbyMemberStatusReceivedCallback notificationFn)
	{
		OnLobbyMemberStatusReceivedCallback onLobbyMemberStatusReceivedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onLobbyMemberStatusReceivedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyLobbyMemberStatusReceivedOptions reference = ref *(AddNotifyLobbyMemberStatusReceivedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onLobbyMemberStatusReceivedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyLobbyMemberStatusReceivedOptions*)obj3;
				if (!flag2)
				{
					OnLobbyMemberStatusReceivedCallbackInternal notificationFn2 = OnLobbyMemberStatusReceivedCallbackInternalImplementation.Delegate;
					AddNotifyLobbyMemberStatusReceivedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Lobby_AddNotifyLobbyMemberStatusReceived(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60012E9")]
	[Address(RVA = "0x1B88A90", Offset = "0x1B84A90", Length = "0x188")]
	public unsafe ulong AddNotifyLobbyMemberUpdateReceived(ref AddNotifyLobbyMemberUpdateReceivedOptions options, object clientData, OnLobbyMemberUpdateReceivedCallback notificationFn)
	{
		OnLobbyMemberUpdateReceivedCallback onLobbyMemberUpdateReceivedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onLobbyMemberUpdateReceivedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyLobbyMemberUpdateReceivedOptions reference = ref *(AddNotifyLobbyMemberUpdateReceivedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onLobbyMemberUpdateReceivedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyLobbyMemberUpdateReceivedOptions*)obj3;
				if (!flag2)
				{
					OnLobbyMemberUpdateReceivedCallbackInternal notificationFn2 = OnLobbyMemberUpdateReceivedCallbackInternalImplementation.Delegate;
					AddNotifyLobbyMemberUpdateReceivedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Lobby_AddNotifyLobbyMemberUpdateReceived(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60012EA")]
	[Address(RVA = "0x1B88CCC", Offset = "0x1B84CCC", Length = "0x188")]
	public unsafe ulong AddNotifyLobbyUpdateReceived(ref AddNotifyLobbyUpdateReceivedOptions options, object clientData, OnLobbyUpdateReceivedCallback notificationFn)
	{
		OnLobbyUpdateReceivedCallback onLobbyUpdateReceivedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onLobbyUpdateReceivedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyLobbyUpdateReceivedOptions reference = ref *(AddNotifyLobbyUpdateReceivedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onLobbyUpdateReceivedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyLobbyUpdateReceivedOptions*)obj3;
				if (!flag2)
				{
					OnLobbyUpdateReceivedCallbackInternal notificationFn2 = OnLobbyUpdateReceivedCallbackInternalImplementation.Delegate;
					AddNotifyLobbyUpdateReceivedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Lobby_AddNotifyLobbyUpdateReceived(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60012EB")]
	[Address(RVA = "0x1B88F08", Offset = "0x1B84F08", Length = "0x19C")]
	public unsafe ulong AddNotifyRTCRoomConnectionChanged(ref AddNotifyRTCRoomConnectionChangedOptions options, object clientData, OnRTCRoomConnectionChangedCallback notificationFn)
	{
		OnRTCRoomConnectionChangedCallback onRTCRoomConnectionChangedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRTCRoomConnectionChangedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyRTCRoomConnectionChangedOptionsInternal options2 = default;
			ref AddNotifyRTCRoomConnectionChangedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyRTCRoomConnectionChangedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01ca;
				}
				if (array.Length == 0)
				{
					goto IL_01e2;
				}
				object obj5 = array + 32;
				obj5 = onRTCRoomConnectionChangedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyRTCRoomConnectionChangedOptions*)obj3;
				if (!flag2)
				{
					OnRTCRoomConnectionChangedCallbackInternal notificationFn2 = OnRTCRoomConnectionChangedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_Lobby_AddNotifyRTCRoomConnectionChanged(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01ca;
		IL_01ca:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01e2;
		IL_01e2:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60012EC")]
	[Address(RVA = "0x1B89158", Offset = "0x1B85158", Length = "0x188")]
	public unsafe ulong AddNotifySendLobbyNativeInviteRequested(ref AddNotifySendLobbyNativeInviteRequestedOptions options, object clientData, OnSendLobbyNativeInviteRequestedCallback notificationFn)
	{
		OnSendLobbyNativeInviteRequestedCallback onSendLobbyNativeInviteRequestedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onSendLobbyNativeInviteRequestedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifySendLobbyNativeInviteRequestedOptions reference = ref *(AddNotifySendLobbyNativeInviteRequestedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onSendLobbyNativeInviteRequestedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifySendLobbyNativeInviteRequestedOptions*)obj3;
				if (!flag2)
				{
					OnSendLobbyNativeInviteRequestedCallbackInternal notificationFn2 = OnSendLobbyNativeInviteRequestedCallbackInternalImplementation.Delegate;
					AddNotifySendLobbyNativeInviteRequestedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Lobby_AddNotifySendLobbyNativeInviteRequested(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60012ED")]
	[Address(RVA = "0x1B89394", Offset = "0x1B85394", Length = "0xD8")]
	public Result CopyLobbyDetailsHandle(ref CopyLobbyDetailsHandleOptions options, out LobbyDetails outLobbyDetailsHandle)
	{
		CopyLobbyDetailsHandleOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDE4B8]
			object obj = 0;
			Result result = Bindings.EOS_Lobby_CopyLobbyDetailsHandle(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60012EE")]
	[Address(RVA = "0x1B8946C", Offset = "0x1B8546C", Length = "0xD4")]
	public Result CopyLobbyDetailsHandleByInviteId(ref CopyLobbyDetailsHandleByInviteIdOptions options, out LobbyDetails outLobbyDetailsHandle)
	{
		CopyLobbyDetailsHandleByInviteIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDE4B8]
			object obj = 0;
			Result result = Bindings.EOS_Lobby_CopyLobbyDetailsHandleByInviteId(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60012EF")]
	[Address(RVA = "0x1B89540", Offset = "0x1B85540", Length = "0xD4")]
	public Result CopyLobbyDetailsHandleByUiEventId(ref CopyLobbyDetailsHandleByUiEventIdOptions options, out LobbyDetails outLobbyDetailsHandle)
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDE4B8]
			object obj = 0;
			CopyLobbyDetailsHandleByUiEventIdOptionsInternal options2 = default;
			Result result = Bindings.EOS_Lobby_CopyLobbyDetailsHandleByUiEventId(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60012F0")]
	[Address(RVA = "0x1B89614", Offset = "0x1B85614", Length = "0x188")]
	public unsafe void CreateLobby(ref CreateLobbyOptions options, object clientData, OnCreateLobbyCallback completionDelegate)
	{
		OnCreateLobbyCallback onCreateLobbyCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onCreateLobbyCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			CreateLobbyOptionsInternal options2 = default;
			ref CreateLobbyOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(CreateLobbyOptions*)1;
			CreateLobbyOptionsInternal createLobbyOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v103 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				createLobbyOptionsInternal = (CreateLobbyOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onCreateLobbyCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(CreateLobbyOptions*)obj3;
				if (!flag3)
				{
					OnCreateLobbyCallbackInternal completionDelegate2 = OnCreateLobbyCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_CreateLobby(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			createLobbyOptionsInternal = (CreateLobbyOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60012F1")]
	[Address(RVA = "0x1B89850", Offset = "0x1B85850", Length = "0xD4")]
	public Result CreateLobbySearch(ref CreateLobbySearchOptions options, out LobbySearch outLobbySearchHandle)
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDE4E0]
			object obj = 0;
			CreateLobbySearchOptionsInternal options2 = default;
			Result result = Bindings.EOS_Lobby_CreateLobbySearch(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60012F2")]
	[Address(RVA = "0x1B89924", Offset = "0x1B85924", Length = "0x184")]
	public unsafe void DestroyLobby(ref DestroyLobbyOptions options, object clientData, OnDestroyLobbyCallback completionDelegate)
	{
		OnDestroyLobbyCallback onDestroyLobbyCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onDestroyLobbyCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			DestroyLobbyOptionsInternal options2 = default;
			ref DestroyLobbyOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(DestroyLobbyOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onDestroyLobbyCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(DestroyLobbyOptions*)obj3;
				if (!flag2)
				{
					OnDestroyLobbyCallbackInternal completionDelegate2 = OnDestroyLobbyCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_DestroyLobby(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60012F3")]
	[Address(RVA = "0x1B89B5C", Offset = "0x1B85B5C", Length = "0xE8")]
	public Result GetConnectString(ref GetConnectStringOptions options, out Utf8String outBuffer)
	{
		GetConnectStringOptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr intPtr = Helper.AddAllocation(256u);
		if ((object)this != null)
		{
			uint inOutBufferLength = default;
			Result result = Bindings.EOS_Lobby_GetConnectString(base.InnerHandle__BackingField, ref options2, intPtr, ref inOutBufferLength);
			Helper.Dispose(ref options2);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60012F4")]
	[Address(RVA = "0x1B89C44", Offset = "0x1B85C44", Length = "0x9C")]
	public uint GetInviteCount(ref GetInviteCountOptions options)
	{
		GetInviteCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Lobby_GetInviteCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60012F5")]
	[Address(RVA = "0x1B89CE0", Offset = "0x1B85CE0", Length = "0xE8")]
	public Result GetInviteIdByIndex(ref GetInviteIdByIndexOptions options, out Utf8String outBuffer)
	{
		GetInviteIdByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr intPtr = Helper.AddAllocation(65);
		if ((object)this != null)
		{
			int inOutBufferLength = default;
			Result result = Bindings.EOS_Lobby_GetInviteIdByIndex(base.InnerHandle__BackingField, ref options2, intPtr, ref inOutBufferLength);
			Helper.Dispose(ref options2);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60012F6")]
	[Address(RVA = "0x1B89DC8", Offset = "0x1B85DC8", Length = "0xE8")]
	public Result GetRTCRoomName(ref GetRTCRoomNameOptions options, out Utf8String outBuffer)
	{
		GetRTCRoomNameOptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr intPtr = Helper.AddAllocation(256u);
		if ((object)this != null)
		{
			uint inOutBufferLength = default;
			Result result = Bindings.EOS_Lobby_GetRTCRoomName(base.InnerHandle__BackingField, ref options2, intPtr, ref inOutBufferLength);
			Helper.Dispose(ref options2);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60012F7")]
	[Address(RVA = "0x1B89EB0", Offset = "0x1B85EB0", Length = "0x184")]
	public unsafe void HardMuteMember(ref HardMuteMemberOptions options, object clientData, OnHardMuteMemberCallback completionDelegate)
	{
		OnHardMuteMemberCallback onHardMuteMemberCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onHardMuteMemberCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			HardMuteMemberOptionsInternal options2 = default;
			ref HardMuteMemberOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(HardMuteMemberOptions*)1;
			HardMuteMemberOptionsInternal hardMuteMemberOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v94 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				hardMuteMemberOptionsInternal = (HardMuteMemberOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onHardMuteMemberCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(HardMuteMemberOptions*)obj3;
				if (!flag3)
				{
					OnHardMuteMemberCallbackInternal completionDelegate2 = OnHardMuteMemberCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_HardMuteMember(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			hardMuteMemberOptionsInternal = (HardMuteMemberOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60012F8")]
	[Address(RVA = "0x1B8A0E8", Offset = "0x1B860E8", Length = "0xC4")]
	public Result IsRTCRoomConnected(ref IsRTCRoomConnectedOptions options, out bool outIsConnected)
	{
		IsRTCRoomConnectedOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Lobby_IsRTCRoomConnected(base.InnerHandle__BackingField, ref options2, out var outIsConnected2);
			Helper.Dispose(ref options2);
			Helper.Get(outIsConnected2, out outIsConnected);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60012F9")]
	[Address(RVA = "0x1B8A1AC", Offset = "0x1B861AC", Length = "0x184")]
	public unsafe void JoinLobby(ref JoinLobbyOptions options, object clientData, OnJoinLobbyCallback completionDelegate)
	{
		OnJoinLobbyCallback onJoinLobbyCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onJoinLobbyCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			JoinLobbyOptionsInternal options2 = default;
			ref JoinLobbyOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(JoinLobbyOptions*)1;
			JoinLobbyOptionsInternal joinLobbyOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v94 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				joinLobbyOptionsInternal = (JoinLobbyOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onJoinLobbyCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(JoinLobbyOptions*)obj3;
				if (!flag3)
				{
					OnJoinLobbyCallbackInternal completionDelegate2 = OnJoinLobbyCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_JoinLobby(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			joinLobbyOptionsInternal = (JoinLobbyOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60012FA")]
	[Address(RVA = "0x1B8A3E4", Offset = "0x1B863E4", Length = "0x184")]
	public unsafe void JoinLobbyById(ref JoinLobbyByIdOptions options, object clientData, OnJoinLobbyByIdCallback completionDelegate)
	{
		OnJoinLobbyByIdCallback onJoinLobbyByIdCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onJoinLobbyByIdCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			JoinLobbyByIdOptionsInternal options2 = default;
			ref JoinLobbyByIdOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(JoinLobbyByIdOptions*)1;
			JoinLobbyByIdOptionsInternal joinLobbyByIdOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v94 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				joinLobbyByIdOptionsInternal = (JoinLobbyByIdOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onJoinLobbyByIdCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(JoinLobbyByIdOptions*)obj3;
				if (!flag3)
				{
					OnJoinLobbyByIdCallbackInternal completionDelegate2 = OnJoinLobbyByIdCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_JoinLobbyById(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			joinLobbyByIdOptionsInternal = (JoinLobbyByIdOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60012FB")]
	[Address(RVA = "0x1B8A61C", Offset = "0x1B8661C", Length = "0x180")]
	public unsafe void JoinRTCRoom(ref JoinRTCRoomOptions options, object clientData, OnJoinRTCRoomCallback completionDelegate)
	{
		OnJoinRTCRoomCallback onJoinRTCRoomCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onJoinRTCRoomCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			JoinRTCRoomOptionsInternal options2 = default;
			ref JoinRTCRoomOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(JoinRTCRoomOptions*)1;
			JoinRTCRoomOptionsInternal joinRTCRoomOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				joinRTCRoomOptionsInternal = (JoinRTCRoomOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onJoinRTCRoomCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(JoinRTCRoomOptions*)obj3;
				if (!flag3)
				{
					OnJoinRTCRoomCallbackInternal completionDelegate2 = OnJoinRTCRoomCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_JoinRTCRoom(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			joinRTCRoomOptionsInternal = (JoinRTCRoomOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60012FC")]
	[Address(RVA = "0x1B8A850", Offset = "0x1B86850", Length = "0x180")]
	public unsafe void KickMember(ref KickMemberOptions options, object clientData, OnKickMemberCallback completionDelegate)
	{
		OnKickMemberCallback onKickMemberCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onKickMemberCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			KickMemberOptionsInternal options2 = default;
			ref KickMemberOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(KickMemberOptions*)1;
			KickMemberOptionsInternal kickMemberOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				kickMemberOptionsInternal = (KickMemberOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onKickMemberCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(KickMemberOptions*)obj3;
				if (!flag3)
				{
					OnKickMemberCallbackInternal completionDelegate2 = OnKickMemberCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_KickMember(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			kickMemberOptionsInternal = (KickMemberOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60012FD")]
	[Address(RVA = "0x1B8AA84", Offset = "0x1B86A84", Length = "0x184")]
	public unsafe void LeaveLobby(ref LeaveLobbyOptions options, object clientData, OnLeaveLobbyCallback completionDelegate)
	{
		OnLeaveLobbyCallback onLeaveLobbyCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onLeaveLobbyCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			LeaveLobbyOptionsInternal options2 = default;
			ref LeaveLobbyOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(LeaveLobbyOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onLeaveLobbyCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(LeaveLobbyOptions*)obj3;
				if (!flag2)
				{
					OnLeaveLobbyCallbackInternal completionDelegate2 = OnLeaveLobbyCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_LeaveLobby(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60012FE")]
	[Address(RVA = "0x1B8ACBC", Offset = "0x1B86CBC", Length = "0x184")]
	public unsafe void LeaveRTCRoom(ref LeaveRTCRoomOptions options, object clientData, OnLeaveRTCRoomCallback completionDelegate)
	{
		OnLeaveRTCRoomCallback onLeaveRTCRoomCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onLeaveRTCRoomCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			LeaveRTCRoomOptionsInternal options2 = default;
			ref LeaveRTCRoomOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(LeaveRTCRoomOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onLeaveRTCRoomCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(LeaveRTCRoomOptions*)obj3;
				if (!flag2)
				{
					OnLeaveRTCRoomCallbackInternal completionDelegate2 = OnLeaveRTCRoomCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_LeaveRTCRoom(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60012FF")]
	[Address(RVA = "0x1B8AEF4", Offset = "0x1B86EF4", Length = "0xE4")]
	public Result ParseConnectString(ref ParseConnectStringOptions options, out Utf8String outBuffer)
	{
		ParseConnectStringOptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr intPtr = Helper.AddAllocation(256u);
		if ((object)this != null)
		{
			uint inOutBufferLength = default;
			Result result = Bindings.EOS_Lobby_ParseConnectString(base.InnerHandle__BackingField, ref options2, intPtr, ref inOutBufferLength);
			Helper.Dispose(ref options2);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001300")]
	[Address(RVA = "0x1B8B054", Offset = "0x1B87054", Length = "0x180")]
	public unsafe void PromoteMember(ref PromoteMemberOptions options, object clientData, OnPromoteMemberCallback completionDelegate)
	{
		OnPromoteMemberCallback onPromoteMemberCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onPromoteMemberCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			PromoteMemberOptionsInternal options2 = default;
			ref PromoteMemberOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(PromoteMemberOptions*)1;
			PromoteMemberOptionsInternal promoteMemberOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				promoteMemberOptionsInternal = (PromoteMemberOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onPromoteMemberCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(PromoteMemberOptions*)obj3;
				if (!flag3)
				{
					OnPromoteMemberCallbackInternal completionDelegate2 = OnPromoteMemberCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_PromoteMember(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			promoteMemberOptionsInternal = (PromoteMemberOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001301")]
	[Address(RVA = "0x1B8B324", Offset = "0x1B87324", Length = "0x17C")]
	public unsafe void QueryInvites(ref QueryInvitesOptions options, object clientData, OnQueryInvitesCallback completionDelegate)
	{
		OnQueryInvitesCallback onQueryInvitesCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryInvitesCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryInvitesOptionsInternal options2 = default;
			ref QueryInvitesOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryInvitesOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v89 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onQueryInvitesCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(QueryInvitesOptions*)obj3;
				if (!flag2)
				{
					OnQueryInvitesCallbackInternal completionDelegate2 = OnQueryInvitesCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_QueryInvites(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001302")]
	[Address(RVA = "0x1B8B5D0", Offset = "0x1B875D0", Length = "0x184")]
	public unsafe void RejectInvite(ref RejectInviteOptions options, object clientData, OnRejectInviteCallback completionDelegate)
	{
		OnRejectInviteCallback onRejectInviteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRejectInviteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			RejectInviteOptionsInternal options2 = default;
			ref RejectInviteOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(RejectInviteOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onRejectInviteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(RejectInviteOptions*)obj3;
				if (!flag2)
				{
					OnRejectInviteCallbackInternal completionDelegate2 = OnRejectInviteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_RejectInvite(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001303")]
	[Address(RVA = "0x1B8B894", Offset = "0x1B87894", Length = "0x74")]
	public void RemoveNotifyJoinLobbyAccepted(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyJoinLobbyAccepted(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001304")]
	[Address(RVA = "0x1B8B908", Offset = "0x1B87908", Length = "0x74")]
	public void RemoveNotifyLeaveLobbyRequested(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLeaveLobbyRequested(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001305")]
	[Address(RVA = "0x1B8B97C", Offset = "0x1B8797C", Length = "0x74")]
	public void RemoveNotifyLobbyInviteAccepted(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLobbyInviteAccepted(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001306")]
	[Address(RVA = "0x1B8B9F0", Offset = "0x1B879F0", Length = "0x74")]
	public void RemoveNotifyLobbyInviteReceived(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLobbyInviteReceived(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001307")]
	[Address(RVA = "0x1B8BA64", Offset = "0x1B87A64", Length = "0x74")]
	public void RemoveNotifyLobbyInviteRejected(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLobbyInviteRejected(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001308")]
	[Address(RVA = "0x1B8BAD8", Offset = "0x1B87AD8", Length = "0x74")]
	public void RemoveNotifyLobbyMemberStatusReceived(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLobbyMemberStatusReceived(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001309")]
	[Address(RVA = "0x1B8BB4C", Offset = "0x1B87B4C", Length = "0x74")]
	public void RemoveNotifyLobbyMemberUpdateReceived(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLobbyMemberUpdateReceived(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x600130A")]
	[Address(RVA = "0x1B8BBC0", Offset = "0x1B87BC0", Length = "0x74")]
	public void RemoveNotifyLobbyUpdateReceived(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLobbyUpdateReceived(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x600130B")]
	[Address(RVA = "0x1B8BC34", Offset = "0x1B87C34", Length = "0x74")]
	public void RemoveNotifyRTCRoomConnectionChanged(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyRTCRoomConnectionChanged(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x600130C")]
	[Address(RVA = "0x1B8BCA8", Offset = "0x1B87CA8", Length = "0x74")]
	public void RemoveNotifySendLobbyNativeInviteRequested(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifySendLobbyNativeInviteRequested(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x600130D")]
	[Address(RVA = "0x1B8BD1C", Offset = "0x1B87D1C", Length = "0x180")]
	public unsafe void SendInvite(ref SendInviteOptions options, object clientData, OnSendInviteCallback completionDelegate)
	{
		OnSendInviteCallback onSendInviteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onSendInviteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			SendInviteOptionsInternal options2 = default;
			ref SendInviteOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(SendInviteOptions*)1;
			SendInviteOptionsInternal sendInviteOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				sendInviteOptionsInternal = (SendInviteOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onSendInviteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(SendInviteOptions*)obj3;
				if (!flag3)
				{
					OnSendInviteCallbackInternal completionDelegate2 = OnSendInviteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_SendInvite(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			sendInviteOptionsInternal = (SendInviteOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600130E")]
	[Address(RVA = "0x1B8BFEC", Offset = "0x1B87FEC", Length = "0x17C")]
	public unsafe void UpdateLobby(ref UpdateLobbyOptions options, object clientData, OnUpdateLobbyCallback completionDelegate)
	{
		OnUpdateLobbyCallback onUpdateLobbyCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onUpdateLobbyCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UpdateLobbyOptionsInternal options2 = default;
			ref UpdateLobbyOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(UpdateLobbyOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v89 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onUpdateLobbyCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(UpdateLobbyOptions*)obj3;
				if (!flag2)
				{
					OnUpdateLobbyCallbackInternal completionDelegate2 = OnUpdateLobbyCallbackInternalImplementation.Delegate;
					Bindings.EOS_Lobby_UpdateLobby(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600130F")]
	[Address(RVA = "0x1B8C298", Offset = "0x1B88298", Length = "0xD8")]
	public Result UpdateLobbyModification(ref UpdateLobbyModificationOptions options, out LobbyModification outLobbyModificationHandle)
	{
		UpdateLobbyModificationOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDE688]
			object obj = 0;
			Result result = Bindings.EOS_Lobby_UpdateLobbyModification(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001310")]
	[Address(RVA = "0x1B8C3FC", Offset = "0x1B883FC", Length = "0x118")]
	static LobbyInterface()
	{
		// not recovered: Unmanaged memory load: [3CD9990]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDB2B8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDE690]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDCAC8]
		object obj4 = 0;
		Utf8String utf8String = (string)obj;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v63 @ X8_v4+98]
		object obj6 = 0;
		obj6 = utf8String;
		object obj7 = obj2;
		// not recovered: Method not found @1833880
		Utf8String utf8String2 = (string)obj3;
		object obj8 = obj2;
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+98]
		object obj10 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		Utf8String utf8String3 = (string)obj4;
		object obj11 = obj2;
		// not recovered: Unmanaged memory load: [v86 @ X8_v9+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v86 @ X8_v9+98]
		object obj13 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
	}
}
