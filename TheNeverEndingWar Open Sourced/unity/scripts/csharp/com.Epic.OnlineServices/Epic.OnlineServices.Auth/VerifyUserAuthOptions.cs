using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x200080A")]
public struct VerifyUserAuthOptions
{
	[Token(Token = "0x17000855")]
	[field: Token(Token = "0x4001664")]
	[field: FieldOffset(Offset = "0x0")]
	public Token? AuthToken
	{
		[Token(Token = "0x6002182")]
		[Address(RVA = "0x1BC8488", Offset = "0x1BC4488", Length = "0x10")]
		get;
		[Token(Token = "0x6002183")]
		[Address(RVA = "0x1BC8498", Offset = "0x1BC4498", Length = "0x20")]
		set;
	}
}
