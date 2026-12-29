using System;
using Cpp2ILInjected;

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
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001C13")]
	[Address(RVA = "0x1BB23B0", Offset = "0x1BAE3B0", Length = "0xDC")]
	public void Get(out LoginStatusChangedCallbackInfo other)
	{
		other = default;
	}
}
