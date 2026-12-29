using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000635")]
internal struct CustomInviteRejectedCallbackInfoInternal : ICallbackInfoInternal, IGettable<CustomInviteRejectedCallbackInfo>
{
	[Token(Token = "0x4001103")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001104")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4001105")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001106")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_CustomInviteId;

	[Token(Token = "0x4001107")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Payload;

	[Token(Token = "0x1700064D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001A23")]
		[Address(RVA = "0x1BA8BB0", Offset = "0x1BA4BB0", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001A24")]
	[Address(RVA = "0x1BA8BB8", Offset = "0x1BA4BB8", Length = "0x134")]
	public unsafe void Get(out CustomInviteRejectedCallbackInfo other)
	{
		other.Payload__BackingField = null;
		other.ClientData__BackingField = null;
		other.LocalUserId__BackingField = null;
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
		// not recovered: Method not found @1EA0CC8
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		Helper.Get(m_CustomInviteId, out Utf8String to2);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj6 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_Payload, out Utf8String to3);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj7 = to3;
		// not recovered: Method not found @1833880
	}
}
