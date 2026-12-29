using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000D1")]
public struct QueryFileListCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170000B5")]
	[field: Token(Token = "0x4000372")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60005CF")]
		[Address(RVA = "0x1B51A1C", Offset = "0x1B4DA1C", Length = "0x8")]
		get;
		[Token(Token = "0x60005D0")]
		[Address(RVA = "0x1B51A24", Offset = "0x1B4DA24", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000B6")]
	[field: Token(Token = "0x4000373")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60005D1")]
		[Address(RVA = "0x1B51A2C", Offset = "0x1B4DA2C", Length = "0x8")]
		get;
		[Token(Token = "0x60005D2")]
		[Address(RVA = "0x1B51A34", Offset = "0x1B4DA34", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000B7")]
	[field: Token(Token = "0x4000374")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60005D3")]
		[Address(RVA = "0x1B51A3C", Offset = "0x1B4DA3C", Length = "0x8")]
		get;
		[Token(Token = "0x60005D4")]
		[Address(RVA = "0x1B51A44", Offset = "0x1B4DA44", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000B8")]
	[field: Token(Token = "0x4000375")]
	[field: FieldOffset(Offset = "0x18")]
	public uint FileCount
	{
		[Token(Token = "0x60005D5")]
		[Address(RVA = "0x1B51A4C", Offset = "0x1B4DA4C", Length = "0x8")]
		get;
		[Token(Token = "0x60005D6")]
		[Address(RVA = "0x1B51A54", Offset = "0x1B4DA54", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60005D7")]
	[Address(RVA = "0x1B51A5C", Offset = "0x1B4DA5C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60005D8")]
	[Address(RVA = "0x1B51A64", Offset = "0x1B4DA64", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
