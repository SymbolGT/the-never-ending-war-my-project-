using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006AB")]
public struct LoginOptions
{
	[Token(Token = "0x170006CB")]
	[field: Token(Token = "0x4001221")]
	[field: FieldOffset(Offset = "0x0")]
	public Credentials? Credentials
	{
		[Token(Token = "0x6001C02")]
		[Address(RVA = "0x1BB2198", Offset = "0x1BAE198", Length = "0x14")]
		get;
		[Token(Token = "0x6001C03")]
		[Address(RVA = "0x1BB21AC", Offset = "0x1BAE1AC", Length = "0x24")]
		set;
	}

	[Token(Token = "0x170006CC")]
	[field: Token(Token = "0x4001222")]
	[field: FieldOffset(Offset = "0x18")]
	public UserLoginInfo? UserLoginInfo
	{
		[Token(Token = "0x6001C04")]
		[Address(RVA = "0x1BB21D0", Offset = "0x1BAE1D0", Length = "0x14")]
		get;
		[Token(Token = "0x6001C05")]
		[Address(RVA = "0x1BB21E4", Offset = "0x1BAE1E4", Length = "0x24")]
		set;
	}
}
