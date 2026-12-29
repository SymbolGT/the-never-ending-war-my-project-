using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001C2")]
public struct UpdateSessionCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000195")]
	[field: Token(Token = "0x40005B5")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000932")]
		[Address(RVA = "0x1B60AFC", Offset = "0x1B5CAFC", Length = "0x8")]
		get;
		[Token(Token = "0x6000933")]
		[Address(RVA = "0x1B60B04", Offset = "0x1B5CB04", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000196")]
	[field: Token(Token = "0x40005B6")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000934")]
		[Address(RVA = "0x1B60B0C", Offset = "0x1B5CB0C", Length = "0x8")]
		get;
		[Token(Token = "0x6000935")]
		[Address(RVA = "0x1B60B14", Offset = "0x1B5CB14", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000197")]
	[field: Token(Token = "0x40005B7")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String SessionName
	{
		[Token(Token = "0x6000936")]
		[Address(RVA = "0x1B60B1C", Offset = "0x1B5CB1C", Length = "0x8")]
		get;
		[Token(Token = "0x6000937")]
		[Address(RVA = "0x1B60B24", Offset = "0x1B5CB24", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000198")]
	[field: Token(Token = "0x40005B8")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String SessionId
	{
		[Token(Token = "0x6000938")]
		[Address(RVA = "0x1B60B2C", Offset = "0x1B5CB2C", Length = "0x8")]
		get;
		[Token(Token = "0x6000939")]
		[Address(RVA = "0x1B60B34", Offset = "0x1B5CB34", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600093A")]
	[Address(RVA = "0x1B60B3C", Offset = "0x1B5CB3C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600093B")]
	[Address(RVA = "0x1B60B44", Offset = "0x1B5CB44", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
