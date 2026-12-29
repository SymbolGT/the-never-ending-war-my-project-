using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200043D")]
internal struct LobbyDetailsGetMemberAttributeCountOptionsInternal : ISettable<LobbyDetailsGetMemberAttributeCountOptions>, IDisposable
{
	[Token(Token = "0x4000C13")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000C14")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x60012B7")]
	[Address(RVA = "0x1B874F4", Offset = "0x1B834F4", Length = "0x7C")]
	public void Set(ref LobbyDetailsGetMemberAttributeCountOptions other)
	{
	}

	[Token(Token = "0x60012B8")]
	[Address(RVA = "0x1B878EC", Offset = "0x1B838EC", Length = "0x58")]
	public void Dispose()
	{
	}
}
