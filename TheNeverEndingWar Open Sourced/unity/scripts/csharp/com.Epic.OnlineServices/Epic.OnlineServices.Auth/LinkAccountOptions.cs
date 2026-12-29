using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007D3")]
public struct LinkAccountOptions
{
	[Token(Token = "0x1700080D")]
	[field: Token(Token = "0x40015D5")]
	[field: FieldOffset(Offset = "0x0")]
	public LinkAccountFlags LinkAccountFlags
	{
		[Token(Token = "0x6002090")]
		[Address(RVA = "0x1BC4A00", Offset = "0x1BC0A00", Length = "0x8")]
		get;
		[Token(Token = "0x6002091")]
		[Address(RVA = "0x1BC4A08", Offset = "0x1BC0A08", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700080E")]
	[field: Token(Token = "0x40015D6")]
	[field: FieldOffset(Offset = "0x8")]
	public ContinuanceToken ContinuanceToken
	{
		[Token(Token = "0x6002092")]
		[Address(RVA = "0x1BC4A10", Offset = "0x1BC0A10", Length = "0x8")]
		get;
		[Token(Token = "0x6002093")]
		[Address(RVA = "0x1BC4A18", Offset = "0x1BC0A18", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700080F")]
	[field: Token(Token = "0x40015D7")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6002094")]
		[Address(RVA = "0x1BC4A20", Offset = "0x1BC0A20", Length = "0x8")]
		get;
		[Token(Token = "0x6002095")]
		[Address(RVA = "0x1BC4A28", Offset = "0x1BC0A28", Length = "0x8")]
		set;
	}
}
