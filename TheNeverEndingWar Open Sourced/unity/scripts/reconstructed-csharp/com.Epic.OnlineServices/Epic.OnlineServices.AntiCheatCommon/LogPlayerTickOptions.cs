using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000735")]
public struct LogPlayerTickOptions
{
	[Token(Token = "0x17000756")]
	[field: Token(Token = "0x40013C0")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr PlayerHandle
	{
		[Token(Token = "0x6001E08")]
		[Address(RVA = "0x1BBADE0", Offset = "0x1BB6DE0", Length = "0x8")]
		get;
		[Token(Token = "0x6001E09")]
		[Address(RVA = "0x1BBADE8", Offset = "0x1BB6DE8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000757")]
	[field: Token(Token = "0x40013C1")]
	[field: FieldOffset(Offset = "0x8")]
	public Vec3f? PlayerPosition
	{
		[Token(Token = "0x6001E0A")]
		[Address(RVA = "0x1BBADF0", Offset = "0x1BB6DF0", Length = "0xC")]
		get;
		[Token(Token = "0x6001E0B")]
		[Address(RVA = "0x1BBADFC", Offset = "0x1BB6DFC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000758")]
	[field: Token(Token = "0x40013C2")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Quat? PlayerViewRotation
	{
		[CompilerGenerated]
		[Token(Token = "0x6001E0C")]
		[Address(RVA = "0x1BBAE04", Offset = "0x1BB6E04", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatCommon.LogPlayerTickOptions)+28]
			_ = 0;
			return (Quat?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001E0D")]
		[Address(RVA = "0x1BBAE18", Offset = "0x1BB6E18", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.AntiCheatCommon.Quat>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x17000759")]
	[field: Token(Token = "0x40013C3")]
	[field: FieldOffset(Offset = "0x2C")]
	public bool IsPlayerViewZoomed
	{
		[Token(Token = "0x6001E0E")]
		[Address(RVA = "0x1BBAE2C", Offset = "0x1BB6E2C", Length = "0x8")]
		get;
		[Token(Token = "0x6001E0F")]
		[Address(RVA = "0x1BBAE34", Offset = "0x1BB6E34", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700075A")]
	[field: Token(Token = "0x40013C4")]
	[field: FieldOffset(Offset = "0x30")]
	public float PlayerHealth
	{
		[Token(Token = "0x6001E10")]
		[Address(RVA = "0x1BBAE3C", Offset = "0x1BB6E3C", Length = "0x8")]
		get;
		[Token(Token = "0x6001E11")]
		[Address(RVA = "0x1BBAE44", Offset = "0x1BB6E44", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700075B")]
	[field: Token(Token = "0x40013C5")]
	[field: FieldOffset(Offset = "0x34")]
	public AntiCheatCommonPlayerMovementState PlayerMovementState
	{
		[Token(Token = "0x6001E12")]
		[Address(RVA = "0x1BBAE4C", Offset = "0x1BB6E4C", Length = "0x8")]
		get;
		[Token(Token = "0x6001E13")]
		[Address(RVA = "0x1BBAE54", Offset = "0x1BB6E54", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700075C")]
	[field: Token(Token = "0x40013C6")]
	[field: FieldOffset(Offset = "0x38")]
	public Vec3f? PlayerViewPosition
	{
		[Token(Token = "0x6001E14")]
		[Address(RVA = "0x1BBAE5C", Offset = "0x1BB6E5C", Length = "0xC")]
		get;
		[Token(Token = "0x6001E15")]
		[Address(RVA = "0x1BBAE68", Offset = "0x1BB6E68", Length = "0x8")]
		set;
	}
}
