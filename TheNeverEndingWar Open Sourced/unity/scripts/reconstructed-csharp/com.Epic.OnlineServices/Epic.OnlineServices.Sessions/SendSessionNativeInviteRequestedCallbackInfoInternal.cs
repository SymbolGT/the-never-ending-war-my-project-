using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000179")]
internal struct SendSessionNativeInviteRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendSessionNativeInviteRequestedCallbackInfo>
{
	[Token(Token = "0x40004D0")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40004D1")]
	[FieldOffset(Offset = "0x8")]
	private ulong m_UiEventId;

	[Token(Token = "0x40004D2")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40004D3")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetNativeAccountType;

	[Token(Token = "0x40004D4")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_TargetUserNativeAccountId;

	[Token(Token = "0x40004D5")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_SessionId;

	[Token(Token = "0x17000151")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000823")]
		[Address(RVA = "0x1B5B474", Offset = "0x1B57474", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000824")]
	[Address(RVA = "0x1B5B47C", Offset = "0x1B5747C", Length = "0x13C")]
	public unsafe void Get(out SendSessionNativeInviteRequestedCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.LocalUserId__BackingField = null;
		other.TargetUserNativeAccountId__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		other.UiEventId__BackingField = m_UiEventId;
		// not recovered: Method not found @1EA0CC8
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		Helper.Get(m_TargetNativeAccountType, out Utf8String to2);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj4 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_TargetUserNativeAccountId, out Utf8String to3);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj5 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_SessionId, out Utf8String to4);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj6 = to4;
		// not recovered: Method not found @1833880
	}
}
