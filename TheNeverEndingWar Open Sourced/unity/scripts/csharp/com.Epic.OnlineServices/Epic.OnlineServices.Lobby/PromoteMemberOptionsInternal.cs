using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004CE")]
internal struct PromoteMemberOptionsInternal : ISettable<PromoteMemberOptions>, IDisposable
{
	[Token(Token = "0x4000D37")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000D38")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000D39")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000D3A")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x60014DA")]
	[Address(RVA = "0x1B8B1D4", Offset = "0x1B871D4", Length = "0x9C")]
	public void Set(ref PromoteMemberOptions other)
	{
	}

	[Token(Token = "0x60014DB")]
	[Address(RVA = "0x1B949B4", Offset = "0x1B909B4", Length = "0x70")]
	public void Dispose()
	{
	}
}
