using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200073A")]
internal struct LogPlayerUseWeaponDataInternal : ISettable<LogPlayerUseWeaponData>, IDisposable
{
	[Token(Token = "0x40013DE")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_PlayerHandle;

	[Token(Token = "0x40013DF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PlayerPosition;

	[Token(Token = "0x40013E0")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_PlayerViewRotation;

	[Token(Token = "0x40013E1")]
	[FieldOffset(Offset = "0x18")]
	private int m_IsPlayerViewZoomed;

	[Token(Token = "0x40013E2")]
	[FieldOffset(Offset = "0x1C")]
	private int m_IsMeleeAttack;

	[Token(Token = "0x40013E3")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_WeaponName;

	[Token(Token = "0x6001E2E")]
	[Address(RVA = "0x1BBAFA0", Offset = "0x1BB6FA0", Length = "0x10C")]
	public void Set(ref LogPlayerUseWeaponData other)
	{
	}

	[Token(Token = "0x6001E2F")]
	[Address(RVA = "0x1BBB0AC", Offset = "0x1BB70AC", Length = "0x70")]
	public void Dispose()
	{
	}
}
