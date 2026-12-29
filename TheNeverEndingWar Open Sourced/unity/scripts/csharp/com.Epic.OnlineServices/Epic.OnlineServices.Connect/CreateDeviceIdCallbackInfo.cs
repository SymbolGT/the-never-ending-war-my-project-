using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200068D")]
public struct CreateDeviceIdCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170006A4")]
	[field: Token(Token = "0x40011D3")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001B96")]
		[Address(RVA = "0x1BB1178", Offset = "0x1BAD178", Length = "0x8")]
		get;
		[Token(Token = "0x6001B97")]
		[Address(RVA = "0x1BB1180", Offset = "0x1BAD180", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006A5")]
	[field: Token(Token = "0x40011D4")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001B98")]
		[Address(RVA = "0x1BB1188", Offset = "0x1BAD188", Length = "0x8")]
		get;
		[Token(Token = "0x6001B99")]
		[Address(RVA = "0x1BB1190", Offset = "0x1BAD190", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001B9A")]
	[Address(RVA = "0x1BB1198", Offset = "0x1BAD198", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001B9B")]
	[Address(RVA = "0x1BB11A0", Offset = "0x1BAD1A0", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
