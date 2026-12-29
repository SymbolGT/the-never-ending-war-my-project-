using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007DC")]
internal struct LoginStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LoginStatusChangedCallbackInfo>
{
	[Token(Token = "0x4001602")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001603")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001604")]
	[FieldOffset(Offset = "0x10")]
	private LoginStatus m_PrevStatus;

	[Token(Token = "0x4001605")]
	[FieldOffset(Offset = "0x14")]
	private LoginStatus m_CurrentStatus;

	[Token(Token = "0x1700081F")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60020BC")]
		[Address(RVA = "0x1BC4E38", Offset = "0x1BC0E38", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x60020BD")]
	[Address(RVA = "0x1BC4E40", Offset = "0x1BC0E40", Length = "0xDC")]
	public unsafe void Get(out LoginStatusChangedCallbackInfo other)
	{
		other.LocalUserId__BackingField = null;
		other.PrevStatus__BackingField = LoginStatus.NotLoggedIn;
		other.ClientData__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		_ = m_PrevStatus;
		_ = m_CurrentStatus;
	}
}
