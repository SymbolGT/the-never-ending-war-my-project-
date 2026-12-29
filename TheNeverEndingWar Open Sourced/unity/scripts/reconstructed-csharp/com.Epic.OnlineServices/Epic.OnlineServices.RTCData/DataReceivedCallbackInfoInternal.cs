using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001EC")]
internal struct DataReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<DataReceivedCallbackInfo>
{
	[Token(Token = "0x4000626")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000627")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000628")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000629")]
	[FieldOffset(Offset = "0x18")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x400062A")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Data;

	[Token(Token = "0x400062B")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x170001C5")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60009D0")]
		[Address(RVA = "0x1B62D64", Offset = "0x1B5ED64", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x60009D1")]
	[Address(RVA = "0x1B62D6C", Offset = "0x1B5ED6C", Length = "0x140")]
	public unsafe void Get(out DataReceivedCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.RoomName__BackingField = null;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		Helper.Get(m_RoomName, out Utf8String to2);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj4 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_Data, out ArraySegment<byte> to3, m_DataLengthBytes);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj5 = to3;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
	}
}
