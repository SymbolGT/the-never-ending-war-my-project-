using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20000FD")]
internal struct ActiveSessionGetRegisteredPlayerByIndexOptionsInternal : ISettable<ActiveSessionGetRegisteredPlayerByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000407")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000408")]
	[FieldOffset(Offset = "0x4")]
	private uint m_PlayerIndex;

	[Token(Token = "0x600068E")]
	[Address(RVA = "0x1B54810", Offset = "0x1B50810", Length = "0x14")]
	public void Set(ref ActiveSessionGetRegisteredPlayerByIndexOptions other)
	{
		m_ApiVersion = 1;
		m_PlayerIndex = other.PlayerIndex__BackingField;
	}

	[Token(Token = "0x600068F")]
	[Address(RVA = "0x1B548DC", Offset = "0x1B508DC", Length = "0x4")]
	public void Dispose()
	{
	}
}
