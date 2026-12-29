using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002D1")]
internal struct JoinRoomCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinRoomCallbackInfo>
{
	[Token(Token = "0x400085B")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400085C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400085D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400085E")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_RoomName;

	[Token(Token = "0x400085F")]
	[FieldOffset(Offset = "0x20")]
	private uint m_RoomOptionsCount;

	[Token(Token = "0x4000860")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_RoomOptions;

	[Token(Token = "0x170002C9")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000D60")]
		[Address(RVA = "0x1B71D58", Offset = "0x1B6DD58", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000D61")]
	[Address(RVA = "0x1B71D60", Offset = "0x1B6DD60", Length = "0x134")]
	public unsafe void Get(out JoinRoomCallbackInfo other)
	{
		other.RoomOptions__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDD5B8]
		object obj2 = 0;
		Helper.Get(m_ClientData, out object to);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj3 = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		Helper.Get(m_RoomName, out Utf8String to2);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj6 = to2;
		// not recovered: Method not found @1833880
		Helper.Get<OptionInternal, Option>(m_RoomOptions, out var to3, m_RoomOptionsCount, isArrayItemAllocated: false);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj7 = to3;
		// not recovered: Method not found @1833880
	}
}
