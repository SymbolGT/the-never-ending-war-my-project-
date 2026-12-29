using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000460")]
internal struct LobbyModificationSetInvitesAllowedOptionsInternal : ISettable<LobbyModificationSetInvitesAllowedOptions>, IDisposable
{
	[Token(Token = "0x4000CD6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CD7")]
	[FieldOffset(Offset = "0x4")]
	private int m_InvitesAllowed;

	[Token(Token = "0x6001379")]
	[Address(RVA = "0x1B8D438", Offset = "0x1B89438", Length = "0x78")]
	public void Set(ref LobbyModificationSetInvitesAllowedOptions other)
	{
	}

	[Token(Token = "0x600137A")]
	[Address(RVA = "0x1B8D8F0", Offset = "0x1B898F0", Length = "0x4")]
	public void Dispose()
	{
	}
}
