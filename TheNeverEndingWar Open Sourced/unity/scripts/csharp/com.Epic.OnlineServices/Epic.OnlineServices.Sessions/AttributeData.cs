using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200010E")]
public struct AttributeData
{
	[Token(Token = "0x170000F3")]
	[field: Token(Token = "0x4000419")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x60006A7")]
		[Address(RVA = "0x1B54AD0", Offset = "0x1B50AD0", Length = "0x8")]
		get;
		[Token(Token = "0x60006A8")]
		[Address(RVA = "0x1B54AD8", Offset = "0x1B50AD8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000F4")]
	[field: Token(Token = "0x400041A")]
	[field: FieldOffset(Offset = "0x8")]
	public AttributeDataValue Value
	{
		[Token(Token = "0x60006A9")]
		[Address(RVA = "0x1B54AE0", Offset = "0x1B50AE0", Length = "0x20")]
		get;
		[Token(Token = "0x60006AA")]
		[Address(RVA = "0x1B54B00", Offset = "0x1B50B00", Length = "0x30")]
		set;
	}
}
