using System;
using Epic.OnlineServices.RTCAudio;
using Epic.OnlineServices.RTCData;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002F4")]
public sealed class RTCInterface : Handle
{
	[Token(Token = "0x40008A5")]
	public const int ADDNOTIFYDISCONNECTED_API_LATEST = 1;

	[Token(Token = "0x40008A6")]
	public const int ADDNOTIFYPARTICIPANTSTATUSCHANGED_API_LATEST = 1;

	[Token(Token = "0x40008A7")]
	public const int ADDNOTIFYROOMBEFOREJOIN_API_LATEST = 1;

	[Token(Token = "0x40008A8")]
	public const int ADDNOTIFYROOMSTATISTICSUPDATED_API_LATEST = 1;

	[Token(Token = "0x40008A9")]
	public const int BLOCKPARTICIPANT_API_LATEST = 1;

	[Token(Token = "0x40008AA")]
	public const int JOINROOM_API_LATEST = 1;

	[Token(Token = "0x40008AB")]
	public const int LEAVEROOM_API_LATEST = 1;

	[Token(Token = "0x40008AC")]
	public const int OPTION_API_LATEST = 1;

	[Token(Token = "0x40008AD")]
	public const int OPTION_KEY_MAXCHARCOUNT = 256;

	[Token(Token = "0x40008AE")]
	public const int OPTION_VALUE_MAXCHARCOUNT = 256;

	[Token(Token = "0x40008AF")]
	public const int PARTICIPANTMETADATA_API_LATEST = 1;

	[Token(Token = "0x40008B0")]
	public const int PARTICIPANTMETADATA_KEY_MAXCHARCOUNT = 256;

	[Token(Token = "0x40008B1")]
	public const int PARTICIPANTMETADATA_VALUE_MAXCHARCOUNT = 256;

	[Token(Token = "0x40008B2")]
	public const int SETROOMSETTING_API_LATEST = 1;

	[Token(Token = "0x40008B3")]
	public const int SETSETTING_API_LATEST = 1;

	[Token(Token = "0x6000DE8")]
	[Address(RVA = "0x1B74648", Offset = "0x1B70648", Length = "0x8")]
	public RTCInterface()
	{
	}

