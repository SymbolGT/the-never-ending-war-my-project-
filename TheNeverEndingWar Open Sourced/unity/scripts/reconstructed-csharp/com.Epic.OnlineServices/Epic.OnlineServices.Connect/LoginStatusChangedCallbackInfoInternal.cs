using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006AE")]
internal struct LoginStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LoginStatusChangedCallbackInfo>
{
	[Token(Token = "0x400122A")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400122B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400122C")]
	[FieldOffset(Offset = "0x10")]
	private LoginStatus m_PreviousStatus;

	[Token(Token = "0x400122D")]
	[FieldOffset(Offset = "0x14")]
	private LoginStatus m_CurrentStatus;

	[Token(Token = "0x170006D1")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001C12")]
		[Address(RVA = "0x1BB23A8", Offset = "0x1BAE3A8", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001C13")]
	[Address(RVA = "0x1BB23B0", Offset = "0x1BAE3B0", Length = "0xDC")]
	public unsafe void Get(out LoginStatusChangedCallbackInfo other)
	{
		other.LocalUserId__BackingField = null;
		other.PreviousStatus__BackingField = LoginStatus.NotLoggedIn;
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
		_ = m_PreviousStatus;
		_ = m_CurrentStatus;
	}
}
