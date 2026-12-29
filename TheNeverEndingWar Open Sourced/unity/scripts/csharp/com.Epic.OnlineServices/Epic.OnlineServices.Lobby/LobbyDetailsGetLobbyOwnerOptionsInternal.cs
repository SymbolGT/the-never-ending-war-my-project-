using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200043B")]
internal struct LobbyDetailsGetLobbyOwnerOptionsInternal : ISettable<LobbyDetailsGetLobbyOwnerOptions>, IDisposable
{
	[Token(Token = "0x4000C11")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60012B3")]
	[Address(RVA = "0x1B8744C", Offset = "0x1B8344C", Length = "0xC")]
	public void Set(ref LobbyDetailsGetLobbyOwnerOptions other)
	{
	}

	[Token(Token = "0x60012B4")]
	[Address(RVA = "0x1B878D8", Offset = "0x1B838D8", Length = "0x4")]
	public void Dispose()
	{
	}
}
