using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006DA")]
public struct QueryExternalAccountMappingsCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170006E4")]
	[field: Token(Token = "0x4001244")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001CA4")]
		[Address(RVA = "0x1BB6174", Offset = "0x1BB2174", Length = "0x8")]
		get;
		[Token(Token = "0x6001CA5")]
		[Address(RVA = "0x1BB617C", Offset = "0x1BB217C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006E5")]
	[field: Token(Token = "0x4001245")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001CA6")]
		[Address(RVA = "0x1BB6184", Offset = "0x1BB2184", Length = "0x8")]
		get;
		[Token(Token = "0x6001CA7")]
		[Address(RVA = "0x1BB618C", Offset = "0x1BB218C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006E6")]
	[field: Token(Token = "0x4001246")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001CA8")]
		[Address(RVA = "0x1BB6194", Offset = "0x1BB2194", Length = "0x8")]
		get;
		[Token(Token = "0x6001CA9")]
		[Address(RVA = "0x1BB619C", Offset = "0x1BB219C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001CAA")]
	[Address(RVA = "0x1BB61A4", Offset = "0x1BB21A4", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001CAB")]
	[Address(RVA = "0x1BB61AC", Offset = "0x1BB21AC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
