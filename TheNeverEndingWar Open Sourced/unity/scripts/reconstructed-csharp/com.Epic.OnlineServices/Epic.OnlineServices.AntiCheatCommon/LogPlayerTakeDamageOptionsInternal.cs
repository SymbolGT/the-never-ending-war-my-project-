using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000734")]
internal struct LogPlayerTakeDamageOptionsInternal : ISettable<LogPlayerTakeDamageOptions>, IDisposable
{
	[Token(Token = "0x40013AC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40013AD")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_VictimPlayerHandle;

	[Token(Token = "0x40013AE")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_VictimPlayerPosition;

	[Token(Token = "0x40013AF")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_VictimPlayerViewRotation;

	[Token(Token = "0x40013B0")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_AttackerPlayerHandle;

	[Token(Token = "0x40013B1")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_AttackerPlayerPosition;

	[Token(Token = "0x40013B2")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_AttackerPlayerViewRotation;

	[Token(Token = "0x40013B3")]
	[FieldOffset(Offset = "0x38")]
	private int m_IsHitscanAttack;

	[Token(Token = "0x40013B4")]
	[FieldOffset(Offset = "0x3C")]
	private int m_HasLineOfSight;

	[Token(Token = "0x40013B5")]
	[FieldOffset(Offset = "0x40")]
	private int m_IsCriticalHit;

	[Token(Token = "0x40013B6")]
	[FieldOffset(Offset = "0x44")]
	private uint m_HitBoneId_DEPRECATED;

	[Token(Token = "0x40013B7")]
	[FieldOffset(Offset = "0x48")]
	private float m_DamageTaken;

	[Token(Token = "0x40013B8")]
	[FieldOffset(Offset = "0x4C")]
	private float m_HealthRemaining;

	[Token(Token = "0x40013B9")]
	[FieldOffset(Offset = "0x50")]
	private AntiCheatCommonPlayerTakeDamageSource m_DamageSource;

	[Token(Token = "0x40013BA")]
	[FieldOffset(Offset = "0x54")]
	private AntiCheatCommonPlayerTakeDamageType m_DamageType;

	[Token(Token = "0x40013BB")]
	[FieldOffset(Offset = "0x58")]
	private AntiCheatCommonPlayerTakeDamageResult m_DamageResult;

	[Token(Token = "0x40013BC")]
	[FieldOffset(Offset = "0x60")]
	private IntPtr m_PlayerUseWeaponData;

	[Token(Token = "0x40013BD")]
	[FieldOffset(Offset = "0x68")]
	private uint m_TimeSincePlayerUseWeaponMs;

	[Token(Token = "0x40013BE")]
	[FieldOffset(Offset = "0x70")]
	private IntPtr m_DamagePosition;

	[Token(Token = "0x40013BF")]
	[FieldOffset(Offset = "0x78")]
	private IntPtr m_AttackerPlayerViewPosition;

	[Token(Token = "0x6001E06")]
	[Address(RVA = "0x1BB7FC4", Offset = "0x1BB3FC4", Length = "0x1E8")]
	public unsafe void Set(ref LogPlayerTakeDamageOptions other)
	{
		Dispose();
		m_ApiVersion = 4;
		m_VictimPlayerHandle = other.VictimPlayerHandle__BackingField;
		Vec3f? vec3f = other.VictimPlayerPosition__BackingField;
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatCommon.LogPlayerTakeDamageOptions&)+10]
		Helper.Set<Vec3f, Vec3fInternal>(vec3f, ref *(IntPtr*)null);
		object obj = default;
		Helper.Set<Quat, QuatInternal>((Quat?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTakeDamageOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		m_AttackerPlayerHandle = other.AttackerPlayerHandle__BackingField;
		Vec3f? vec3f2 = other.AttackerPlayerPosition__BackingField;
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatCommon.LogPlayerTakeDamageOptions&)+40]
		Helper.Set<Vec3f, Vec3fInternal>(vec3f2, ref *(IntPtr*)null);
		object obj2 = default;
		Helper.Set<Quat, QuatInternal>((Quat?)(object)(&obj2), ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTakeDamageOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
		Helper.Set(other.IsHitscanAttack__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTakeDamageOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56)));
		Helper.Set(other.HasLineOfSight__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTakeDamageOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 60)));
		Helper.Set(other.IsCriticalHit__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTakeDamageOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64)));
		ref IntPtr to = ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTakeDamageOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 96));
		m_HitBoneId_DEPRECATED = other.HitBoneId_DEPRECATED__BackingField;
		m_DamageTaken = other.DamageTaken__BackingField;
		m_HealthRemaining = other.HealthRemaining__BackingField;
		m_DamageSource = other.DamageSource__BackingField;
		m_DamageType = other.DamageType__BackingField;
		m_DamageResult = other.DamageResult__BackingField;
		object obj3 = default;
		Helper.Set<LogPlayerUseWeaponData, LogPlayerUseWeaponDataInternal>((LogPlayerUseWeaponData?)(object)(&obj3), ref to);
		m_TimeSincePlayerUseWeaponMs = other.TimeSincePlayerUseWeaponMs__BackingField;
		Vec3f? vec3f3 = other.DamagePosition__BackingField;
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatCommon.LogPlayerTakeDamageOptions&)+C4]
		Helper.Set<Vec3f, Vec3fInternal>(vec3f3, ref *(IntPtr*)null);
		Vec3f? vec3f4 = other.AttackerPlayerViewPosition__BackingField;
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatCommon.LogPlayerTakeDamageOptions&)+D4]
		Helper.Set<Vec3f, Vec3fInternal>(vec3f4, ref *(IntPtr*)null);
	}

	[Token(Token = "0x6001E07")]
	[Address(RVA = "0x1BBAD40", Offset = "0x1BB6D40", Length = "0xA0")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTakeDamageOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTakeDamageOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTakeDamageOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTakeDamageOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTakeDamageOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 96)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTakeDamageOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 112)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTakeDamageOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 120)));
	}
}
