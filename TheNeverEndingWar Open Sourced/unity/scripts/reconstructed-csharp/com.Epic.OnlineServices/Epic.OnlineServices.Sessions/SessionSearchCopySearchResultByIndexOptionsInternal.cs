using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001A5")]
internal struct SessionSearchCopySearchResultByIndexOptionsInternal : ISettable<SessionSearchCopySearchResultByIndexOptions>, IDisposable
{
	[Token(Token = "0x400053E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400053F")]
	[FieldOffset(Offset = "0x4")]
	private uint m_SessionIndex;

	[Token(Token = "0x60008C0")]
	[Address(RVA = "0x1B5D07C", Offset = "0x1B5907C", Length = "0x14")]
	public void Set(ref SessionSearchCopySearchResultByIndexOptions other)
	{
		m_ApiVersion = 1;
		m_SessionIndex = other.SessionIndex__BackingField;
	}

	[Token(Token = "0x60008C1")]
	[Address(RVA = "0x1B5D960", Offset = "0x1B59960", Length = "0x4")]
	public void Dispose()
	{
	}
}
