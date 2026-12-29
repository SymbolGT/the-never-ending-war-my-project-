using System;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001FB")]
public sealed class RTCDataInterface : Handle
{
	[Token(Token = "0x400063A")]
	public const int ADDNOTIFYDATARECEIVED_API_LATEST = 1;

	[Token(Token = "0x400063B")]
	public const int ADDNOTIFYPARTICIPANTUPDATED_API_LATEST = 1;

	[Token(Token = "0x400063C")]
	public const int MAX_PACKET_SIZE = 1170;

	[Token(Token = "0x400063D")]
	public const int SENDDATA_API_LATEST = 1;

	[Token(Token = "0x400063E")]
	public const int UPDATERECEIVING_API_LATEST = 1;

	[Token(Token = "0x400063F")]
	public const int UPDATESENDING_API_LATEST = 1;

	[Token(Token = "0x6000A08")]
	[Address(RVA = "0x1B64248", Offset = "0x1B60248", Length = "0x8")]
	public RTCDataInterface()
	{
	}

	[Token(Token = "0x6000A09")]
	[Address(RVA = "0x1B64250", Offset = "0x1B60250", Length = "0x8")]
	public RTCDataInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6000A0A")]
	[Address(RVA = "0x1B64258", Offset = "0x1B60258", Length = "0x19C")]
	public unsafe ulong AddNotifyDataReceived(ref AddNotifyDataReceivedOptions options, object clientData, OnDataReceivedCallback completionDelegate)
	{
		OnDataReceivedCallback onDataReceivedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onDataReceivedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyDataReceivedOptionsInternal options2 = default;
			ref AddNotifyDataReceivedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyDataReceivedOptions*)1;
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
				obj5 = onDataReceivedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyDataReceivedOptions*)obj3;
				if (!flag2)
				{
					OnDataReceivedCallbackInternal completionDelegate2 = OnDataReceivedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_RTCData_AddNotifyDataReceived(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000A0B")]
	[Address(RVA = "0x1B643F4", Offset = "0x1B603F4", Length = "0x19C")]
	public unsafe ulong AddNotifyParticipantUpdated(ref AddNotifyParticipantUpdatedOptions options, object clientData, OnParticipantUpdatedCallback completionDelegate)
	{
		OnParticipantUpdatedCallback onParticipantUpdatedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onParticipantUpdatedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyParticipantUpdatedOptionsInternal options2 = default;
			ref AddNotifyParticipantUpdatedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyParticipantUpdatedOptions*)1;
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
				obj5 = onParticipantUpdatedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyParticipantUpdatedOptions*)obj3;
				if (!flag2)
				{
					OnParticipantUpdatedCallbackInternal completionDelegate2 = OnParticipantUpdatedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_RTCData_AddNotifyParticipantUpdated(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000A0C")]
	[Address(RVA = "0x1B64590", Offset = "0x1B60590", Length = "0x74")]
	public void RemoveNotifyDataReceived(ulong notificationId)
	{
		Bindings.EOS_RTCData_RemoveNotifyDataReceived(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6000A0D")]
	[Address(RVA = "0x1B64604", Offset = "0x1B60604", Length = "0x74")]
	public void RemoveNotifyParticipantUpdated(ulong notificationId)
	{
		Bindings.EOS_RTCData_RemoveNotifyParticipantUpdated(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6000A0E")]
	[Address(RVA = "0x1B64678", Offset = "0x1B60678", Length = "0xA4")]
	public Result SendData(ref SendDataOptions options)
	{
		SendDataOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_RTCData_SendData(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000A0F")]
	[Address(RVA = "0x1B647BC", Offset = "0x1B607BC", Length = "0x184")]
	public unsafe void UpdateReceiving(ref UpdateReceivingOptions options, object clientData, OnUpdateReceivingCallback completionDelegate)
	{
		OnUpdateReceivingCallback onUpdateReceivingCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onUpdateReceivingCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UpdateReceivingOptionsInternal options2 = default;
			ref UpdateReceivingOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(UpdateReceivingOptions*)1;
			UpdateReceivingOptionsInternal updateReceivingOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v94 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				updateReceivingOptionsInternal = (UpdateReceivingOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onUpdateReceivingCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(UpdateReceivingOptions*)obj3;
				if (!flag3)
				{
					OnUpdateReceivingCallbackInternal completionDelegate2 = OnUpdateReceivingCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCData_UpdateReceiving(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			updateReceivingOptionsInternal = (UpdateReceivingOptionsInternal)0;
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

	[Token(Token = "0x6000A10")]
	[Address(RVA = "0x1B649EC", Offset = "0x1B609EC", Length = "0x180")]
	public unsafe void UpdateSending(ref UpdateSendingOptions options, object clientData, OnUpdateSendingCallback completionDelegate)
	{
		OnUpdateSendingCallback onUpdateSendingCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onUpdateSendingCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UpdateSendingOptionsInternal options2 = default;
			ref UpdateSendingOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(UpdateSendingOptions*)1;
			UpdateSendingOptionsInternal updateSendingOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				updateSendingOptionsInternal = (UpdateSendingOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onUpdateSendingCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(UpdateSendingOptions*)obj3;
				if (!flag3)
				{
					OnUpdateSendingCallbackInternal completionDelegate2 = OnUpdateSendingCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCData_UpdateSending(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			updateSendingOptionsInternal = (UpdateSendingOptionsInternal)0;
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
}
