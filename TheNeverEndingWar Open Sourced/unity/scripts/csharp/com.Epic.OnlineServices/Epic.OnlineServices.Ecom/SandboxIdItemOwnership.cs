using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000619")]
public struct SandboxIdItemOwnership
{
	[Token(Token = "0x1700063E")]
	[field: Token(Token = "0x40010E0")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SandboxId
	{
		[Token(Token = "0x60019E4")]
		[Address(RVA = "0x1BA84F4", Offset = "0x1BA44F4", Length = "0x8")]
		get;
		[Token(Token = "0x60019E5")]
		[Address(RVA = "0x1BA84FC", Offset = "0x1BA44FC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700063F")]
	[field: Token(Token = "0x40010E1")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String[] OwnedCatalogItemIds
	{
		[Token(Token = "0x60019E6")]
		[Address(RVA = "0x1BA8504", Offset = "0x1BA4504", Length = "0x8")]
		get;
		[Token(Token = "0x60019E7")]
		[Address(RVA = "0x1BA850C", Offset = "0x1BA450C", Length = "0x8")]
		set;
	}
}
