using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000F4")]
public struct QueryStatsOptions
{
	[Token(Token = "0x170000E5")]
	[field: Token(Token = "0x40003E5")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000668")]
		[Address(RVA = "0x1B53DB8", Offset = "0x1B4FDB8", Length = "0x8")]
		get;
		[Token(Token = "0x6000669")]
		[Address(RVA = "0x1B53DC0", Offset = "0x1B4FDC0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000E6")]
	[field: Token(Token = "0x40003E6")]
	[field: FieldOffset(Offset = "0x8")]
	public DateTimeOffset? StartTime
	{
		[Token(Token = "0x600066A")]
		[Address(RVA = "0x1B53DC8", Offset = "0x1B4FDC8", Length = "0x14")]
		get;
		[Token(Token = "0x600066B")]
		[Address(RVA = "0x1B53DDC", Offset = "0x1B4FDDC", Length = "0x14")]
		set;
	}

	[Token(Token = "0x170000E7")]
	[field: Token(Token = "0x40003E7")]
	[field: FieldOffset(Offset = "0x20")]
	public DateTimeOffset? EndTime
	{
		[Token(Token = "0x600066C")]
		[Address(RVA = "0x1B53DF0", Offset = "0x1B4FDF0", Length = "0x14")]
		get;
		[Token(Token = "0x600066D")]
		[Address(RVA = "0x1B53E04", Offset = "0x1B4FE04", Length = "0x14")]
		set;
	}

	[Token(Token = "0x170000E8")]
	[field: Token(Token = "0x40003E8")]
	[field: FieldOffset(Offset = "0x38")]
	public Utf8String[] StatNames
	{
		[Token(Token = "0x600066E")]
		[Address(RVA = "0x1B53E18", Offset = "0x1B4FE18", Length = "0x8")]
		get;
		[Token(Token = "0x600066F")]
		[Address(RVA = "0x1B53E20", Offset = "0x1B4FE20", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000E9")]
	[field: Token(Token = "0x40003E9")]
	[field: FieldOffset(Offset = "0x40")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6000670")]
		[Address(RVA = "0x1B53E28", Offset = "0x1B4FE28", Length = "0x8")]
		get;
		[Token(Token = "0x6000671")]
		[Address(RVA = "0x1B53E30", Offset = "0x1B4FE30", Length = "0x8")]
		set;
	}
}
