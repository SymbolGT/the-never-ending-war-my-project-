using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007D9")]
public struct LoginOptions
{
	[Token(Token = "0x17000818")]
	[field: Token(Token = "0x40015F7")]
	[field: FieldOffset(Offset = "0x0")]
	public Credentials? Credentials
	{
		[Token(Token = "0x60020AA")]
		[Address(RVA = "0x1BC4D38", Offset = "0x1BC0D38", Length = "0x14")]
		get;
		[Token(Token = "0x60020AB")]
		[Address(RVA = "0x1BC4D4C", Offset = "0x1BC0D4C", Length = "0x24")]
		set;
	}

	[Token(Token = "0x17000819")]
	[field: Token(Token = "0x40015F8")]
	[field: FieldOffset(Offset = "0x30")]
	public AuthScopeFlags ScopeFlags
	{
		[Token(Token = "0x60020AC")]
		[Address(RVA = "0x1BC4D70", Offset = "0x1BC0D70", Length = "0x8")]
		get;
		[Token(Token = "0x60020AD")]
		[Address(RVA = "0x1BC4D78", Offset = "0x1BC0D78", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700081A")]
	[field: Token(Token = "0x40015F9")]
	[field: FieldOffset(Offset = "0x38")]
	public LoginFlags LoginFlags
	{
		[Token(Token = "0x60020AE")]
		[Address(RVA = "0x1BC4D80", Offset = "0x1BC0D80", Length = "0x8")]
		get;
		[Token(Token = "0x60020AF")]
		[Address(RVA = "0x1BC4D88", Offset = "0x1BC0D88", Length = "0x8")]
		set;
	}
}
