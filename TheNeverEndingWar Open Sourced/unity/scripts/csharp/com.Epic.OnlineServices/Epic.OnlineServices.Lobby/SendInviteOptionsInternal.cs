using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004DC")]
internal struct SendInviteOptionsInternal : ISettable<SendInviteOptions>, IDisposable
{
	[Token(Token = "0x4000D62")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000D63")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000D64")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000D65")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6001518")]
	[Address(RVA = "0x1B8BE9C", Offset = "0x1B87E9C", Length = "0x9C")]
	public void Set(ref SendInviteOptions other)
	{
	}

	[Token(Token = "0x6001519")]
	[Address(RVA = "0x1B9502C", Offset = "0x1B9102C", Length = "0x70")]
	public void Dispose()
	{
	}
}
