using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000604")]
public struct QueryOffersCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000618")]
	[field: Token(Token = "0x400108F")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001984")]
		[Address(RVA = "0x1BA7B10", Offset = "0x1BA3B10", Length = "0x8")]
		get;
		[Token(Token = "0x6001985")]
		[Address(RVA = "0x1BA7B18", Offset = "0x1BA3B18", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000619")]
	[field: Token(Token = "0x4001090")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001986")]
		[Address(RVA = "0x1BA7B20", Offset = "0x1BA3B20", Length = "0x8")]
		get;
		[Token(Token = "0x6001987")]
		[Address(RVA = "0x1BA7B28", Offset = "0x1BA3B28", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700061A")]
	[field: Token(Token = "0x4001091")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001988")]
		[Address(RVA = "0x1BA7B30", Offset = "0x1BA3B30", Length = "0x8")]
		get;
		[Token(Token = "0x6001989")]
		[Address(RVA = "0x1BA7B38", Offset = "0x1BA3B38", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600198A")]
	[Address(RVA = "0x1BA7B40", Offset = "0x1BA3B40", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600198B")]
	[Address(RVA = "0x1BA7B48", Offset = "0x1BA3B48", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
