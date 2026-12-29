using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000736")]
internal struct LogPlayerTickOptionsInternal : ISettable<LogPlayerTickOptions>, IDisposable
{
	[Token(Token = "0x40013C7")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40013C8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PlayerHandle;

	[Token(Token = "0x40013C9")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_PlayerPosition;

	[Token(Token = "0x40013CA")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_PlayerViewRotation;

	[Token(Token = "0x40013CB")]
	[FieldOffset(Offset = "0x20")]
	private int m_IsPlayerViewZoomed;

	[Token(Token = "0x40013CC")]
	[FieldOffset(Offset = "0x24")]
	private float m_PlayerHealth;

	[Token(Token = "0x40013CD")]
	[FieldOffset(Offset = "0x28")]
	private AntiCheatCommonPlayerMovementState m_PlayerMovementState;

	[Token(Token = "0x40013CE")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_PlayerViewPosition;

	[Token(Token = "0x6001E16")]
	[Address(RVA = "0x1BB8254", Offset = "0x1BB4254", Length = "0x114")]
	public void Set(ref LogPlayerTickOptions other)
	{
	}

	[Token(Token = "0x6001E17")]
	[Address(RVA = "0x1BBAE70", Offset = "0x1BB6E70", Length = "0x70")]
	public void Dispose()
	{
	}
}
