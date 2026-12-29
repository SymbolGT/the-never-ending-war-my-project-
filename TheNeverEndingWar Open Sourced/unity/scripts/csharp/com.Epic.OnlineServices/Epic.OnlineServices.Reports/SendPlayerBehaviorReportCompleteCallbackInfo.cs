using Cpp2ILInjected;

namespace Epic.OnlineServices.Reports;

[Token(Token = "0x20001E3")]
public struct SendPlayerBehaviorReportCompleteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170001B4")]
	[field: Token(Token = "0x4000608")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60009A4")]
		[Address(RVA = "0x1B62930", Offset = "0x1B5E930", Length = "0x8")]
		get;
		[Token(Token = "0x60009A5")]
		[Address(RVA = "0x1B62938", Offset = "0x1B5E938", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001B5")]
	[field: Token(Token = "0x4000609")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60009A6")]
		[Address(RVA = "0x1B62940", Offset = "0x1B5E940", Length = "0x8")]
		get;
		[Token(Token = "0x60009A7")]
		[Address(RVA = "0x1B62948", Offset = "0x1B5E948", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60009A8")]
	[Address(RVA = "0x1B62950", Offset = "0x1B5E950", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60009A9")]
	[Address(RVA = "0x1B62958", Offset = "0x1B5E958", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
