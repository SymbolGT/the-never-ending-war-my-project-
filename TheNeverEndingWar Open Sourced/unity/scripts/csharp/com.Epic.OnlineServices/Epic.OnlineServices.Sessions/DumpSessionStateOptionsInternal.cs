using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000123")]
internal struct DumpSessionStateOptionsInternal : ISettable<DumpSessionStateOptions>, IDisposable
{
	[Token(Token = "0x4000451")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000452")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x60006F3")]
	[Address(RVA = "0x1B5594C", Offset = "0x1B5194C", Length = "0x78")]
	public void Set(ref DumpSessionStateOptions other)
	{
	}

	[Token(Token = "0x60006F4")]
	[Address(RVA = "0x1B559C4", Offset = "0x1B519C4", Length = "0x54")]
	public void Dispose()
	{
	}
}
