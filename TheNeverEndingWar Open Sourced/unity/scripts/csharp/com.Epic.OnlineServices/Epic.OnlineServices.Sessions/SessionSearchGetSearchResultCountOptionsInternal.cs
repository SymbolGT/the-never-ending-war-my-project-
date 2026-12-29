using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001AB")]
internal struct SessionSearchGetSearchResultCountOptionsInternal : ISettable<SessionSearchGetSearchResultCountOptions>, IDisposable
{
	[Token(Token = "0x4000547")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60008CE")]
	[Address(RVA = "0x1B5D3C4", Offset = "0x1B593C4", Length = "0xC")]
	public void Set(ref SessionSearchGetSearchResultCountOptions other)
	{
	}

	[Token(Token = "0x60008CF")]
	[Address(RVA = "0x1B5DAAC", Offset = "0x1B59AAC", Length = "0x4")]
	public void Dispose()
	{
	}
}
