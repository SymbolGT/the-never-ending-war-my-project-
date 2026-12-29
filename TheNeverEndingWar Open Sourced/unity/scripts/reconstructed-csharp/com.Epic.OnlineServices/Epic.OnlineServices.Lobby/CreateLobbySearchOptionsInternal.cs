using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003FB")]
internal struct CreateLobbySearchOptionsInternal : ISettable<CreateLobbySearchOptions>, IDisposable
{
	[Token(Token = "0x4000B62")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B63")]
	[FieldOffset(Offset = "0x4")]
	private uint m_MaxResults;

	[Token(Token = "0x60011BD")]
	[Address(RVA = "0x1B84FAC", Offset = "0x1B80FAC", Length = "0x14")]
	public void Set(ref CreateLobbySearchOptions other)
	{
		m_ApiVersion = 1;
		m_MaxResults = other.MaxResults__BackingField;
	}

	[Token(Token = "0x60011BE")]
	[Address(RVA = "0x1B84FC0", Offset = "0x1B80FC0", Length = "0x4")]
	public void Dispose()
	{
	}
}
