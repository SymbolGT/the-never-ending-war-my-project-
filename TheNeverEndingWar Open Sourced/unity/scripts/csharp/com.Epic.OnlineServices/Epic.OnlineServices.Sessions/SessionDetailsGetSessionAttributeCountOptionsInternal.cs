using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000185")]
internal struct SessionDetailsGetSessionAttributeCountOptionsInternal : ISettable<SessionDetailsGetSessionAttributeCountOptions>, IDisposable
{
	[Token(Token = "0x40004E5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600083B")]
	[Address(RVA = "0x1B5B98C", Offset = "0x1B5798C", Length = "0xC")]
	public void Set(ref SessionDetailsGetSessionAttributeCountOptions other)
	{
	}

	[Token(Token = "0x600083C")]
	[Address(RVA = "0x1B5BB3C", Offset = "0x1B57B3C", Length = "0x4")]
	public void Dispose()
	{
	}
}
