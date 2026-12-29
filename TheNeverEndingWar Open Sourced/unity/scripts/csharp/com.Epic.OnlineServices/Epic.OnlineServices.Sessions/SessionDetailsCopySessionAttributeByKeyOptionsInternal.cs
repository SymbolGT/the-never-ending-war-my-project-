using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000183")]
internal struct SessionDetailsCopySessionAttributeByKeyOptionsInternal : ISettable<SessionDetailsCopySessionAttributeByKeyOptions>, IDisposable
{
	[Token(Token = "0x40004E3")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40004E4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AttrKey;

	[Token(Token = "0x6000839")]
	[Address(RVA = "0x1B5B888", Offset = "0x1B57888", Length = "0x7C")]
	public void Set(ref SessionDetailsCopySessionAttributeByKeyOptions other)
	{
	}

	[Token(Token = "0x600083A")]
	[Address(RVA = "0x1B5BAE4", Offset = "0x1B57AE4", Length = "0x58")]
	public void Dispose()
	{
	}
}
