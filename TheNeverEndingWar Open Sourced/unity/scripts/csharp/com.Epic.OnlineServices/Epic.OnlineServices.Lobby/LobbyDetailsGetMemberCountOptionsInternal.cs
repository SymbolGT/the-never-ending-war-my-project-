using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000441")]
internal struct LobbyDetailsGetMemberCountOptionsInternal : ISettable<LobbyDetailsGetMemberCountOptions>, IDisposable
{
	[Token(Token = "0x4000C18")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60012BD")]
	[Address(RVA = "0x1B876CC", Offset = "0x1B836CC", Length = "0xC")]
	public void Set(ref LobbyDetailsGetMemberCountOptions other)
	{
	}

	[Token(Token = "0x60012BE")]
	[Address(RVA = "0x1B87958", Offset = "0x1B83958", Length = "0x4")]
	public void Dispose()
	{
	}
}
