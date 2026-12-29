using Cpp2ILInjected;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001DA")]
public struct QueryActivePlayerSanctionsOptions
{
	[Token(Token = "0x170001B1")]
	[field: Token(Token = "0x40005EB")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x600098B")]
		[Address(RVA = "0x1B61CC0", Offset = "0x1B5DCC0", Length = "0x8")]
		get;
		[Token(Token = "0x600098C")]
		[Address(RVA = "0x1B61CC8", Offset = "0x1B5DCC8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001B2")]
	[field: Token(Token = "0x40005EC")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600098D")]
		[Address(RVA = "0x1B61CD0", Offset = "0x1B5DCD0", Length = "0x8")]
		get;
		[Token(Token = "0x600098E")]
		[Address(RVA = "0x1B61CD8", Offset = "0x1B5DCD8", Length = "0x8")]
		set;
	}
}
