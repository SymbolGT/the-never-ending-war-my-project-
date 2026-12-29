using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000680")]
public struct AuthExpirationCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000699")]
	[field: Token(Token = "0x400119B")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6001B58")]
		[Address(RVA = "0x1BAEEF0", Offset = "0x1BAAEF0", Length = "0x8")]
		get;
		[Token(Token = "0x6001B59")]
		[Address(RVA = "0x1BAEEF8", Offset = "0x1BAAEF8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700069A")]
	[field: Token(Token = "0x400119C")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001B5A")]
		[Address(RVA = "0x1BAEF00", Offset = "0x1BAAF00", Length = "0x8")]
		get;
		[Token(Token = "0x6001B5B")]
		[Address(RVA = "0x1BAEF08", Offset = "0x1BAAF08", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001B5C")]
	[Address(RVA = "0x1BAEF10", Offset = "0x1BAAF10", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001B5D")]
	[Address(RVA = "0x1BAEF18", Offset = "0x1BAAF18", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
