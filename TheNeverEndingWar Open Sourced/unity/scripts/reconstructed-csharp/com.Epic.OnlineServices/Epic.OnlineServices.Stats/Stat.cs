using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000F6")]
public struct Stat
{
	[Token(Token = "0x170000EA")]
	[field: Token(Token = "0x40003F1")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Name
	{
		[Token(Token = "0x6000674")]
		[Address(RVA = "0x1B53F74", Offset = "0x1B4FF74", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000675")]
		[Address(RVA = "0x1B53F7C", Offset = "0x1B4FF7C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000EB")]
	[field: Token(Token = "0x40003F2")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe DateTimeOffset? StartTime
	{
		[CompilerGenerated]
		[Token(Token = "0x6000676")]
		[Address(RVA = "0x1B53F84", Offset = "0x1B4FF84", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Stats.Stat)+18]
			_ = 0;
			return (DateTimeOffset?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6000677")]
		[Address(RVA = "0x1B53F98", Offset = "0x1B4FF98", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<System.DateTimeOffset>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x170000EC")]
	[field: Token(Token = "0x40003F3")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe DateTimeOffset? EndTime
	{
		[CompilerGenerated]
		[Token(Token = "0x6000678")]
		[Address(RVA = "0x1B53FAC", Offset = "0x1B4FFAC", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Stats.Stat)+30]
			_ = 0;
			return (DateTimeOffset?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6000679")]
		[Address(RVA = "0x1B53FC0", Offset = "0x1B4FFC0", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<System.DateTimeOffset>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x170000ED")]
	[field: Token(Token = "0x40003F4")]
	[field: FieldOffset(Offset = "0x38")]
	public int Value
	{
		[Token(Token = "0x600067A")]
		[Address(RVA = "0x1B53FD4", Offset = "0x1B4FFD4", Length = "0x8")]
		get;
		[Token(Token = "0x600067B")]
		[Address(RVA = "0x1B53FDC", Offset = "0x1B4FFDC", Length = "0x8")]
		set;
	}
}
