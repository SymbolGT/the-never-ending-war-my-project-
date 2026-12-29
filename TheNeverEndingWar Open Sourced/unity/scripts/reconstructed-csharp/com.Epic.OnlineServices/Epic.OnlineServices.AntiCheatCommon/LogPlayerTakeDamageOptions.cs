using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000733")]
public struct LogPlayerTakeDamageOptions
{
	[Token(Token = "0x17000743")]
	[field: Token(Token = "0x4001399")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr VictimPlayerHandle
	{
		[Token(Token = "0x6001DE0")]
		[Address(RVA = "0x1BBAB88", Offset = "0x1BB6B88", Length = "0x8")]
		get;
		[Token(Token = "0x6001DE1")]
		[Address(RVA = "0x1BBAB90", Offset = "0x1BB6B90", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000744")]
	[field: Token(Token = "0x400139A")]
	[field: FieldOffset(Offset = "0x8")]
	public Vec3f? VictimPlayerPosition
	{
		[Token(Token = "0x6001DE2")]
		[Address(RVA = "0x1BBAB98", Offset = "0x1BB6B98", Length = "0xC")]
		get;
		[Token(Token = "0x6001DE3")]
		[Address(RVA = "0x1BBABA4", Offset = "0x1BB6BA4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000745")]
	[field: Token(Token = "0x400139B")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Quat? VictimPlayerViewRotation
	{
		[CompilerGenerated]
		[Token(Token = "0x6001DE4")]
		[Address(RVA = "0x1BBABAC", Offset = "0x1BB6BAC", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatCommon.LogPlayerTakeDamageOptions)+28]
			_ = 0;
			return (Quat?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001DE5")]
		[Address(RVA = "0x1BBABC0", Offset = "0x1BB6BC0", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.AntiCheatCommon.Quat>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x17000746")]
	[field: Token(Token = "0x400139C")]
	[field: FieldOffset(Offset = "0x30")]
	public IntPtr AttackerPlayerHandle
	{
		[Token(Token = "0x6001DE6")]
		[Address(RVA = "0x1BBABD4", Offset = "0x1BB6BD4", Length = "0x8")]
		get;
		[Token(Token = "0x6001DE7")]
		[Address(RVA = "0x1BBABDC", Offset = "0x1BB6BDC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000747")]
	[field: Token(Token = "0x400139D")]
	[field: FieldOffset(Offset = "0x38")]
	public Vec3f? AttackerPlayerPosition
	{
		[Token(Token = "0x6001DE8")]
		[Address(RVA = "0x1BBABE4", Offset = "0x1BB6BE4", Length = "0xC")]
		get;
		[Token(Token = "0x6001DE9")]
		[Address(RVA = "0x1BBABF0", Offset = "0x1BB6BF0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000748")]
	[field: Token(Token = "0x400139E")]
	[field: FieldOffset(Offset = "0x48")]
	public unsafe Quat? AttackerPlayerViewRotation
	{
		[CompilerGenerated]
		[Token(Token = "0x6001DEA")]
		[Address(RVA = "0x1BBABF8", Offset = "0x1BB6BF8", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatCommon.LogPlayerTakeDamageOptions)+58]
			_ = 0;
			return (Quat?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001DEB")]
		[Address(RVA = "0x1BBAC0C", Offset = "0x1BB6C0C", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.AntiCheatCommon.Quat>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x17000749")]
	[field: Token(Token = "0x400139F")]
	[field: FieldOffset(Offset = "0x5C")]
	public bool IsHitscanAttack
	{
		[Token(Token = "0x6001DEC")]
		[Address(RVA = "0x1BBAC20", Offset = "0x1BB6C20", Length = "0x8")]
		get;
		[Token(Token = "0x6001DED")]
		[Address(RVA = "0x1BBAC28", Offset = "0x1BB6C28", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700074A")]
	[field: Token(Token = "0x40013A0")]
	[field: FieldOffset(Offset = "0x5D")]
	public bool HasLineOfSight
	{
		[Token(Token = "0x6001DEE")]
		[Address(RVA = "0x1BBAC30", Offset = "0x1BB6C30", Length = "0x8")]
		get;
		[Token(Token = "0x6001DEF")]
		[Address(RVA = "0x1BBAC38", Offset = "0x1BB6C38", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700074B")]
	[field: Token(Token = "0x40013A1")]
	[field: FieldOffset(Offset = "0x5E")]
	public bool IsCriticalHit
	{
		[Token(Token = "0x6001DF0")]
		[Address(RVA = "0x1BBAC40", Offset = "0x1BB6C40", Length = "0x8")]
		get;
		[Token(Token = "0x6001DF1")]
		[Address(RVA = "0x1BBAC48", Offset = "0x1BB6C48", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700074C")]
	[field: Token(Token = "0x40013A2")]
	[field: FieldOffset(Offset = "0x60")]
	public uint HitBoneId_DEPRECATED
	{
		[Token(Token = "0x6001DF2")]
		[Address(RVA = "0x1BBAC50", Offset = "0x1BB6C50", Length = "0x8")]
		get;
		[Token(Token = "0x6001DF3")]
		[Address(RVA = "0x1BBAC58", Offset = "0x1BB6C58", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700074D")]
	[field: Token(Token = "0x40013A3")]
	[field: FieldOffset(Offset = "0x64")]
	public float DamageTaken
	{
		[Token(Token = "0x6001DF4")]
		[Address(RVA = "0x1BBAC60", Offset = "0x1BB6C60", Length = "0x8")]
		get;
		[Token(Token = "0x6001DF5")]
		[Address(RVA = "0x1BBAC68", Offset = "0x1BB6C68", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700074E")]
	[field: Token(Token = "0x40013A4")]
	[field: FieldOffset(Offset = "0x68")]
	public float HealthRemaining
	{
		[Token(Token = "0x6001DF6")]
		[Address(RVA = "0x1BBAC70", Offset = "0x1BB6C70", Length = "0x8")]
		get;
		[Token(Token = "0x6001DF7")]
		[Address(RVA = "0x1BBAC78", Offset = "0x1BB6C78", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700074F")]
	[field: Token(Token = "0x40013A5")]
	[field: FieldOffset(Offset = "0x6C")]
	public AntiCheatCommonPlayerTakeDamageSource DamageSource
	{
		[Token(Token = "0x6001DF8")]
		[Address(RVA = "0x1BBAC80", Offset = "0x1BB6C80", Length = "0x8")]
		get;
		[Token(Token = "0x6001DF9")]
		[Address(RVA = "0x1BBAC88", Offset = "0x1BB6C88", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000750")]
	[field: Token(Token = "0x40013A6")]
	[field: FieldOffset(Offset = "0x70")]
	public AntiCheatCommonPlayerTakeDamageType DamageType
	{
		[Token(Token = "0x6001DFA")]
		[Address(RVA = "0x1BBAC90", Offset = "0x1BB6C90", Length = "0x8")]
		get;
		[Token(Token = "0x6001DFB")]
		[Address(RVA = "0x1BBAC98", Offset = "0x1BB6C98", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000751")]
	[field: Token(Token = "0x40013A7")]
	[field: FieldOffset(Offset = "0x74")]
	public AntiCheatCommonPlayerTakeDamageResult DamageResult
	{
		[Token(Token = "0x6001DFC")]
		[Address(RVA = "0x1BBACA0", Offset = "0x1BB6CA0", Length = "0x8")]
		get;
		[Token(Token = "0x6001DFD")]
		[Address(RVA = "0x1BBACA8", Offset = "0x1BB6CA8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000752")]
	[field: Token(Token = "0x40013A8")]
	[field: FieldOffset(Offset = "0x78")]
	public unsafe LogPlayerUseWeaponData? PlayerUseWeaponData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001DFE")]
		[Address(RVA = "0x1BBACB0", Offset = "0x1BB6CB0", Length = "0x1C")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatCommon.LogPlayerTakeDamageOptions)+88]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatCommon.LogPlayerTakeDamageOptions)+98]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatCommon.LogPlayerTakeDamageOptions)+A8]
			_ = 0;
			return (LogPlayerUseWeaponData?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001DFF")]
		[Address(RVA = "0x1BBACCC", Offset = "0x1BB6CCC", Length = "0x2C")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.AntiCheatCommon.LogPlayerUseWeaponData>)+30]
			_ = 0;
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.AntiCheatCommon.LogPlayerUseWeaponData>)+20]
			_ = 0;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 176));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.AntiCheatCommon.LogPlayerUseWeaponData>)+10]
			_ = 0;
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000753")]
	[field: Token(Token = "0x40013A9")]
	[field: FieldOffset(Offset = "0xB8")]
	public uint TimeSincePlayerUseWeaponMs
	{
		[Token(Token = "0x6001E00")]
		[Address(RVA = "0x1BBACF8", Offset = "0x1BB6CF8", Length = "0x8")]
		get;
		[Token(Token = "0x6001E01")]
		[Address(RVA = "0x1BBAD00", Offset = "0x1BB6D00", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000754")]
	[field: Token(Token = "0x40013AA")]
	[field: FieldOffset(Offset = "0xBC")]
	public Vec3f? DamagePosition
	{
		[Token(Token = "0x6001E02")]
		[Address(RVA = "0x1BBAD08", Offset = "0x1BB6D08", Length = "0x10")]
		get;
		[Token(Token = "0x6001E03")]
		[Address(RVA = "0x1BBAD18", Offset = "0x1BB6D18", Length = "0xC")]
		set;
	}

	[Token(Token = "0x17000755")]
	[field: Token(Token = "0x40013AB")]
	[field: FieldOffset(Offset = "0xCC")]
	public Vec3f? AttackerPlayerViewPosition
	{
		[Token(Token = "0x6001E04")]
		[Address(RVA = "0x1BBAD24", Offset = "0x1BB6D24", Length = "0x10")]
		get;
		[Token(Token = "0x6001E05")]
		[Address(RVA = "0x1BBAD34", Offset = "0x1BB6D34", Length = "0xC")]
		set;
	}
}
