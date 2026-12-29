using System;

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
		: base(innerHandle)
	{
	}

	[Token(Token = "0x60008F4")]
	[Address(RVA = "0x1B5E080", Offset = "0x1B5A080", Length = "0x198")]
	public unsafe ulong AddNotifyJoinSessionAccepted(ref AddNotifyJoinSessionAcceptedOptions options, object clientData, OnJoinSessionAcceptedCallback notificationFn)
	{
		OnJoinSessionAcceptedCallback onJoinSessionAcceptedCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onJoinSessionAcceptedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyJoinSessionAcceptedOptionsInternal options2 = default;
			ref AddNotifyJoinSessionAcceptedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(AddNotifyJoinSessionAcceptedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v87 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				if (flag2)
				{
					goto IL_01c4;
				}
				if (array.Length == 0)
				{
					goto IL_01dc;
				}
				object obj5 = array + 32;
				obj5 = onJoinSessionAcceptedCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyJoinSessionAcceptedOptions*)obj6;
				if (!flag3)
				{
					OnJoinSessionAcceptedCallbackInternal notificationFn2 = OnJoinSessionAcceptedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_Sessions_AddNotifyJoinSessionAccepted(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_01c4;
		IL_01c4:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01dc;
		IL_01dc:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60008F5")]
	[Address(RVA = "0x1B5E218", Offset = "0x1B5A218", Length = "0x198")]
	public unsafe ulong AddNotifyLeaveSessionRequested(ref AddNotifyLeaveSessionRequestedOptions options, object clientData, OnLeaveSessionRequestedCallback notificationFn)
	{
		OnLeaveSessionRequestedCallback onLeaveSessionRequestedCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onLeaveSessionRequestedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyLeaveSessionRequestedOptionsInternal options2 = default;
			ref AddNotifyLeaveSessionRequestedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(AddNotifyLeaveSessionRequestedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v87 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				if (flag2)
				{
					goto IL_01c4;
				}
				if (array.Length == 0)
				{
					goto IL_01dc;
				}
				object obj5 = array + 32;
				obj5 = onLeaveSessionRequestedCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyLeaveSessionRequestedOptions*)obj6;
				if (!flag3)
				{
					OnLeaveSessionRequestedCallbackInternal notificationFn2 = OnLeaveSessionRequestedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_Sessions_AddNotifyLeaveSessionRequested(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_01c4;
		IL_01c4:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01dc;
		IL_01dc:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60008F6")]
	[Address(RVA = "0x1B5E3B0", Offset = "0x1B5A3B0", Length = "0x198")]
	public unsafe ulong AddNotifySendSessionNativeInviteRequested(ref AddNotifySendSessionNativeInviteRequestedOptions options, object clientData, OnSendSessionNativeInviteRequestedCallback notificationFn)
	{
		OnSendSessionNativeInviteRequestedCallback onSendSessionNativeInviteRequestedCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onSendSessionNativeInviteRequestedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifySendSessionNativeInviteRequestedOptionsInternal options2 = default;
			ref AddNotifySendSessionNativeInviteRequestedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(AddNotifySendSessionNativeInviteRequestedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v87 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				if (flag2)
				{
					goto IL_01c4;
				}
				if (array.Length == 0)
				{
					goto IL_01dc;
				}
				object obj5 = array + 32;
				obj5 = onSendSessionNativeInviteRequestedCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifySendSessionNativeInviteRequestedOptions*)obj6;
				if (!flag3)
				{
					OnSendSessionNativeInviteRequestedCallbackInternal notificationFn2 = OnSendSessionNativeInviteRequestedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_Sessions_AddNotifySendSessionNativeInviteRequested(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_01c4;
		IL_01c4:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01dc;
		IL_01dc:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60008F7")]
	[Address(RVA = "0x1B5E548", Offset = "0x1B5A548", Length = "0x198")]
	public unsafe ulong AddNotifySessionInviteAccepted(ref AddNotifySessionInviteAcceptedOptions options, object clientData, OnSessionInviteAcceptedCallback notificationFn)
	{
		OnSessionInviteAcceptedCallback onSessionInviteAcceptedCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onSessionInviteAcceptedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifySessionInviteAcceptedOptionsInternal options2 = default;
			ref AddNotifySessionInviteAcceptedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(AddNotifySessionInviteAcceptedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v87 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				if (flag2)
				{
					goto IL_01c4;
				}
				if (array.Length == 0)
				{
					goto IL_01dc;
				}
				object obj5 = array + 32;
				obj5 = onSessionInviteAcceptedCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifySessionInviteAcceptedOptions*)obj6;
				if (!flag3)
				{
					OnSessionInviteAcceptedCallbackInternal notificationFn2 = OnSessionInviteAcceptedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_Sessions_AddNotifySessionInviteAccepted(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_01c4;
		IL_01c4:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01dc;
		IL_01dc:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60008F8")]
	[Address(RVA = "0x1B5E6E0", Offset = "0x1B5A6E0", Length = "0x198")]
	public unsafe ulong AddNotifySessionInviteReceived(ref AddNotifySessionInviteReceivedOptions options, object clientData, OnSessionInviteReceivedCallback notificationFn)
	{
		OnSessionInviteReceivedCallback onSessionInviteReceivedCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onSessionInviteReceivedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifySessionInviteReceivedOptionsInternal options2 = default;
			ref AddNotifySessionInviteReceivedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(AddNotifySessionInviteReceivedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v87 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				if (flag2)
				{
					goto IL_01c4;
				}
				if (array.Length == 0)
				{
					goto IL_01dc;
				}
				object obj5 = array + 32;
				obj5 = onSessionInviteReceivedCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifySessionInviteReceivedOptions*)obj6;
				if (!flag3)
				{
					OnSessionInviteReceivedCallbackInternal notificationFn2 = OnSessionInviteReceivedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_Sessions_AddNotifySessionInviteReceived(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_01c4;
		IL_01c4:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01dc;
		IL_01dc:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60008F9")]
	[Address(RVA = "0x1B5E878", Offset = "0x1B5A878", Length = "0x198")]
	public unsafe ulong AddNotifySessionInviteRejected(ref AddNotifySessionInviteRejectedOptions options, object clientData, OnSessionInviteRejectedCallback notificationFn)
	{
		OnSessionInviteRejectedCallback onSessionInviteRejectedCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onSessionInviteRejectedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifySessionInviteRejectedOptionsInternal options2 = default;
			ref AddNotifySessionInviteRejectedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(AddNotifySessionInviteRejectedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v87 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				if (flag2)
				{
					goto IL_01c4;
				}
				if (array.Length == 0)
				{
					goto IL_01dc;
				}
				object obj5 = array + 32;
				obj5 = onSessionInviteRejectedCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifySessionInviteRejectedOptions*)obj6;
				if (!flag3)
				{
					OnSessionInviteRejectedCallbackInternal notificationFn2 = OnSessionInviteRejectedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_Sessions_AddNotifySessionInviteRejected(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_01c4;
		IL_01c4:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01dc;
		IL_01dc:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x60008FA")]
	[Address(RVA = "0x1B5EA10", Offset = "0x1B5AA10", Length = "0xD8")]
	public Result CopyActiveSessionHandle(ref CopyActiveSessionHandleOptions options, out ActiveSession outSessionHandle)
	{
		CopyActiveSessionHandleOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDCA50]
			object obj = 0;
			Result result = Bindings.EOS_Sessions_CopyActiveSessionHandle(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60008FB")]
	[Address(RVA = "0x1B5EAE8", Offset = "0x1B5AAE8", Length = "0xD8")]
	public Result CopySessionHandleByInviteId(ref CopySessionHandleByInviteIdOptions options, out SessionDetails outSessionHandle)
	{
		CopySessionHandleByInviteIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDC990]
			object obj = 0;
			Result result = Bindings.EOS_Sessions_CopySessionHandleByInviteId(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60008FC")]
	[Address(RVA = "0x1B5EBC0", Offset = "0x1B5ABC0", Length = "0xD8")]
	public Result CopySessionHandleByUiEventId(ref CopySessionHandleByUiEventIdOptions options, out SessionDetails outSessionHandle)
	{
		CopySessionHandleByUiEventIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDC990]
			object obj = 0;
			Result result = Bindings.EOS_Sessions_CopySessionHandleByUiEventId(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60008FD")]
	[Address(RVA = "0x1B5EC98", Offset = "0x1B5AC98", Length = "0xD8")]
	public Result CopySessionHandleForPresence(ref CopySessionHandleForPresenceOptions options, out SessionDetails outSessionHandle)
	{
		CopySessionHandleForPresenceOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDC990]
			object obj = 0;
			Result result = Bindings.EOS_Sessions_CopySessionHandleForPresence(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60008FE")]
	[Address(RVA = "0x1B5ED70", Offset = "0x1B5AD70", Length = "0xE4")]
	public Result CreateSessionModification(ref CreateSessionModificationOptions options, out SessionModification outSessionModificationHandle)
	{
		CreateSessionModificationOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDCA58]
			object obj = 0;
			Result result = Bindings.EOS_Sessions_CreateSessionModification(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60008FF")]
	[Address(RVA = "0x1B5EE54", Offset = "0x1B5AE54", Length = "0xD8")]
	public Result CreateSessionSearch(ref CreateSessionSearchOptions options, out SessionSearch outSessionSearchHandle)
	{
		CreateSessionSearchOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDCA60]
			object obj = 0;
			Result result = Bindings.EOS_Sessions_CreateSessionSearch(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000900")]
	[Address(RVA = "0x1B5EF2C", Offset = "0x1B5AF2C", Length = "0x180")]
	public unsafe void DestroySession(ref DestroySessionOptions options, object clientData, OnDestroySessionCallback completionDelegate)
	{
		OnDestroySessionCallback onDestroySessionCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onDestroySessionCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			DestroySessionOptionsInternal options2 = default;
			ref DestroySessionOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(DestroySessionOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v90 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				if (flag2)
				{
					goto IL_018b;
				}
				object obj5 = array + 32;
				obj5 = onDestroySessionCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(DestroySessionOptions*)obj6;
				if (!flag3)
				{
					OnDestroySessionCallbackInternal completionDelegate2 = OnDestroySessionCallbackInternalImplementation.Delegate;
					Bindings.EOS_Sessions_DestroySession(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_018b;
		IL_018b:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000901")]
	[Address(RVA = "0x1B5F0AC", Offset = "0x1B5B0AC", Length = "0xA0")]
	public Result DumpSessionState(ref DumpSessionStateOptions options)
	{
		DumpSessionStateOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Sessions_DumpSessionState(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000902")]
	[Address(RVA = "0x1B5F14C", Offset = "0x1B5B14C", Length = "0x180")]
	public unsafe void EndSession(ref EndSessionOptions options, object clientData, OnEndSessionCallback completionDelegate)
	{
		OnEndSessionCallback onEndSessionCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onEndSessionCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			EndSessionOptionsInternal options2 = default;
			ref EndSessionOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(EndSessionOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v90 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				if (flag2)
				{
					goto IL_018b;
				}
				object obj5 = array + 32;
				obj5 = onEndSessionCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(EndSessionOptions*)obj6;
				if (!flag3)
				{
					OnEndSessionCallbackInternal completionDelegate2 = OnEndSessionCallbackInternalImplementation.Delegate;
					Bindings.EOS_Sessions_EndSession(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_018b;
		IL_018b:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000903")]
	[Address(RVA = "0x1B5F2CC", Offset = "0x1B5B2CC", Length = "0xA0")]
	public uint GetInviteCount(ref GetInviteCountOptions options)
	{
		GetInviteCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Sessions_GetInviteCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6000904")]
	[Address(RVA = "0x1B5F36C", Offset = "0x1B5B36C", Length = "0xEC")]
	public Result GetInviteIdByIndex(ref GetInviteIdByIndexOptions options, out Utf8String outBuffer)
	{
		GetInviteIdByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr intPtr = Helper.AddAllocation(65);
		if ((object)this != null)
		{
			int inOutBufferLength = default;
			Result result = Bindings.EOS_Sessions_GetInviteIdByIndex(base.InnerHandle__BackingField, ref options2, intPtr, ref inOutBufferLength);
			Helper.Dispose(ref options2);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000905")]
	[Address(RVA = "0x1B5F458", Offset = "0x1B5B458", Length = "0xA4")]
	public Result IsUserInSession(ref IsUserInSessionOptions options)
	{
		IsUserInSessionOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Sessions_IsUserInSession(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000906")]
	[Address(RVA = "0x1B5F4FC", Offset = "0x1B5B4FC", Length = "0x188")]
	public unsafe void JoinSession(ref JoinSessionOptions options, object clientData, OnJoinSessionCallback completionDelegate)
	{
		OnJoinSessionCallback onJoinSessionCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onJoinSessionCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			JoinSessionOptionsInternal options2 = default;
			ref JoinSessionOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(JoinSessionOptions*)1;
			JoinSessionOptionsInternal joinSessionOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v95 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				joinSessionOptionsInternal = (JoinSessionOptionsInternal)0;
				if (flag2)
				{
					goto IL_019d;
				}
				object obj5 = array + 32;
				obj5 = onJoinSessionCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(JoinSessionOptions*)obj6;
				if (!flag3)
				{
					OnJoinSessionCallbackInternal completionDelegate2 = OnJoinSessionCallbackInternalImplementation.Delegate;
					Bindings.EOS_Sessions_JoinSession(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			joinSessionOptionsInternal = (JoinSessionOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_019d;
		IL_019d:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000907")]
	[Address(RVA = "0x1B5F684", Offset = "0x1B5B684", Length = "0x17C")]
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
					Bindings.EOS_Sessions_QueryInvites(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000908")]
	[Address(RVA = "0x1B5F800", Offset = "0x1B5B800", Length = "0x180")]
	public unsafe void RegisterPlayers(ref RegisterPlayersOptions options, object clientData, OnRegisterPlayersCallback completionDelegate)
	{
		OnRegisterPlayersCallback onRegisterPlayersCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRegisterPlayersCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			RegisterPlayersOptionsInternal options2 = default;
			ref RegisterPlayersOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(RegisterPlayersOptions*)1;
			RegisterPlayersOptionsInternal registerPlayersOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				registerPlayersOptionsInternal = (RegisterPlayersOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onRegisterPlayersCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(RegisterPlayersOptions*)obj3;
				if (!flag3)
				{
					OnRegisterPlayersCallbackInternal completionDelegate2 = OnRegisterPlayersCallbackInternalImplementation.Delegate;
					Bindings.EOS_Sessions_RegisterPlayers(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			registerPlayersOptionsInternal = (RegisterPlayersOptionsInternal)0;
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

	[Token(Token = "0x6000909")]
	[Address(RVA = "0x1B5F980", Offset = "0x1B5B980", Length = "0x184")]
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
					Bindings.EOS_Sessions_RejectInvite(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x600090A")]
	[Address(RVA = "0x1B5FB04", Offset = "0x1B5BB04", Length = "0x74")]
	public void RemoveNotifyJoinSessionAccepted(ulong inId)
	{
		Bindings.EOS_Sessions_RemoveNotifyJoinSessionAccepted(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x600090B")]
	[Address(RVA = "0x1B5FB78", Offset = "0x1B5BB78", Length = "0x74")]
	public void RemoveNotifyLeaveSessionRequested(ulong inId)
	{
		Bindings.EOS_Sessions_RemoveNotifyLeaveSessionRequested(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x600090C")]
	[Address(RVA = "0x1B5FBEC", Offset = "0x1B5BBEC", Length = "0x74")]
	public void RemoveNotifySendSessionNativeInviteRequested(ulong inId)
	{
		Bindings.EOS_Sessions_RemoveNotifySendSessionNativeInviteRequested(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x600090D")]
	[Address(RVA = "0x1B5FC60", Offset = "0x1B5BC60", Length = "0x74")]
	public void RemoveNotifySessionInviteAccepted(ulong inId)
	{
		Bindings.EOS_Sessions_RemoveNotifySessionInviteAccepted(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x600090E")]
	[Address(RVA = "0x1B5FCD4", Offset = "0x1B5BCD4", Length = "0x74")]
	public void RemoveNotifySessionInviteReceived(ulong inId)
	{
		Bindings.EOS_Sessions_RemoveNotifySessionInviteReceived(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x600090F")]
	[Address(RVA = "0x1B5FD48", Offset = "0x1B5BD48", Length = "0x74")]
	public void RemoveNotifySessionInviteRejected(ulong inId)
	{
		Bindings.EOS_Sessions_RemoveNotifySessionInviteRejected(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6000910")]
	[Address(RVA = "0x1B5FDBC", Offset = "0x1B5BDBC", Length = "0x180")]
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
					Bindings.EOS_Sessions_SendInvite(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000911")]
	[Address(RVA = "0x1B5FF3C", Offset = "0x1B5BF3C", Length = "0x17C")]
	public unsafe void StartSession(ref StartSessionOptions options, object clientData, OnStartSessionCallback completionDelegate)
	{
		OnStartSessionCallback onStartSessionCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onStartSessionCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			StartSessionOptionsInternal options2 = default;
			ref StartSessionOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(StartSessionOptions*)1;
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
				obj5 = onStartSessionCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(StartSessionOptions*)obj3;
				if (!flag2)
				{
					OnStartSessionCallbackInternal completionDelegate2 = OnStartSessionCallbackInternalImplementation.Delegate;
					Bindings.EOS_Sessions_StartSession(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000912")]
	[Address(RVA = "0x1B60134", Offset = "0x1B5C134", Length = "0x180")]
	public unsafe void UnregisterPlayers(ref UnregisterPlayersOptions options, object clientData, OnUnregisterPlayersCallback completionDelegate)
	{
		OnUnregisterPlayersCallback onUnregisterPlayersCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onUnregisterPlayersCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UnregisterPlayersOptionsInternal options2 = default;
			ref UnregisterPlayersOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(UnregisterPlayersOptions*)1;
			UnregisterPlayersOptionsInternal unregisterPlayersOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				unregisterPlayersOptionsInternal = (UnregisterPlayersOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onUnregisterPlayersCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(UnregisterPlayersOptions*)obj3;
				if (!flag3)
				{
					OnUnregisterPlayersCallbackInternal completionDelegate2 = OnUnregisterPlayersCallbackInternalImplementation.Delegate;
					Bindings.EOS_Sessions_UnregisterPlayers(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			unregisterPlayersOptionsInternal = (UnregisterPlayersOptionsInternal)0;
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

	[Token(Token = "0x6000913")]
	[Address(RVA = "0x1B6035C", Offset = "0x1B5C35C", Length = "0x17C")]
	public unsafe void UpdateSession(ref UpdateSessionOptions options, object clientData, OnUpdateSessionCallback completionDelegate)
	{
		OnUpdateSessionCallback onUpdateSessionCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onUpdateSessionCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UpdateSessionOptionsInternal options2 = default;
			ref UpdateSessionOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(UpdateSessionOptions*)1;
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
				obj5 = onUpdateSessionCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(UpdateSessionOptions*)obj3;
				if (!flag2)
				{
					OnUpdateSessionCallbackInternal completionDelegate2 = OnUpdateSessionCallbackInternalImplementation.Delegate;
					Bindings.EOS_Sessions_UpdateSession(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000914")]
	[Address(RVA = "0x1B60554", Offset = "0x1B5C554", Length = "0xD4")]
	public Result UpdateSessionModification(ref UpdateSessionModificationOptions options, out SessionModification outSessionModificationHandle)
	{
		UpdateSessionModificationOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDCA58]
			object obj = 0;
			Result result = Bindings.EOS_Sessions_UpdateSessionModification(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000915")]
	[Address(RVA = "0x1B606A4", Offset = "0x1B5C6A4", Length = "0x154")]
	static SessionsInterface()
	{
		// not recovered: Unmanaged memory load: [3CD9990]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDCAB8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDCAC0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDCAC8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDCAD0]
		object obj5 = 0;
		Utf8String utf8String = (string)obj;
		object obj6 = obj2;
		// not recovered: Unmanaged memory load: [v67 @ X8_v4+98]
		object obj7 = 0;
		obj7 = utf8String;
		object obj8 = obj2;
		// not recovered: Method not found @1833880
		Utf8String utf8String2 = (string)obj3;
		object obj9 = obj2;
		// not recovered: Unmanaged memory load: [v82 @ X8_v7+98]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v82 @ X8_v7+98]
		object obj11 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		Utf8String utf8String3 = (string)obj4;
		object obj12 = obj2;
		// not recovered: Unmanaged memory load: [v93 @ X8_v9+98]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v93 @ X8_v9+98]
		object obj14 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		Utf8String utf8String4 = (string)obj5;
		object obj15 = obj2;
		// not recovered: Unmanaged memory load: [v102 @ X8_v11+98]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [v102 @ X8_v11+98]
		object obj17 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
	}
}
