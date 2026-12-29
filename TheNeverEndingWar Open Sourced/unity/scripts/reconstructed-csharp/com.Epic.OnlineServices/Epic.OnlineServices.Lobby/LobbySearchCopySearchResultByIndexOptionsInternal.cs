using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000469")]
internal struct LobbySearchCopySearchResultByIndexOptionsInternal : ISettable<LobbySearchCopySearchResultByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000CE6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CE7")]
	[FieldOffset(Offset = "0x4")]
	private uint m_LobbyIndex;

	[Token(Token = "0x6001390")]
	[Address(RVA = "0x1B8DA00", Offset = "0x1B89A00", Length = "0x14")]
	public void Set(ref LobbySearchCopySearchResultByIndexOptions other)
	{
		m_ApiVersion = 1;
		m_LobbyIndex = other.LobbyIndex__BackingField;
	}

	[Token(Token = "0x6001391")]
	[Address(RVA = "0x1B8E2E4", Offset = "0x1B8A2E4", Length = "0x4")]
	public void Dispose()
	{
	}
}
