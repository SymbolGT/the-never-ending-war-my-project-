using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200043F")]
internal struct LobbyDetailsGetMemberByIndexOptionsInternal : ISettable<LobbyDetailsGetMemberByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000C16")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000C17")]
	[FieldOffset(Offset = "0x4")]
	private uint m_MemberIndex;

	[Token(Token = "0x60012BB")]
	[Address(RVA = "0x1B87630", Offset = "0x1B83630", Length = "0x14")]
	public void Set(ref LobbyDetailsGetMemberByIndexOptions other)
	{
		m_ApiVersion = 1;
		m_MemberIndex = other.MemberIndex__BackingField;
	}

	[Token(Token = "0x60012BC")]
	[Address(RVA = "0x1B87954", Offset = "0x1B83954", Length = "0x4")]
	public void Dispose()
	{
	}
}
