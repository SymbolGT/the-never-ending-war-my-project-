using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007E0")]
internal struct LogoutOptionsInternal : ISettable<LogoutOptions>, IDisposable
{
	[Token(Token = "0x400160D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400160E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x60020CA")]
	[Address(RVA = "0x1BC3C0C", Offset = "0x1BBFC0C", Length = "0x7C")]
	public void Set(ref LogoutOptions other)
	{
	}

	[Token(Token = "0x60020CB")]
	[Address(RVA = "0x1BC5060", Offset = "0x1BC1060", Length = "0x58")]
	public void Dispose()
	{
	}
}
