using Cpp2ILInjected;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000EA")]
public struct IngestStatOptions
{
	[Token(Token = "0x170000DB")]
	[field: Token(Token = "0x40003D3")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000640")]
		[Address(RVA = "0x1B5320C", Offset = "0x1B4F20C", Length = "0x8")]
		get;
		[Token(Token = "0x6000641")]
		[Address(RVA = "0x1B53214", Offset = "0x1B4F214", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000DC")]
	[field: Token(Token = "0x40003D4")]
	[field: FieldOffset(Offset = "0x8")]
	public IngestData[] Stats
	{
		[Token(Token = "0x6000642")]
		[Address(RVA = "0x1B5321C", Offset = "0x1B4F21C", Length = "0x8")]
		get;
		[Token(Token = "0x6000643")]
		[Address(RVA = "0x1B53224", Offset = "0x1B4F224", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000DD")]
	[field: Token(Token = "0x40003D5")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6000644")]
		[Address(RVA = "0x1B5322C", Offset = "0x1B4F22C", Length = "0x8")]
		get;
		[Token(Token = "0x6000645")]
		[Address(RVA = "0x1B53234", Offset = "0x1B4F234", Length = "0x8")]
		set;
	}
}
