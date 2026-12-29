using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200041F")]
internal struct KickMemberOptionsInternal : ISettable<KickMemberOptions>, IDisposable
{
	[Token(Token = "0x4000BD9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000BDA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000BDB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000BDC")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x600125D")]
	[Address(RVA = "0x1B864D0", Offset = "0x1B824D0", Length = "0x9C")]
	public void Set(ref KickMemberOptions other)
	{
	}

	[Token(Token = "0x600125E")]
	[Address(RVA = "0x1B8656C", Offset = "0x1B8256C", Length = "0x70")]
	public void Dispose()
	{
	}
}
