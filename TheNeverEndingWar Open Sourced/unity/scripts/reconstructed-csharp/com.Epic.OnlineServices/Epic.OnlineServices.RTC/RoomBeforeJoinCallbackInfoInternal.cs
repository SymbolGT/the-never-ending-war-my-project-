using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002F7")]
internal struct RoomBeforeJoinCallbackInfoInternal : ICallbackInfoInternal, IGettable<RoomBeforeJoinCallbackInfo>
{
	[Token(Token = "0x40008BA")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40008BB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40008BC")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x170002EF")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000E01")]
		[Address(RVA = "0x1B75718", Offset = "0x1B71718", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000E02")]
	[Address(RVA = "0x1B75720", Offset = "0x1B71720", Length = "0xEC")]
	public unsafe void Get(out RoomBeforeJoinCallbackInfo other)
	{
		other.LocalUserId__BackingField = null;
		other.RoomName__BackingField = null;
		other.ClientData__BackingField = null;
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
	}
}
