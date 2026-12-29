using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001B3")]
public struct SessionSearchSetParameterOptions
{
	[Token(Token = "0x17000187")]
	[field: Token(Token = "0x4000551")]
	[field: FieldOffset(Offset = "0x0")]
	public AttributeData? Parameter
	{
		[Token(Token = "0x60008E4")]
		[Address(RVA = "0x1B5DF08", Offset = "0x1B59F08", Length = "0x10")]
		get;
		[Token(Token = "0x60008E5")]
		[Address(RVA = "0x1B5DF18", Offset = "0x1B59F18", Length = "0x20")]
		set;
	}

	[Token(Token = "0x17000188")]
	[field: Token(Token = "0x4000552")]
	[field: FieldOffset(Offset = "0x48")]
	public ComparisonOp ComparisonOp
	{
		[Token(Token = "0x60008E6")]
		[Address(RVA = "0x1B5DF38", Offset = "0x1B59F38", Length = "0x8")]
		get;
		[Token(Token = "0x60008E7")]
		[Address(RVA = "0x1B5DF40", Offset = "0x1B59F40", Length = "0x8")]
		set;
	}
}
