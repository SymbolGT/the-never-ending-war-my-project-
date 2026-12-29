using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000695")]
public struct Credentials
{
	[Token(Token = "0x170006AD")]
	[field: Token(Token = "0x40011E3")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Token
	{
		[Token(Token = "0x6001BB0")]
		[Address(RVA = "0x1BB1554", Offset = "0x1BAD554", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BB1")]
		[Address(RVA = "0x1BB155C", Offset = "0x1BAD55C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006AE")]
	[field: Token(Token = "0x40011E4")]
	[field: FieldOffset(Offset = "0x8")]
	public ExternalCredentialType Type
	{
		[Token(Token = "0x6001BB2")]
		[Address(RVA = "0x1BB1564", Offset = "0x1BAD564", Length = "0x8")]
		get;
		[Token(Token = "0x6001BB3")]
		[Address(RVA = "0x1BB156C", Offset = "0x1BAD56C", Length = "0x8")]
		set;
	}
}
