using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200042D")]
internal struct LobbyDetailsCopyAttributeByIndexOptionsInternal : ISettable<LobbyDetailsCopyAttributeByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000BFD")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000BFE")]
	[FieldOffset(Offset = "0x4")]
	private uint m_AttrIndex;

	[Token(Token = "0x6001299")]
	[Address(RVA = "0x1B86C64", Offset = "0x1B82C64", Length = "0x14")]
	public void Set(ref LobbyDetailsCopyAttributeByIndexOptions other)
	{
		m_ApiVersion = 1;
		m_AttrIndex = other.AttrIndex__BackingField;
	}

	[Token(Token = "0x600129A")]
	[Address(RVA = "0x1B87700", Offset = "0x1B83700", Length = "0x4")]
	public void Dispose()
	{
	}
}
