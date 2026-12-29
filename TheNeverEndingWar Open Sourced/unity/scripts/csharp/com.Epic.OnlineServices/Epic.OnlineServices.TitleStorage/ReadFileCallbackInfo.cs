using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000D7")]
public struct ReadFileCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170000BE")]
	[field: Token(Token = "0x4000385")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60005E7")]
		[Address(RVA = "0x1B51D6C", Offset = "0x1B4DD6C", Length = "0x8")]
		get;
		[Token(Token = "0x60005E8")]
		[Address(RVA = "0x1B51D74", Offset = "0x1B4DD74", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000BF")]
	[field: Token(Token = "0x4000386")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60005E9")]
		[Address(RVA = "0x1B51D7C", Offset = "0x1B4DD7C", Length = "0x8")]
		get;
		[Token(Token = "0x60005EA")]
		[Address(RVA = "0x1B51D84", Offset = "0x1B4DD84", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000C0")]
	[field: Token(Token = "0x4000387")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60005EB")]
		[Address(RVA = "0x1B51D8C", Offset = "0x1B4DD8C", Length = "0x8")]
		get;
		[Token(Token = "0x60005EC")]
		[Address(RVA = "0x1B51D94", Offset = "0x1B4DD94", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000C1")]
	[field: Token(Token = "0x4000388")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String Filename
	{
		[Token(Token = "0x60005ED")]
		[Address(RVA = "0x1B51D9C", Offset = "0x1B4DD9C", Length = "0x8")]
		get;
		[Token(Token = "0x60005EE")]
		[Address(RVA = "0x1B51DA4", Offset = "0x1B4DDA4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60005EF")]
	[Address(RVA = "0x1B51DAC", Offset = "0x1B4DDAC", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60005F0")]
	[Address(RVA = "0x1B51DB4", Offset = "0x1B4DDB4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
