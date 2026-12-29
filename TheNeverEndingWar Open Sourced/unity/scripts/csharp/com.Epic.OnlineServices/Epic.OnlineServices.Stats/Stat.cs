using System;
using Cpp2ILInjected;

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
		[Token(Token = "0x6000675")]
		[Address(RVA = "0x1B53F7C", Offset = "0x1B4FF7C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000EB")]
	[field: Token(Token = "0x40003F2")]
	[field: FieldOffset(Offset = "0x8")]
	public DateTimeOffset? StartTime
	{
		[Token(Token = "0x6000676")]
		[Address(RVA = "0x1B53F84", Offset = "0x1B4FF84", Length = "0x14")]
		get;
		[Token(Token = "0x6000677")]
		[Address(RVA = "0x1B53F98", Offset = "0x1B4FF98", Length = "0x14")]
		set;
	}

	[Token(Token = "0x170000EC")]
	[field: Token(Token = "0x40003F3")]
	[field: FieldOffset(Offset = "0x20")]
	public DateTimeOffset? EndTime
	{
		[Token(Token = "0x6000678")]
		[Address(RVA = "0x1B53FAC", Offset = "0x1B4FFAC", Length = "0x14")]
		get;
		[Token(Token = "0x6000679")]
		[Address(RVA = "0x1B53FC0", Offset = "0x1B4FFC0", Length = "0x14")]
		set;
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
