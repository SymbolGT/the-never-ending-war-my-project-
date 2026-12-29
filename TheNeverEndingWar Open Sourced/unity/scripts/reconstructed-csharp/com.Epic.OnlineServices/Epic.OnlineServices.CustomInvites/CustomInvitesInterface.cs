using System;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000636")]
public sealed class CustomInvitesInterface : Handle
{
	[Token(Token = "0x4001108")]
	public const int ACCEPTREQUESTTOJOIN_API_LATEST = 1;

	[Token(Token = "0x4001109")]
	public const int ADDNOTIFYCUSTOMINVITEACCEPTED_API_LATEST = 1;

	[Token(Token = "0x400110A")]
	public const int ADDNOTIFYCUSTOMINVITERECEIVED_API_LATEST = 1;

	[Token(Token = "0x400110B")]
	public const int ADDNOTIFYCUSTOMINVITEREJECTED_API_LATEST = 1;

	[Token(Token = "0x400110C")]
	public const int ADDNOTIFYREQUESTTOJOINACCEPTED_API_LATEST = 1;

	[Token(Token = "0x400110D")]
	public const int ADDNOTIFYREQUESTTOJOINRECEIVED_API_LATEST = 1;

	[Token(Token = "0x400110E")]
	public const int ADDNOTIFYREQUESTTOJOINREJECTED_API_LATEST = 1;

	[Token(Token = "0x400110F")]
	public const int ADDNOTIFYREQUESTTOJOINRESPONSERECEIVED_API_LATEST = 1;

	[Token(Token = "0x4001110")]
	public const int ADDNOTIFYSENDCUSTOMNATIVEINVITEREQUESTED_API_LATEST = 1;

	[Token(Token = "0x4001111")]
	public const int DISABLEREQUESTTOJOIN_API_LATEST = 1;

	[Token(Token = "0x4001112")]
	public const int FINALIZEINVITE_API_LATEST = 1;

	[Token(Token = "0x4001113")]
	public const int MAX_PAYLOAD_LENGTH = 500;

	[Token(Token = "0x4001114")]
	public const int REJECTREQUESTTOJOIN_API_LATEST = 1;

	[Token(Token = "0x4001115")]
	public const int SENDCUSTOMINVITE_API_LATEST = 1;

	[Token(Token = "0x4001116")]
	public const int SENDREQUESTTOJOIN_API_LATEST = 1;

	[Token(Token = "0x4001117")]
	public const int SETCUSTOMINVITE_API_LATEST = 1;

	[Token(Token = "0x6001A25")]
	[Address(RVA = "0x1BA8CEC", Offset = "0x1BA4CEC", Length = "0x8")]
	public CustomInvitesInterface()
	{
	}

