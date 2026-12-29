using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000476")]
internal struct LobbySearchSetLobbyIdOptionsInternal : ISettable<LobbySearchSetLobbyIdOptions>, IDisposable
{
	[Token(Token = "0x4000CF7")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CF8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x60013B2")]
	[Address(RVA = "0x1B8DF30", Offset = "0x1B89F30", Length = "0x7C")]
	public void Set(ref LobbySearchSetLobbyIdOptions other)
	{
	}

	[Token(Token = "0x60013B3")]
	[Address(RVA = "0x1B8E888", Offset = "0x1B8A888", Length = "0x58")]
	public void Dispose()
	{
	}
}
