using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200018F")]
internal struct SessionInviteRejectedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SessionInviteRejectedCallbackInfo>
{
	[Token(Token = "0x400051A")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400051B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_InviteId;

	[Token(Token = "0x400051C")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400051D")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x400051E")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_SessionId;

	[Token(Token = "0x17000173")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600087F")]
		[Address(RVA = "0x1B5C244", Offset = "0x1B58244", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000880")]
	[Address(RVA = "0x1B5C24C", Offset = "0x1B5824C", Length = "0x134")]
	public unsafe void Get(out SessionInviteRejectedCallbackInfo other)
	{
		other.SessionId__BackingField = null;
		other.ClientData__BackingField = null;
		other.LocalUserId__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_InviteId, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to2;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		Helper.Get(m_SessionId, out Utf8String to3);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj7 = to3;
		// not recovered: Method not found @1833880
	}
}
