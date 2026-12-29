using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000439")]
internal struct LobbyDetailsGetAttributeCountOptionsInternal : ISettable<LobbyDetailsGetAttributeCountOptions>, IDisposable
{
	[Token(Token = "0x4000C10")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60012B1")]
	[Address(RVA = "0x1B87388", Offset = "0x1B83388", Length = "0xC")]
	public void Set(ref LobbyDetailsGetAttributeCountOptions other)
	{
	}

	[Token(Token = "0x60012B2")]
	[Address(RVA = "0x1B878D4", Offset = "0x1B838D4", Length = "0x4")]
	public void Dispose()
	{
	}
}
