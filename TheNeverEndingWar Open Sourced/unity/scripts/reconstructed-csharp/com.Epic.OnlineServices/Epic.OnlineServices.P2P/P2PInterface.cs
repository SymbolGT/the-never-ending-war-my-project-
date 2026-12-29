using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000854")]
public sealed class P2PInterface : Handle
{
	[Token(Token = "0x400173F")]
	public const int ACCEPTCONNECTION_API_LATEST = 1;

	[Token(Token = "0x4001740")]
	public const int ADDNOTIFYINCOMINGPACKETQUEUEFULL_API_LATEST = 1;

	[Token(Token = "0x4001741")]
	public const int ADDNOTIFYPEERCONNECTIONCLOSED_API_LATEST = 1;

	[Token(Token = "0x4001742")]
	public const int ADDNOTIFYPEERCONNECTIONESTABLISHED_API_LATEST = 1;

	[Token(Token = "0x4001743")]
	public const int ADDNOTIFYPEERCONNECTIONINTERRUPTED_API_LATEST = 1;

	[Token(Token = "0x4001744")]
	public const int ADDNOTIFYPEERCONNECTIONREQUEST_API_LATEST = 1;

	[Token(Token = "0x4001745")]
	public const int CLEARPACKETQUEUE_API_LATEST = 1;

	[Token(Token = "0x4001746")]
	public const int CLOSECONNECTIONS_API_LATEST = 1;

	[Token(Token = "0x4001747")]
	public const int CLOSECONNECTION_API_LATEST = 1;

	[Token(Token = "0x4001748")]
	public const int GETNATTYPE_API_LATEST = 1;

	[Token(Token = "0x4001749")]
	public const int GETNEXTRECEIVEDPACKETSIZE_API_LATEST = 2;

	[Token(Token = "0x400174A")]
	public const int GETPACKETQUEUEINFO_API_LATEST = 1;

	[Token(Token = "0x400174B")]
	public const int GETPORTRANGE_API_LATEST = 1;

	[Token(Token = "0x400174C")]
	public const int GETRELAYCONTROL_API_LATEST = 1;

	[Token(Token = "0x400174D")]
	public const int MAX_CONNECTIONS = 32;

	[Token(Token = "0x400174E")]
	public const int MAX_PACKET_SIZE = 1170;

	[Token(Token = "0x400174F")]
	public const int MAX_QUEUE_SIZE_UNLIMITED = 0;

	[Token(Token = "0x4001750")]
	public const int QUERYNATTYPE_API_LATEST = 1;

	[Token(Token = "0x4001751")]
	public const int RECEIVEPACKET_API_LATEST = 2;

	[Token(Token = "0x4001752")]
	public const int SENDPACKET_API_LATEST = 3;

	[Token(Token = "0x4001753")]
	public const int SETPACKETQUEUESIZE_API_LATEST = 1;

	[Token(Token = "0x4001754")]
	public const int SETPORTRANGE_API_LATEST = 1;

	[Token(Token = "0x4001755")]
	public const int SETRELAYCONTROL_API_LATEST = 1;

	[Token(Token = "0x4001756")]
	public const int SOCKETID_API_LATEST = 1;

	[Token(Token = "0x4001757")]
	public const int SOCKETID_SOCKETNAME_SIZE = 33;

