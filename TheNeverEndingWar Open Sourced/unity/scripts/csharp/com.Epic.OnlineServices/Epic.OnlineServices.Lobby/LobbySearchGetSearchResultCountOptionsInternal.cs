using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200046F")]
internal struct LobbySearchGetSearchResultCountOptionsInternal : ISettable<LobbySearchGetSearchResultCountOptions>, IDisposable
{
	[Token(Token = "0x4000CEF")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600139E")]
	[Address(RVA = "0x1B8DD48", Offset = "0x1B89D48", Length = "0xC")]
	public void Set(ref LobbySearchGetSearchResultCountOptions other)
	{
	}

	[Token(Token = "0x600139F")]
	[Address(RVA = "0x1B8E430", Offset = "0x1B8A430", Length = "0x4")]
	public void Dispose()
	{
	}
}
