using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001B6")]
internal struct SessionSearchSetSessionIdOptionsInternal : ISettable<SessionSearchSetSessionIdOptions>, IDisposable
{
	[Token(Token = "0x4000557")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000558")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionId;

	[Token(Token = "0x60008EC")]
	[Address(RVA = "0x1B5D7BC", Offset = "0x1B597BC", Length = "0x7C")]
	public void Set(ref SessionSearchSetSessionIdOptions other)
	{
	}

	[Token(Token = "0x60008ED")]
	[Address(RVA = "0x1B5DFB0", Offset = "0x1B59FB0", Length = "0x58")]
	public void Dispose()
	{
	}
}
