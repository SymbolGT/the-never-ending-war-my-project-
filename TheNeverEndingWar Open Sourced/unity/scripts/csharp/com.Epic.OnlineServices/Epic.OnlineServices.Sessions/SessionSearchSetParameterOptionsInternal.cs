using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001B4")]
internal struct SessionSearchSetParameterOptionsInternal : ISettable<SessionSearchSetParameterOptions>, IDisposable
{
	[Token(Token = "0x4000553")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000554")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Parameter;

	[Token(Token = "0x4000555")]
	[FieldOffset(Offset = "0x10")]
	private ComparisonOp m_ComparisonOp;

	[Token(Token = "0x60008E8")]
	[Address(RVA = "0x1B5D660", Offset = "0x1B59660", Length = "0xC0")]
	public void Set(ref SessionSearchSetParameterOptions other)
	{
	}

	[Token(Token = "0x60008E9")]
	[Address(RVA = "0x1B5DF48", Offset = "0x1B59F48", Length = "0x58")]
	public void Dispose()
	{
	}
}
