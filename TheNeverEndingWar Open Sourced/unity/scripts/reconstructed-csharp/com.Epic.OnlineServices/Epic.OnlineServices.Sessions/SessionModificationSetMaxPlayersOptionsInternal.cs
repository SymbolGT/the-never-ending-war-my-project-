using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001A0")]
internal struct SessionModificationSetMaxPlayersOptionsInternal : ISettable<SessionModificationSetMaxPlayersOptions>, IDisposable
{
	[Token(Token = "0x4000538")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000539")]
	[FieldOffset(Offset = "0x4")]
	private uint m_MaxPlayers;

	[Token(Token = "0x60008AD")]
	[Address(RVA = "0x1B5CC4C", Offset = "0x1B58C4C", Length = "0x14")]
	public void Set(ref SessionModificationSetMaxPlayersOptions other)
	{
		m_ApiVersion = 1;
		m_MaxPlayers = other.MaxPlayers__BackingField;
	}

	[Token(Token = "0x60008AE")]
	[Address(RVA = "0x1B5CF80", Offset = "0x1B58F80", Length = "0x4")]
	public void Dispose()
	{
	}
}
