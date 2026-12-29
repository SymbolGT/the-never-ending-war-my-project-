using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007FD")]
internal struct PinGrantInfoInternal : IGettable<PinGrantInfo>
{
	[Token(Token = "0x400161C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400161D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserCode;

	[Token(Token = "0x400161E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_VerificationURI;

	[Token(Token = "0x400161F")]
	[FieldOffset(Offset = "0x18")]
	private int m_ExpiresIn;

	[Token(Token = "0x4001620")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_VerificationURIComplete;

	[Token(Token = "0x600212E")]
	[Address(RVA = "0x1BC7848", Offset = "0x1BC3848", Length = "0xE0")]
	public void Get(out PinGrantInfo other)
	{
		other = default;
	}
}
