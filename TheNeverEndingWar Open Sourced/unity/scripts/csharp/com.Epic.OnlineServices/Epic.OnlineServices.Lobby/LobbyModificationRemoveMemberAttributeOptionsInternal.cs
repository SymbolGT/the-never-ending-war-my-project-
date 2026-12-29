using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200045A")]
internal struct LobbyModificationRemoveMemberAttributeOptionsInternal : ISettable<LobbyModificationRemoveMemberAttributeOptions>, IDisposable
{
	[Token(Token = "0x4000CCC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CCD")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x600136D")]
	[Address(RVA = "0x1B8D0D0", Offset = "0x1B890D0", Length = "0x7C")]
	public void Set(ref LobbyModificationRemoveMemberAttributeOptions other)
	{
	}

	[Token(Token = "0x600136E")]
	[Address(RVA = "0x1B8D7B8", Offset = "0x1B897B8", Length = "0x58")]
	public void Dispose()
	{
	}
}
