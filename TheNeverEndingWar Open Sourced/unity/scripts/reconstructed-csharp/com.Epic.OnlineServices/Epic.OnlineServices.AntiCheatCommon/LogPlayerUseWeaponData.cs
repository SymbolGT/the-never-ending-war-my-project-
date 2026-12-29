using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000739")]
public struct LogPlayerUseWeaponData
{
	[Token(Token = "0x17000761")]
	[field: Token(Token = "0x40013D8")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr PlayerHandle
	{
		[Token(Token = "0x6001E22")]
		[Address(RVA = "0x1BBAF24", Offset = "0x1BB6F24", Length = "0x8")]
		get;
		[Token(Token = "0x6001E23")]
		[Address(RVA = "0x1BBAF2C", Offset = "0x1BB6F2C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000762")]
	[field: Token(Token = "0x40013D9")]
	[field: FieldOffset(Offset = "0x8")]
	public Vec3f? PlayerPosition
	{
		[Token(Token = "0x6001E24")]
		[Address(RVA = "0x1BBAF34", Offset = "0x1BB6F34", Length = "0xC")]
		get;
		[Token(Token = "0x6001E25")]
		[Address(RVA = "0x1BBAF40", Offset = "0x1BB6F40", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000763")]
	[field: Token(Token = "0x40013DA")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Quat? PlayerViewRotation
	{
		[CompilerGenerated]
		[Token(Token = "0x6001E26")]
		[Address(RVA = "0x1BBAF48", Offset = "0x1BB6F48", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatCommon.LogPlayerUseWeaponData)+28]
			_ = 0;
			return (Quat?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001E27")]
		[Address(RVA = "0x1BBAF5C", Offset = "0x1BB6F5C", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.AntiCheatCommon.Quat>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x17000764")]
	[field: Token(Token = "0x40013DB")]
	[field: FieldOffset(Offset = "0x2C")]
	public bool IsPlayerViewZoomed
	{
		[Token(Token = "0x6001E28")]
		[Address(RVA = "0x1BBAF70", Offset = "0x1BB6F70", Length = "0x8")]
		get;
		[Token(Token = "0x6001E29")]
		[Address(RVA = "0x1BBAF78", Offset = "0x1BB6F78", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000765")]
	[field: Token(Token = "0x40013DC")]
	[field: FieldOffset(Offset = "0x2D")]
	public bool IsMeleeAttack
	{
		[Token(Token = "0x6001E2A")]
		[Address(RVA = "0x1BBAF80", Offset = "0x1BB6F80", Length = "0x8")]
		get;
		[Token(Token = "0x6001E2B")]
		[Address(RVA = "0x1BBAF88", Offset = "0x1BB6F88", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000766")]
	[field: Token(Token = "0x40013DD")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe Utf8String WeaponName
	{
		[Token(Token = "0x6001E2C")]
		[Address(RVA = "0x1BBAF90", Offset = "0x1BB6F90", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001E2D")]
		[Address(RVA = "0x1BBAF98", Offset = "0x1BB6F98", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
