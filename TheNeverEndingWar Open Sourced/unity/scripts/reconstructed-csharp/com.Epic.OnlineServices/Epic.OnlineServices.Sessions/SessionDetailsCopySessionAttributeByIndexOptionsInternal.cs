using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000181")]
internal struct SessionDetailsCopySessionAttributeByIndexOptionsInternal : ISettable<SessionDetailsCopySessionAttributeByIndexOptions>, IDisposable
{
	[Token(Token = "0x40004E0")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40004E1")]
	[FieldOffset(Offset = "0x4")]
	private uint m_AttrIndex;

	[Token(Token = "0x6000835")]
	[Address(RVA = "0x1B5B790", Offset = "0x1B57790", Length = "0x14")]
	public void Set(ref SessionDetailsCopySessionAttributeByIndexOptions other)
	{
		m_ApiVersion = 1;
		m_AttrIndex = other.AttrIndex__BackingField;
	}

	[Token(Token = "0x6000836")]
	[Address(RVA = "0x1B5BAD0", Offset = "0x1B57AD0", Length = "0x4")]
	public void Dispose()
	{
	}
}
