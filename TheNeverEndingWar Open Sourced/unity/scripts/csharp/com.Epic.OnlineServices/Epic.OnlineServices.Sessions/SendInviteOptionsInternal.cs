using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000177")]
internal struct SendInviteOptionsInternal : ISettable<SendInviteOptions>, IDisposable
{
	[Token(Token = "0x40004C6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40004C7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x40004C8")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40004C9")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6000813")]
	[Address(RVA = "0x1B5B2F8", Offset = "0x1B572F8", Length = "0x9C")]
	public void Set(ref SendInviteOptions other)
	{
	}

	[Token(Token = "0x6000814")]
	[Address(RVA = "0x1B5B394", Offset = "0x1B57394", Length = "0x70")]
	public void Dispose()
	{
	}
}
