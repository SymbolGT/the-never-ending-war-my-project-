using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000462")]
internal struct LobbyModificationSetMaxMembersOptionsInternal : ISettable<LobbyModificationSetMaxMembersOptions>, IDisposable
{
	[Token(Token = "0x4000CD9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CDA")]
	[FieldOffset(Offset = "0x4")]
	private uint m_MaxMembers;

	[Token(Token = "0x600137D")]
	[Address(RVA = "0x1B8D54C", Offset = "0x1B8954C", Length = "0x14")]
	public void Set(ref LobbyModificationSetMaxMembersOptions other)
	{
		m_ApiVersion = 1;
		m_MaxMembers = other.MaxMembers__BackingField;
	}

	[Token(Token = "0x600137E")]
	[Address(RVA = "0x1B8D904", Offset = "0x1B89904", Length = "0x4")]
	public void Dispose()
	{
	}
}
