using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006DE")]
public struct QueryProductUserIdMappingsCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170006EB")]
	[field: Token(Token = "0x4001252")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001CB6")]
		[Address(RVA = "0x1BB63D8", Offset = "0x1BB23D8", Length = "0x8")]
		get;
		[Token(Token = "0x6001CB7")]
		[Address(RVA = "0x1BB63E0", Offset = "0x1BB23E0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006EC")]
	[field: Token(Token = "0x4001253")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001CB8")]
		[Address(RVA = "0x1BB63E8", Offset = "0x1BB23E8", Length = "0x8")]
		get;
		[Token(Token = "0x6001CB9")]
		[Address(RVA = "0x1BB63F0", Offset = "0x1BB23F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006ED")]
	[field: Token(Token = "0x4001254")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001CBA")]
		[Address(RVA = "0x1BB63F8", Offset = "0x1BB23F8", Length = "0x8")]
		get;
		[Token(Token = "0x6001CBB")]
		[Address(RVA = "0x1BB6400", Offset = "0x1BB2400", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001CBC")]
	[Address(RVA = "0x1BB6408", Offset = "0x1BB2408", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001CBD")]
	[Address(RVA = "0x1BB6410", Offset = "0x1BB2410", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