	[Token(Token = "0x6001A26")]
	[Address(RVA = "0x1BA8CF4", Offset = "0x1BA4CF4", Length = "0x8")]
	public CustomInvitesInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6001A27")]
	[Address(RVA = "0x1BA8CFC", Offset = "0x1BA4CFC", Length = "0x184")]
	public unsafe void AcceptRequestToJoin(ref AcceptRequestToJoinOptions options, object clientData, OnAcceptRequestToJoinCallback completionDelegate)
	{
		OnAcceptRequestToJoinCallback onAcceptRequestToJoinCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onAcceptRequestToJoinCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AcceptRequestToJoinOptionsInternal options2 = default;
			ref AcceptRequestToJoinOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AcceptRequestToJoinOptions*)1;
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
				obj5 = onAcceptRequestToJoinCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AcceptRequestToJoinOptions*)obj3;
				if (!flag2)
				{
					OnAcceptRequestToJoinCallbackInternal completionDelegate2 = OnAcceptRequestToJoinCallbackInternalImplementation.Delegate;
					Bindings.EOS_CustomInvites_AcceptRequestToJoin(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6001A28")]
	[Address(RVA = "0x1BA8F34", Offset = "0x1BA4F34", Length = "0x188")]
	public unsafe ulong AddNotifyCustomInviteAccepted(ref AddNotifyCustomInviteAcceptedOptions options, object clientData, OnCustomInviteAcceptedCallback notificationFn)
	{
		OnCustomInviteAcceptedCallback onCustomInviteAcceptedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onCustomInviteAcceptedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyCustomInviteAcceptedOptions reference = ref *(AddNotifyCustomInviteAcceptedOptions*)1;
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
				obj5 = onCustomInviteAcceptedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyCustomInviteAcceptedOptions*)obj3;
				if (!flag2)
				{
					OnCustomInviteAcceptedCallbackInternal notificationFn2 = OnCustomInviteAcceptedCallbackInternalImplementation.Delegate;
					AddNotifyCustomInviteAcceptedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_CustomInvites_AddNotifyCustomInviteAccepted(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x6001A29")]
	[Address(RVA = "0x1BA9170", Offset = "0x1BA5170", Length = "0x188")]
	public unsafe ulong AddNotifyCustomInviteReceived(ref AddNotifyCustomInviteReceivedOptions options, object clientData, OnCustomInviteReceivedCallback notificationFn)
	{
		OnCustomInviteReceivedCallback onCustomInviteReceivedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onCustomInviteReceivedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyCustomInviteReceivedOptions reference = ref *(AddNotifyCustomInviteReceivedOptions*)1;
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
				obj5 = onCustomInviteReceivedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyCustomInviteReceivedOptions*)obj3;
				if (!flag2)
				{
					OnCustomInviteReceivedCallbackInternal notificationFn2 = OnCustomInviteReceivedCallbackInternalImplementation.Delegate;
					AddNotifyCustomInviteReceivedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_CustomInvites_AddNotifyCustomInviteReceived(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x6001A2A")]
	[Address(RVA = "0x1BA93AC", Offset = "0x1BA53AC", Length = "0x188")]
	public unsafe ulong AddNotifyCustomInviteRejected(ref AddNotifyCustomInviteRejectedOptions options, object clientData, OnCustomInviteRejectedCallback notificationFn)
	{
		OnCustomInviteRejectedCallback onCustomInviteRejectedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onCustomInviteRejectedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyCustomInviteRejectedOptions reference = ref *(AddNotifyCustomInviteRejectedOptions*)1;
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
				obj5 = onCustomInviteRejectedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyCustomInviteRejectedOptions*)obj3;
				if (!flag2)
				{
					OnCustomInviteRejectedCallbackInternal notificationFn2 = OnCustomInviteRejectedCallbackInternalImplementation.Delegate;
					AddNotifyCustomInviteRejectedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_CustomInvites_AddNotifyCustomInviteRejected(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x6001A2B")]
	[Address(RVA = "0x1BA95E8", Offset = "0x1BA55E8", Length = "0x188")]
	public unsafe ulong AddNotifyRequestToJoinAccepted(ref AddNotifyRequestToJoinAcceptedOptions options, object clientData, OnRequestToJoinAcceptedCallback notificationFn)
	{
		OnRequestToJoinAcceptedCallback onRequestToJoinAcceptedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRequestToJoinAcceptedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyRequestToJoinAcceptedOptions reference = ref *(AddNotifyRequestToJoinAcceptedOptions*)1;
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
				obj5 = onRequestToJoinAcceptedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyRequestToJoinAcceptedOptions*)obj3;
				if (!flag2)
				{
					OnRequestToJoinAcceptedCallbackInternal notificationFn2 = OnRequestToJoinAcceptedCallbackInternalImplementation.Delegate;
					AddNotifyRequestToJoinAcceptedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_CustomInvites_AddNotifyRequestToJoinAccepted(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x6001A2C")]
	[Address(RVA = "0x1BA9824", Offset = "0x1BA5824", Length = "0x188")]
	public unsafe ulong AddNotifyRequestToJoinReceived(ref AddNotifyRequestToJoinReceivedOptions options, object clientData, OnRequestToJoinReceivedCallback notificationFn)
	{
		OnRequestToJoinReceivedCallback onRequestToJoinReceivedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRequestToJoinReceivedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyRequestToJoinReceivedOptions reference = ref *(AddNotifyRequestToJoinReceivedOptions*)1;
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
				obj5 = onRequestToJoinReceivedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyRequestToJoinReceivedOptions*)obj3;
				if (!flag2)
				{
					OnRequestToJoinReceivedCallbackInternal notificationFn2 = OnRequestToJoinReceivedCallbackInternalImplementation.Delegate;
					AddNotifyRequestToJoinReceivedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_CustomInvites_AddNotifyRequestToJoinReceived(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x6001A2D")]
	[Address(RVA = "0x1BA9A60", Offset = "0x1BA5A60", Length = "0x188")]
	public unsafe ulong AddNotifyRequestToJoinRejected(ref AddNotifyRequestToJoinRejectedOptions options, object clientData, OnRequestToJoinRejectedCallback notificationFn)
	{
		OnRequestToJoinRejectedCallback onRequestToJoinRejectedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRequestToJoinRejectedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyRequestToJoinRejectedOptions reference = ref *(AddNotifyRequestToJoinRejectedOptions*)1;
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
				obj5 = onRequestToJoinRejectedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyRequestToJoinRejectedOptions*)obj3;
				if (!flag2)
				{
					OnRequestToJoinRejectedCallbackInternal notificationFn2 = OnRequestToJoinRejectedCallbackInternalImplementation.Delegate;
					AddNotifyRequestToJoinRejectedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_CustomInvites_AddNotifyRequestToJoinRejected(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x6001A2E")]
	[Address(RVA = "0x1BA9C9C", Offset = "0x1BA5C9C", Length = "0x188")]
	public unsafe ulong AddNotifyRequestToJoinResponseReceived(ref AddNotifyRequestToJoinResponseReceivedOptions options, object clientData, OnRequestToJoinResponseReceivedCallback notificationFn)
	{
		OnRequestToJoinResponseReceivedCallback onRequestToJoinResponseReceivedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRequestToJoinResponseReceivedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyRequestToJoinResponseReceivedOptions reference = ref *(AddNotifyRequestToJoinResponseReceivedOptions*)1;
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
				obj5 = onRequestToJoinResponseReceivedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyRequestToJoinResponseReceivedOptions*)obj3;
				if (!flag2)
				{
					OnRequestToJoinResponseReceivedCallbackInternal notificationFn2 = OnRequestToJoinResponseReceivedCallbackInternalImplementation.Delegate;
					AddNotifyRequestToJoinResponseReceivedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_CustomInvites_AddNotifyRequestToJoinResponseReceived(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x6001A2F")]
	[Address(RVA = "0x1BA9ED8", Offset = "0x1BA5ED8", Length = "0x188")]
	public unsafe ulong AddNotifySendCustomNativeInviteRequested(ref AddNotifySendCustomNativeInviteRequestedOptions options, object clientData, OnSendCustomNativeInviteRequestedCallback notificationFn)
	{
		OnSendCustomNativeInviteRequestedCallback onSendCustomNativeInviteRequestedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onSendCustomNativeInviteRequestedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifySendCustomNativeInviteRequestedOptions reference = ref *(AddNotifySendCustomNativeInviteRequestedOptions*)1;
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
				obj5 = onSendCustomNativeInviteRequestedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifySendCustomNativeInviteRequestedOptions*)obj3;
				if (!flag2)
				{
					OnSendCustomNativeInviteRequestedCallbackInternal notificationFn2 = OnSendCustomNativeInviteRequestedCallbackInternalImplementation.Delegate;
					AddNotifySendCustomNativeInviteRequestedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_CustomInvites_AddNotifySendCustomNativeInviteRequested(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x6001A30")]
	[Address(RVA = "0x1BAA114", Offset = "0x1BA6114", Length = "0x88")]
	public Result DisableRequestToJoin(ref DisableRequestToJoinOptions options)
	{
		if ((object)this != null)
		{
			DisableRequestToJoinOptionsInternal options2 = default;
			Result result = Bindings.EOS_CustomInvites_DisableRequestToJoin(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001A31")]
	[Address(RVA = "0x1BAA1A8", Offset = "0x1BA61A8", Length = "0xA4")]
	public Result FinalizeInvite(ref FinalizeInviteOptions options)
	{
		FinalizeInviteOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_CustomInvites_FinalizeInvite(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001A32")]
	[Address(RVA = "0x1BAA2F4", Offset = "0x1BA62F4", Length = "0x184")]
	public unsafe void RejectRequestToJoin(ref RejectRequestToJoinOptions options, object clientData, OnRejectRequestToJoinCallback completionDelegate)
	{
		OnRejectRequestToJoinCallback onRejectRequestToJoinCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRejectRequestToJoinCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			RejectRequestToJoinOptionsInternal options2 = default;
			ref RejectRequestToJoinOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(RejectRequestToJoinOptions*)1;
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
				obj5 = onRejectRequestToJoinCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(RejectRequestToJoinOptions*)obj3;
				if (!flag2)
				{
					OnRejectRequestToJoinCallbackInternal completionDelegate2 = OnRejectRequestToJoinCallbackInternalImplementation.Delegate;
					Bindings.EOS_CustomInvites_RejectRequestToJoin(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6001A33")]
	[Address(RVA = "0x1BAA5B8", Offset = "0x1BA65B8", Length = "0x74")]
	public void RemoveNotifyCustomInviteAccepted(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyCustomInviteAccepted(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001A34")]
	[Address(RVA = "0x1BAA62C", Offset = "0x1BA662C", Length = "0x74")]
	public void RemoveNotifyCustomInviteReceived(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyCustomInviteReceived(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001A35")]
	[Address(RVA = "0x1BAA6A0", Offset = "0x1BA66A0", Length = "0x74")]
	public void RemoveNotifyCustomInviteRejected(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyCustomInviteRejected(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001A36")]
	[Address(RVA = "0x1BAA714", Offset = "0x1BA6714", Length = "0x74")]
	public void RemoveNotifyRequestToJoinAccepted(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyRequestToJoinAccepted(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001A37")]
	[Address(RVA = "0x1BAA788", Offset = "0x1BA6788", Length = "0x74")]
	public void RemoveNotifyRequestToJoinReceived(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyRequestToJoinReceived(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001A38")]
	[Address(RVA = "0x1BAA7FC", Offset = "0x1BA67FC", Length = "0x74")]
	public void RemoveNotifyRequestToJoinRejected(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyRequestToJoinRejected(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001A39")]
	[Address(RVA = "0x1BAA870", Offset = "0x1BA6870", Length = "0x74")]
	public void RemoveNotifyRequestToJoinResponseReceived(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyRequestToJoinResponseReceived(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001A3A")]
	[Address(RVA = "0x1BAA8E4", Offset = "0x1BA68E4", Length = "0x74")]
	public void RemoveNotifySendCustomNativeInviteRequested(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifySendCustomNativeInviteRequested(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001A3B")]
	[Address(RVA = "0x1BAA958", Offset = "0x1BA6958", Length = "0x180")]
	public unsafe void SendCustomInvite(ref SendCustomInviteOptions options, object clientData, OnSendCustomInviteCallback completionDelegate)
	{
		OnSendCustomInviteCallback onSendCustomInviteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onSendCustomInviteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			SendCustomInviteOptionsInternal options2 = default;
			ref SendCustomInviteOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(SendCustomInviteOptions*)1;
			SendCustomInviteOptionsInternal sendCustomInviteOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				sendCustomInviteOptionsInternal = (SendCustomInviteOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onSendCustomInviteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(SendCustomInviteOptions*)obj3;
				if (!flag3)
				{
					OnSendCustomInviteCallbackInternal completionDelegate2 = OnSendCustomInviteCallbackInternalImplementation.Delegate;
					Bindings.EOS_CustomInvites_SendCustomInvite(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			sendCustomInviteOptionsInternal = (SendCustomInviteOptionsInternal)0;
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

	[Token(Token = "0x6001A3C")]
	[Address(RVA = "0x1BAAC34", Offset = "0x1BA6C34", Length = "0x184")]
	public unsafe void SendRequestToJoin(ref SendRequestToJoinOptions options, object clientData, OnSendRequestToJoinCallback completionDelegate)
	{
		OnSendRequestToJoinCallback onSendRequestToJoinCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onSendRequestToJoinCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			SendRequestToJoinOptionsInternal options2 = default;
			ref SendRequestToJoinOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(SendRequestToJoinOptions*)1;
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
				obj5 = onSendRequestToJoinCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(SendRequestToJoinOptions*)obj3;
				if (!flag2)
				{
					OnSendRequestToJoinCallbackInternal completionDelegate2 = OnSendRequestToJoinCallbackInternalImplementation.Delegate;
					Bindings.EOS_CustomInvites_SendRequestToJoin(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6001A3D")]
	[Address(RVA = "0x1BAAEF8", Offset = "0x1BA6EF8", Length = "0xA0")]
	public Result SetCustomInvite(ref SetCustomInviteOptions options)
	{
		SetCustomInviteOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_CustomInvites_SetCustomInvite(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}
}
