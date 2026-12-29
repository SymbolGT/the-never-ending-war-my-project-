using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001A9")]
internal struct SessionSearchFindOptionsInternal : ISettable<SessionSearchFindOptions>, IDisposable
{
	[Token(Token = "0x4000545")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000546")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x60008CC")]
	[Address(RVA = "0x1B5D20C", Offset = "0x1B5920C", Length = "0x7C")]
	public void Set(ref SessionSearchFindOptions other)
	{
	}

	[Token(Token = "0x60008CD")]
	[Address(RVA = "0x1B5DA54", Offset = "0x1B59A54", Length = "0x58")]
	public void Dispose()
	{
	}
}
