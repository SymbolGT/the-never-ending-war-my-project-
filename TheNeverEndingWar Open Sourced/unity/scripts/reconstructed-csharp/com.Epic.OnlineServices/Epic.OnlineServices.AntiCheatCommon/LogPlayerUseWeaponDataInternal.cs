using System;
using System.Runtime.CompilerServices;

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
	public unsafe void Set(ref LogPlayerUseWeaponData other)
	{
		Dispose();
		m_PlayerHandle = other.PlayerHandle__BackingField;
		Vec3f? vec3f = other.PlayerPosition__BackingField;
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatCommon.LogPlayerUseWeaponData&)+10]
		Helper.Set<Vec3f, Vec3fInternal>(vec3f, ref *(IntPtr*)null);
		object obj = default;
		Helper.Set<Quat, QuatInternal>((Quat?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerUseWeaponDataInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set(other.IsPlayerViewZoomed__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerUseWeaponDataInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Set(other.IsMeleeAttack__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerUseWeaponDataInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 28)));
		Helper.Set(other.WeaponName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerUseWeaponDataInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}

	[Token(Token = "0x6001E2F")]
	[Address(RVA = "0x1BBB0AC", Offset = "0x1BB70AC", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerUseWeaponDataInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerUseWeaponDataInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerUseWeaponDataInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}
}
