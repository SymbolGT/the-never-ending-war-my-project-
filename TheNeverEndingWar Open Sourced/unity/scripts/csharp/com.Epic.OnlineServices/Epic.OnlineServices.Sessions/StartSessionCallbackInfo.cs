using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001BA")]
public struct StartSessionCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700018B")]
	[field: Token(Token = "0x40005A1")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000916")]
		[Address(RVA = "0x1B607F8", Offset = "0x1B5C7F8", Length = "0x8")]
		get;
		[Token(Token = "0x6000917")]
		[Address(RVA = "0x1B60800", Offset = "0x1B5C800", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700018C")]
	[field: Token(Token = "0x40005A2")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000918")]
		[Address(RVA = "0x1B60808", Offset = "0x1B5C808", Length = "0x8")]
		get;
		[Token(Token = "0x6000919")]
		[Address(RVA = "0x1B60810", Offset = "0x1B5C810", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600091A")]
	[Address(RVA = "0x1B60818", Offset = "0x1B5C818", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600091B")]
	[Address(RVA = "0x1B60820", Offset = "0x1B5C820", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