	[Token(Token = "0x6000DE9")]
	[Address(RVA = "0x1B74650", Offset = "0x1B70650", Length = "0x8")]
	public RTCInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6000DEA")]
	[Address(RVA = "0x1B74658", Offset = "0x1B70658", Length = "0x19C")]
	public unsafe ulong AddNotifyDisconnected(ref AddNotifyDisconnectedOptions options, object clientData, OnDisconnectedCallback completionDelegate)
	{
		OnDisconnectedCallback onDisconnectedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onDisconnectedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyDisconnectedOptionsInternal options2 = default;
			ref AddNotifyDisconnectedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyDisconnectedOptions*)1;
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
				obj5 = onDisconnectedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyDisconnectedOptions*)obj3;
				if (!flag2)
				{
					OnDisconnectedCallbackInternal completionDelegate2 = OnDisconnectedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_RTC_AddNotifyDisconnected(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000DEB")]
	[Address(RVA = "0x1B747F4", Offset = "0x1B707F4", Length = "0x19C")]
	public unsafe ulong AddNotifyParticipantStatusChanged(ref AddNotifyParticipantStatusChangedOptions options, object clientData, OnParticipantStatusChangedCallback completionDelegate)
	{
		OnParticipantStatusChangedCallback onParticipantStatusChangedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onParticipantStatusChangedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyParticipantStatusChangedOptionsInternal options2 = default;
			ref AddNotifyParticipantStatusChangedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyParticipantStatusChangedOptions*)1;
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
				obj5 = onParticipantStatusChangedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyParticipantStatusChangedOptions*)obj3;
				if (!flag2)
				{
					OnParticipantStatusChangedCallbackInternal completionDelegate2 = OnParticipantStatusChangedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_RTC_AddNotifyParticipantStatusChanged(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000DEC")]
	[Address(RVA = "0x1B74990", Offset = "0x1B70990", Length = "0x194")]
	public unsafe ulong AddNotifyRoomBeforeJoin(ref AddNotifyRoomBeforeJoinOptions options, object clientData, OnRoomBeforeJoinCallback completionDelegate)
	{
		OnRoomBeforeJoinCallback onRoomBeforeJoinCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRoomBeforeJoinCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyRoomBeforeJoinOptionsInternal options2 = default;
			ref AddNotifyRoomBeforeJoinOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyRoomBeforeJoinOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v89 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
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
				obj5 = onRoomBeforeJoinCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyRoomBeforeJoinOptions*)obj3;
				if (!flag2)
				{
					OnRoomBeforeJoinCallbackInternal completionDelegate2 = OnRoomBeforeJoinCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_RTC_AddNotifyRoomBeforeJoin(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000DED")]
	[Address(RVA = "0x1B74B24", Offset = "0x1B70B24", Length = "0x19C")]
	public unsafe ulong AddNotifyRoomStatisticsUpdated(ref AddNotifyRoomStatisticsUpdatedOptions options, object clientData, OnRoomStatisticsUpdatedCallback completionDelegate)
	{
		OnRoomStatisticsUpdatedCallback onRoomStatisticsUpdatedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRoomStatisticsUpdatedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyRoomStatisticsUpdatedOptionsInternal options2 = default;
			ref AddNotifyRoomStatisticsUpdatedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyRoomStatisticsUpdatedOptions*)1;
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
				obj5 = onRoomStatisticsUpdatedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyRoomStatisticsUpdatedOptions*)obj3;
				if (!flag2)
				{
					OnRoomStatisticsUpdatedCallbackInternal completionDelegate2 = OnRoomStatisticsUpdatedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_RTC_AddNotifyRoomStatisticsUpdated(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000DEE")]
	[Address(RVA = "0x1B74CC0", Offset = "0x1B70CC0", Length = "0x184")]
	public unsafe void BlockParticipant(ref BlockParticipantOptions options, object clientData, OnBlockParticipantCallback completionDelegate)
	{
		OnBlockParticipantCallback onBlockParticipantCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onBlockParticipantCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			BlockParticipantOptionsInternal options2 = default;
			ref BlockParticipantOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(BlockParticipantOptions*)1;
			BlockParticipantOptionsInternal blockParticipantOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v94 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				blockParticipantOptionsInternal = (BlockParticipantOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onBlockParticipantCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(BlockParticipantOptions*)obj3;
				if (!flag3)
				{
					OnBlockParticipantCallbackInternal completionDelegate2 = OnBlockParticipantCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTC_BlockParticipant(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			blockParticipantOptionsInternal = (BlockParticipantOptionsInternal)0;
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

	[Token(Token = "0x6000DEF")]
	[Address(RVA = "0x1B74E44", Offset = "0x1B70E44", Length = "0xA0")]
	public RTCAudioInterface GetAudioInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDD7A0]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_RTC_GetAudioInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			RTCAudioInterface result = default;
			return result;
		}
		return (RTCAudioInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000DF0")]
	[Address(RVA = "0x1B74EE4", Offset = "0x1B70EE4", Length = "0xA0")]
	public RTCDataInterface GetDataInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDD7A8]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_RTC_GetDataInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			RTCDataInterface result = default;
			return result;
		}
		return (RTCDataInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000DF1")]
	[Address(RVA = "0x1B74F84", Offset = "0x1B70F84", Length = "0x184")]
	public unsafe void JoinRoom(ref JoinRoomOptions options, object clientData, OnJoinRoomCallback completionDelegate)
	{
		OnJoinRoomCallback onJoinRoomCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onJoinRoomCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			JoinRoomOptionsInternal options2 = default;
			ref JoinRoomOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(JoinRoomOptions*)1;
			JoinRoomOptionsInternal joinRoomOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v97 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				joinRoomOptionsInternal = (JoinRoomOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onJoinRoomCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(JoinRoomOptions*)obj3;
				if (!flag3)
				{
					OnJoinRoomCallbackInternal completionDelegate2 = OnJoinRoomCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTC_JoinRoom(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			joinRoomOptionsInternal = (JoinRoomOptionsInternal)0;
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

	[Token(Token = "0x6000DF2")]
	[Address(RVA = "0x1B75108", Offset = "0x1B71108", Length = "0x184")]
	public unsafe void LeaveRoom(ref LeaveRoomOptions options, object clientData, OnLeaveRoomCallback completionDelegate)
	{
		OnLeaveRoomCallback onLeaveRoomCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onLeaveRoomCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			LeaveRoomOptionsInternal options2 = default;
			ref LeaveRoomOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(LeaveRoomOptions*)1;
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
				obj5 = onLeaveRoomCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(LeaveRoomOptions*)obj3;
				if (!flag2)
				{
					OnLeaveRoomCallbackInternal completionDelegate2 = OnLeaveRoomCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTC_LeaveRoom(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000DF3")]
	[Address(RVA = "0x1B7528C", Offset = "0x1B7128C", Length = "0x74")]
	public void RemoveNotifyDisconnected(ulong notificationId)
	{
		Bindings.EOS_RTC_RemoveNotifyDisconnected(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6000DF4")]
	[Address(RVA = "0x1B75300", Offset = "0x1B71300", Length = "0x74")]
	public void RemoveNotifyParticipantStatusChanged(ulong notificationId)
	{
		Bindings.EOS_RTC_RemoveNotifyParticipantStatusChanged(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6000DF5")]
	[Address(RVA = "0x1B75374", Offset = "0x1B71374", Length = "0x74")]
	public void RemoveNotifyRoomBeforeJoin(ulong notificationId)
	{
		Bindings.EOS_RTC_RemoveNotifyRoomBeforeJoin(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6000DF6")]
	[Address(RVA = "0x1B753E8", Offset = "0x1B713E8", Length = "0x74")]
	public void RemoveNotifyRoomStatisticsUpdated(ulong notificationId)
	{
		Bindings.EOS_RTC_RemoveNotifyRoomStatisticsUpdated(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6000DF7")]
	[Address(RVA = "0x1B7545C", Offset = "0x1B7145C", Length = "0xA4")]
	public Result SetRoomSetting(ref SetRoomSettingOptions options)
	{
		SetRoomSettingOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_RTC_SetRoomSetting(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000DF8")]
	[Address(RVA = "0x1B755AC", Offset = "0x1B715AC", Length = "0xA0")]
	public Result SetSetting(ref SetSettingOptions options)
	{
		SetSettingOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_RTC_SetSetting(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}
}
