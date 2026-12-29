using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000CF")]
public struct QueryFileCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170000B1")]
	[field: Token(Token = "0x400036C")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60005C5")]
		[Address(RVA = "0x1B518EC", Offset = "0x1B4D8EC", Length = "0x8")]
		get;
		[Token(Token = "0x60005C6")]
		[Address(RVA = "0x1B518F4", Offset = "0x1B4D8F4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000B2")]
	[field: Token(Token = "0x400036D")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60005C7")]
		[Address(RVA = "0x1B518FC", Offset = "0x1B4D8FC", Length = "0x8")]
		get;
		[Token(Token = "0x60005C8")]
		[Address(RVA = "0x1B51904", Offset = "0x1B4D904", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000B3")]
	[field: Token(Token = "0x400036E")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60005C9")]
		[Address(RVA = "0x1B5190C", Offset = "0x1B4D90C", Length = "0x8")]
		get;
		[Token(Token = "0x60005CA")]
		[Address(RVA = "0x1B51914", Offset = "0x1B4D914", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60005CB")]
	[Address(RVA = "0x1B5191C", Offset = "0x1B4D91C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60005CC")]
	[Address(RVA = "0x1B51924", Offset = "0x1B4D924", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