	[Token(Token = "0x60022A4")]
	[Address(RVA = "0x1BCCC6C", Offset = "0x1BC8C6C", Length = "0x2E0")]
	public unsafe Result ReceivePacket(ref ReceivePacketOptions options, ref ProductUserId outPeerId, ref SocketId outSocketId, out byte outChannel, ArraySegment<byte> outData, out uint outBytesWritten)
	{
		ref SocketId reference = default;
		bool wasCacheValid = reference.PrepareForUpdate();
		IntPtr intPtr = Helper.AddPinnedBuffer(reference.m_AllBytes);
		ArraySegment<byte> array = default;
		IntPtr intPtr2 = Helper.AddPinnedBuffer(array);
		ReceivePacketOptionsInternal receivePacketOptionsInternal = new ReceivePacketOptionsInternal(ref options);
		ref byte reference2 = default;
		reference2.m_value = 0;
		nint num = 0;
		ReceivePacketOptionsInternal options2 = default;
		IntPtr value = default;
		IntPtr value2 = default;
		object obj = default;
		nint num2;
		ref SocketId reference4;
		object obj5;
		OutOfMemoryException ex;
		ref ReceivePacketOptions reference5;
		Result result2;
		nint outPeerId2;
		object obj4;
		if ((object)this != null)
		{
			Result result = Bindings.EOS_P2P_ReceivePacket(base.InnerHandle__BackingField, ref options2, out outPeerId2, value, out reference2, value2, out *(uint*)num);
			ref uint reference3;
			if (outPeerId == null)
			{
				bool flag = obj == null;
				object obj2 = !flag;
				if (obj2 == null)
				{
					obj = 1;
				}
				// not recovered: Unmanaged memory load: [3CDBC30]
				object obj3 = 0;
				obj4 = obj3;
				// not recovered: Method not found @1EA0CC8
			}
			else
			{
				ProductUserId productUserId = outPeerId;
				bool flag2 = (object)outPeerId == null;
				num2 = unchecked((nint)null);
				reference3 = ref *(uint*)num;
				reference4 = ref *(SocketId*)value;
				array = (ArraySegment<byte>)(nint)value2;
				obj5 = 0;
				ex = null;
				obj4 = 0;
				reference5 = ref *(ReceivePacketOptions*)null;
				if (flag2)
				{
					goto IL_02d0;
				}
				bool flag3 = ((Handle)productUserId).InnerHandle__BackingField == (IntPtr)outPeerId2;
				obj4 = 0;
				if (!flag3)
				{
					((Handle)productUserId).InnerHandle__BackingField = outPeerId2;
					obj4 = 0;
				}
			}
			reference.CheckIfChanged(wasCacheValid);
			num2 = unchecked((nint)null);
			reference3 = ref *(uint*)num;
			reference = ref *(SocketId*)value;
			array = (ArraySegment<byte>)(nint)value2;
			obj5 = 0;
			ex = null;
			result2 = result;
			goto IL_01b2;
		}
		NullReferenceException ex2 = new NullReferenceException();
		outPeerId2 = 0;
		obj5 = 0;
		ex = null;
		obj4 = 0;
		reference5 = ref options;
		goto IL_02a3;
		IL_01b2:
		object obj6 = (object)(&obj);
		bool flag4 = obj6 == null;
		object obj7 = !flag4;
		if (obj7 == null)
		{
			obj6 = 1;
		}
		Helper.Dispose(ref value);
		Helper.Dispose(ref value2);
		options2.Dispose();
		bool flag5 = ex == null;
		object obj8 = !flag5;
		num = num2;
		reference5 = ref *(ReceivePacketOptions*)null;
		if (obj8 != null)
		{
			goto IL_02a3;
		}
		bool flag6 = obj5 == null;
		object obj9 = !flag6;
		num = num2;
		reference5 = ref *(ReceivePacketOptions*)null;
		OutOfMemoryException ex3 = ex;
		if (obj9 == null)
		{
			return result2;
		}
		goto IL_02b1;
		IL_02a3:
		ex3 = new OutOfMemoryException();
		goto IL_02b1;
		IL_02b1:
		// not recovered: Method not found @186C100
		num2 = num;
		reference4 = ref reference;
		goto IL_02d0;
		IL_02d0:
		NullReferenceException ex4 = new NullReferenceException();
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference5) == (void*)2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj5 = 1;
		}
		else
		{
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference5) != (void*)1)
			{
				// not recovered: Method not found @1600C10
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				Result result3 = default;
				return result3;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj10 = default;
			ex = (OutOfMemoryException)obj10;
		}
		reference = ref reference4;
		result2 = Result.Success;
		goto IL_01b2;
	}

	[Token(Token = "0x60022A5")]
	[Address(RVA = "0x1BCD0E0", Offset = "0x1BC90E0", Length = "0x8")]
	public P2PInterface()
	{
	}

	[Token(Token = "0x60022A6")]
	[Address(RVA = "0x1BCD0E8", Offset = "0x1BC90E8", Length = "0x8")]
	public P2PInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x60022A7")]
	[Address(RVA = "0x1BCD0F0", Offset = "0x1BC90F0", Length = "0xA0")]
	public Result AcceptConnection(ref AcceptConnectionOptions options)
	{
		AcceptConnectionOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_P2P_AcceptConnection(base.InnerHandle__BackingField, ref options2);
			// not recovered: Method not found @1E9C720
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60022A8")]
	[Address(RVA = "0x1BCD25C", Offset = "0x1BC925C", Length = "0x188")]
	public unsafe ulong AddNotifyIncomingPacketQueueFull(ref AddNotifyIncomingPacketQueueFullOptions options, object clientData, OnIncomingPacketQueueFullCallback incomingPacketQueueFullHandler)
	{
		OnIncomingPacketQueueFullCallback onIncomingPacketQueueFullCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onIncomingPacketQueueFullCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyIncomingPacketQueueFullOptions reference = ref *(AddNotifyIncomingPacketQueueFullOptions*)1;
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
				obj5 = onIncomingPacketQueueFullCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyIncomingPacketQueueFullOptions*)obj3;
				if (!flag2)
				{
					OnIncomingPacketQueueFullCallbackInternal incomingPacketQueueFullHandler2 = OnIncomingPacketQueueFullCallbackInternalImplementation.Delegate;
					AddNotifyIncomingPacketQueueFullOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_P2P_AddNotifyIncomingPacketQueueFull(base.InnerHandle__BackingField, ref options2, clientDataPointer, incomingPacketQueueFullHandler2);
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

	[Token(Token = "0x60022A9")]
	[Address(RVA = "0x1BCD4A4", Offset = "0x1BC94A4", Length = "0x19C")]
	public unsafe ulong AddNotifyPeerConnectionClosed(ref AddNotifyPeerConnectionClosedOptions options, object clientData, OnRemoteConnectionClosedCallback connectionClosedHandler)
	{
		OnRemoteConnectionClosedCallback onRemoteConnectionClosedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRemoteConnectionClosedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyPeerConnectionClosedOptionsInternal options2 = default;
			ref AddNotifyPeerConnectionClosedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyPeerConnectionClosedOptions*)1;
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
				obj5 = onRemoteConnectionClosedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyPeerConnectionClosedOptions*)obj3;
				if (!flag2)
				{
					OnRemoteConnectionClosedCallbackInternal connectionClosedHandler2 = OnRemoteConnectionClosedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_P2P_AddNotifyPeerConnectionClosed(base.InnerHandle__BackingField, ref options2, clientDataPointer, connectionClosedHandler2);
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

	[Token(Token = "0x60022AA")]
	[Address(RVA = "0x1BCD7B4", Offset = "0x1BC97B4", Length = "0x19C")]
	public unsafe ulong AddNotifyPeerConnectionEstablished(ref AddNotifyPeerConnectionEstablishedOptions options, object clientData, OnPeerConnectionEstablishedCallback connectionEstablishedHandler)
	{
		OnPeerConnectionEstablishedCallback onPeerConnectionEstablishedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onPeerConnectionEstablishedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyPeerConnectionEstablishedOptionsInternal options2 = default;
			ref AddNotifyPeerConnectionEstablishedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyPeerConnectionEstablishedOptions*)1;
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
				obj5 = onPeerConnectionEstablishedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyPeerConnectionEstablishedOptions*)obj3;
				if (!flag2)
				{
					OnPeerConnectionEstablishedCallbackInternal connectionEstablishedHandler2 = OnPeerConnectionEstablishedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_P2P_AddNotifyPeerConnectionEstablished(base.InnerHandle__BackingField, ref options2, clientDataPointer, connectionEstablishedHandler2);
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

	[Token(Token = "0x60022AB")]
	[Address(RVA = "0x1BCDAC4", Offset = "0x1BC9AC4", Length = "0x19C")]
	public unsafe ulong AddNotifyPeerConnectionInterrupted(ref AddNotifyPeerConnectionInterruptedOptions options, object clientData, OnPeerConnectionInterruptedCallback connectionInterruptedHandler)
	{
		OnPeerConnectionInterruptedCallback onPeerConnectionInterruptedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onPeerConnectionInterruptedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyPeerConnectionInterruptedOptionsInternal options2 = default;
			ref AddNotifyPeerConnectionInterruptedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyPeerConnectionInterruptedOptions*)1;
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
				obj5 = onPeerConnectionInterruptedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyPeerConnectionInterruptedOptions*)obj3;
				if (!flag2)
				{
					OnPeerConnectionInterruptedCallbackInternal connectionInterruptedHandler2 = OnPeerConnectionInterruptedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_P2P_AddNotifyPeerConnectionInterrupted(base.InnerHandle__BackingField, ref options2, clientDataPointer, connectionInterruptedHandler2);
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

	[Token(Token = "0x60022AC")]
	[Address(RVA = "0x1BCDDD4", Offset = "0x1BC9DD4", Length = "0x19C")]
	public unsafe ulong AddNotifyPeerConnectionRequest(ref AddNotifyPeerConnectionRequestOptions options, object clientData, OnIncomingConnectionRequestCallback connectionRequestHandler)
	{
		OnIncomingConnectionRequestCallback onIncomingConnectionRequestCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onIncomingConnectionRequestCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyPeerConnectionRequestOptionsInternal options2 = default;
			ref AddNotifyPeerConnectionRequestOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyPeerConnectionRequestOptions*)1;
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
				obj5 = onIncomingConnectionRequestCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyPeerConnectionRequestOptions*)obj3;
				if (!flag2)
				{
					OnIncomingConnectionRequestCallbackInternal connectionRequestHandler2 = OnIncomingConnectionRequestCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_P2P_AddNotifyPeerConnectionRequest(base.InnerHandle__BackingField, ref options2, clientDataPointer, connectionRequestHandler2);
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

	[Token(Token = "0x60022AD")]
	[Address(RVA = "0x1BCE0E4", Offset = "0x1BCA0E4", Length = "0xA0")]
	public Result ClearPacketQueue(ref ClearPacketQueueOptions options)
	{
		ClearPacketQueueOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_P2P_ClearPacketQueue(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60022AE")]
	[Address(RVA = "0x1BCE250", Offset = "0x1BCA250", Length = "0xA0")]
	public Result CloseConnection(ref CloseConnectionOptions options)
	{
		CloseConnectionOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_P2P_CloseConnection(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60022AF")]
	[Address(RVA = "0x1BCE3BC", Offset = "0x1BCA3BC", Length = "0xA0")]
	public Result CloseConnections(ref CloseConnectionsOptions options)
	{
		CloseConnectionsOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_P2P_CloseConnections(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60022B0")]
	[Address(RVA = "0x1BCE51C", Offset = "0x1BCA51C", Length = "0x98")]
	public Result GetNATType(ref GetNATTypeOptions options, out NATType outNATType)
	{
		if ((object)this != null)
		{
			GetNATTypeOptionsInternal options2 = default;
			Result result = Bindings.EOS_P2P_GetNATType(base.InnerHandle__BackingField, ref options2, out outNATType);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60022B1")]
	[Address(RVA = "0x1BCE5C0", Offset = "0x1BCA5C0", Length = "0xB0")]
	public Result GetNextReceivedPacketSize(ref GetNextReceivedPacketSizeOptions options, out uint outPacketSizeBytes)
	{
		GetNextReceivedPacketSizeOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_P2P_GetNextReceivedPacketSize(base.InnerHandle__BackingField, ref options2, out outPacketSizeBytes);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60022B2")]
	[Address(RVA = "0x1BCE670", Offset = "0x1BCA670", Length = "0xB4")]
	public Result GetPacketQueueInfo(ref GetPacketQueueInfoOptions options, out PacketQueueInfo outPacketQueueInfo)
	{
		if ((object)this != null)
		{
			GetPacketQueueInfoOptionsInternal options2 = default;
			Result result = Bindings.EOS_P2P_GetPacketQueueInfo(base.InnerHandle__BackingField, ref options2, out var outPacketQueueInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<PacketQueueInfoInternal, PacketQueueInfo>(ref outPacketQueueInfo2, out outPacketQueueInfo);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60022B3")]
	[Address(RVA = "0x1BCE730", Offset = "0x1BCA730", Length = "0xA0")]
	public Result GetPortRange(ref GetPortRangeOptions options, out ushort outPort, out ushort outNumAdditionalPortsToTry)
	{
		if ((object)this != null)
		{
			GetPortRangeOptionsInternal options2 = default;
			Result result = Bindings.EOS_P2P_GetPortRange(base.InnerHandle__BackingField, ref options2, out outPort, out outNumAdditionalPortsToTry);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60022B4")]
	[Address(RVA = "0x1BCE7DC", Offset = "0x1BCA7DC", Length = "0x98")]
	public Result GetRelayControl(ref GetRelayControlOptions options, out RelayControl outRelayControl)
	{
		if ((object)this != null)
		{
			GetRelayControlOptionsInternal options2 = default;
			Result result = Bindings.EOS_P2P_GetRelayControl(base.InnerHandle__BackingField, ref options2, out outRelayControl);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60022B5")]
	[Address(RVA = "0x1BCE880", Offset = "0x1BCA880", Length = "0x170")]
	public unsafe void QueryNATType(ref QueryNATTypeOptions options, object clientData, OnQueryNATTypeCompleteCallback completionDelegate)
	{
		OnQueryNATTypeCompleteCallback onQueryNATTypeCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryNATTypeCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref QueryNATTypeOptions reference = ref *(QueryNATTypeOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_017f;
				}
				object obj5 = array + 32;
				obj5 = onQueryNATTypeCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(QueryNATTypeOptions*)obj3;
				if (!flag2)
				{
					OnQueryNATTypeCompleteCallbackInternal completionDelegate2 = OnQueryNATTypeCompleteCallbackInternalImplementation.Delegate;
					QueryNATTypeOptionsInternal options2 = default;
					Bindings.EOS_P2P_QueryNATType(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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
		goto IL_017f;
		IL_017f:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60022B6")]
	[Address(RVA = "0x1BCEAB0", Offset = "0x1BCAAB0", Length = "0x74")]
	public void RemoveNotifyIncomingPacketQueueFull(ulong notificationId)
	{
		Bindings.EOS_P2P_RemoveNotifyIncomingPacketQueueFull(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x60022B7")]
	[Address(RVA = "0x1BCEB24", Offset = "0x1BCAB24", Length = "0x74")]
	public void RemoveNotifyPeerConnectionClosed(ulong notificationId)
	{
		Bindings.EOS_P2P_RemoveNotifyPeerConnectionClosed(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x60022B8")]
	[Address(RVA = "0x1BCEB98", Offset = "0x1BCAB98", Length = "0x74")]
	public void RemoveNotifyPeerConnectionEstablished(ulong notificationId)
	{
		Bindings.EOS_P2P_RemoveNotifyPeerConnectionEstablished(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x60022B9")]
	[Address(RVA = "0x1BCEC0C", Offset = "0x1BCAC0C", Length = "0x74")]
	public void RemoveNotifyPeerConnectionInterrupted(ulong notificationId)
	{
		Bindings.EOS_P2P_RemoveNotifyPeerConnectionInterrupted(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x60022BA")]
	[Address(RVA = "0x1BCEC80", Offset = "0x1BCAC80", Length = "0x74")]
	public void RemoveNotifyPeerConnectionRequest(ulong notificationId)
	{
		Bindings.EOS_P2P_RemoveNotifyPeerConnectionRequest(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x60022BB")]
	[Address(RVA = "0x1BCECF4", Offset = "0x1BCACF4", Length = "0xA4")]
	public Result SendPacket(ref SendPacketOptions options)
	{
		SendPacketOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_P2P_SendPacket(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60022BC")]
	[Address(RVA = "0x1BCEE9C", Offset = "0x1BCAE9C", Length = "0xA0")]
	public Result SetPacketQueueSize(ref SetPacketQueueSizeOptions options)
	{
		if ((object)this != null)
		{
			SetPacketQueueSizeOptionsInternal options2 = default;
			Result result = Bindings.EOS_P2P_SetPacketQueueSize(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60022BD")]
	[Address(RVA = "0x1BCEF58", Offset = "0x1BCAF58", Length = "0x9C")]
	public Result SetPortRange(ref SetPortRangeOptions options)
	{
		if ((object)this != null)
		{
			SetPortRangeOptionsInternal options2 = default;
			Result result = Bindings.EOS_P2P_SetPortRange(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60022BE")]
	[Address(RVA = "0x1BCF010", Offset = "0x1BCB010", Length = "0x9C")]
	public Result SetRelayControl(ref SetRelayControlOptions options)
	{
		if ((object)this != null)
		{
			SetRelayControlOptionsInternal options2 = default;
			Result result = Bindings.EOS_P2P_SetRelayControl(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}
}
