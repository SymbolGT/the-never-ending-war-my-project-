using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000691")]
public struct CreateUserCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170006A8")]
	[field: Token(Token = "0x40011DA")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001BA2")]
		[Address(RVA = "0x1BB133C", Offset = "0x1BAD33C", Length = "0x8")]
		get;
		[Token(Token = "0x6001BA3")]
		[Address(RVA = "0x1BB1344", Offset = "0x1BAD344", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006A9")]
	[field: Token(Token = "0x40011DB")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001BA4")]
		[Address(RVA = "0x1BB134C", Offset = "0x1BAD34C", Length = "0x8")]
		get;
		[Token(Token = "0x6001BA5")]
		[Address(RVA = "0x1BB1354", Offset = "0x1BAD354", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006AA")]
	[field: Token(Token = "0x40011DC")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001BA6")]
		[Address(RVA = "0x1BB135C", Offset = "0x1BAD35C", Length = "0x8")]
		get;
		[Token(Token = "0x6001BA7")]
		[Address(RVA = "0x1BB1364", Offset = "0x1BAD364", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001BA8")]
	[Address(RVA = "0x1BB136C", Offset = "0x1BAD36C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001BA9")]
	[Address(RVA = "0x1BB1374", Offset = "0x1BAD374", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
