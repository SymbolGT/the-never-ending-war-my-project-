using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007B7")]
public struct AndroidLoginOptions
{
	[Token(Token = "0x170007F4")]
	[field: Token(Token = "0x4001581")]
	[field: FieldOffset(Offset = "0x0")]
	public AndroidCredentials? Credentials
	{
		[Token(Token = "0x6002031")]
		[Address(RVA = "0x1BC27B0", Offset = "0x1BBE7B0", Length = "0x1C")]
		get;
		[Token(Token = "0x6002032")]
		[Address(RVA = "0x1BC27CC", Offset = "0x1BBE7CC", Length = "0x2C")]
		set;
	}

	[Token(Token = "0x170007F5")]
	[field: Token(Token = "0x4001582")]
	[field: FieldOffset(Offset = "0x38")]
	public AuthScopeFlags ScopeFlags
	{
		[Token(Token = "0x6002033")]
		[Address(RVA = "0x1BC27F8", Offset = "0x1BBE7F8", Length = "0x8")]
		get;
		[Token(Token = "0x6002034")]
		[Address(RVA = "0x1BC2800", Offset = "0x1BBE800", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007F6")]
	[field: Token(Token = "0x4001583")]
	[field: FieldOffset(Offset = "0x40")]
	public LoginFlags LoginFlags
	{
		[Token(Token = "0x6002035")]
		[Address(RVA = "0x1BC2808", Offset = "0x1BBE808", Length = "0x8")]
		get;
		[Token(Token = "0x6002036")]
		[Address(RVA = "0x1BC2810", Offset = "0x1BBE810", Length = "0x8")]
		set;
	}
}
