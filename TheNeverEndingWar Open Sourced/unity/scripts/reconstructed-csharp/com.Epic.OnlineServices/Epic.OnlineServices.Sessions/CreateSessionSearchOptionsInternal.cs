using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200011D")]
internal struct CreateSessionSearchOptionsInternal : ISettable<CreateSessionSearchOptions>, IDisposable
{
	[Token(Token = "0x4000447")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000448")]
	[FieldOffset(Offset = "0x4")]
	private uint m_MaxSearchResults;

	[Token(Token = "0x60006E3")]
	[Address(RVA = "0x1B5576C", Offset = "0x1B5176C", Length = "0x14")]
	public void Set(ref CreateSessionSearchOptions other)
	{
		m_ApiVersion = 1;
		m_MaxSearchResults = other.MaxSearchResults__BackingField;
	}

	[Token(Token = "0x60006E4")]
	[Address(RVA = "0x1B55780", Offset = "0x1B51780", Length = "0x4")]
	public void Dispose()
	{
	}
}
