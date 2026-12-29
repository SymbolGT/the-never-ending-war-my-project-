using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001B2")]
internal struct SessionSearchSetMaxResultsOptionsInternal : ISettable<SessionSearchSetMaxResultsOptions>, IDisposable
{
	[Token(Token = "0x400054F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000550")]
	[FieldOffset(Offset = "0x4")]
	private uint m_MaxSearchResults;

	[Token(Token = "0x60008E2")]
	[Address(RVA = "0x1B5D5AC", Offset = "0x1B595AC", Length = "0x14")]
	public void Set(ref SessionSearchSetMaxResultsOptions other)
	{
		m_ApiVersion = 1;
		m_MaxSearchResults = other.MaxSearchResults__BackingField;
	}

	[Token(Token = "0x60008E3")]
	[Address(RVA = "0x1B5DF04", Offset = "0x1B59F04", Length = "0x4")]
	public void Dispose()
	{
	}
}
