using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000478")]
internal struct LobbySearchSetMaxResultsOptionsInternal : ISettable<LobbySearchSetMaxResultsOptions>, IDisposable
{
	[Token(Token = "0x4000CFA")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CFB")]
	[FieldOffset(Offset = "0x4")]
	private uint m_MaxResults;

	[Token(Token = "0x60013B6")]
	[Address(RVA = "0x1B8E048", Offset = "0x1B8A048", Length = "0x14")]
	public void Set(ref LobbySearchSetMaxResultsOptions other)
	{
		m_ApiVersion = 1;
		m_MaxResults = other.MaxResults__BackingField;
	}

	[Token(Token = "0x60013B7")]
	[Address(RVA = "0x1B8E8F0", Offset = "0x1B8A8F0", Length = "0x4")]
	public void Dispose()
	{
	}
}
