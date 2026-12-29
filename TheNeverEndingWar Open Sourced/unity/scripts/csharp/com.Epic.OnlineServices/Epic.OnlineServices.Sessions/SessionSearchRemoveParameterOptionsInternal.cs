using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001B0")]
internal struct SessionSearchRemoveParameterOptionsInternal : ISettable<SessionSearchRemoveParameterOptions>, IDisposable
{
	[Token(Token = "0x400054B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400054C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x400054D")]
	[FieldOffset(Offset = "0x10")]
	private ComparisonOp m_ComparisonOp;

	[Token(Token = "0x60008DE")]
	[Address(RVA = "0x1B5D488", Offset = "0x1B59488", Length = "0x88")]
	public void Set(ref SessionSearchRemoveParameterOptions other)
	{
	}

	[Token(Token = "0x60008DF")]
	[Address(RVA = "0x1B5DE9C", Offset = "0x1B59E9C", Length = "0x58")]
	public void Dispose()
	{
	}
}
