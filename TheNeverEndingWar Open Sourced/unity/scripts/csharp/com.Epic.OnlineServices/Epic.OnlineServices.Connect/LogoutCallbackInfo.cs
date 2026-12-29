using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006AF")]
public struct LogoutCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170006D2")]
	[field: Token(Token = "0x400122E")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001C14")]
		[Address(RVA = "0x1BB248C", Offset = "0x1BAE48C", Length = "0x8")]
		get;
		[Token(Token = "0x6001C15")]
		[Address(RVA = "0x1BB2494", Offset = "0x1BAE494", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006D3")]
	[field: Token(Token = "0x400122F")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001C16")]
		[Address(RVA = "0x1BB249C", Offset = "0x1BAE49C", Length = "0x8")]
		get;
		[Token(Token = "0x6001C17")]
		[Address(RVA = "0x1BB24A4", Offset = "0x1BAE4A4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006D4")]
	[field: Token(Token = "0x4001230")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001C18")]
		[Address(RVA = "0x1BB24AC", Offset = "0x1BAE4AC", Length = "0x8")]
		get;
		[Token(Token = "0x6001C19")]
		[Address(RVA = "0x1BB24B4", Offset = "0x1BAE4B4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001C1A")]
	[Address(RVA = "0x1BB24BC", Offset = "0x1BAE4BC", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001C1B")]
	[Address(RVA = "0x1BB24C4", Offset = "0x1BAE4C4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
