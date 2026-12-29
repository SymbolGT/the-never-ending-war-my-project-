using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200011E")]
public struct DestroySessionCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000107")]
	[field: Token(Token = "0x4000449")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60006E5")]
		[Address(RVA = "0x1B55784", Offset = "0x1B51784", Length = "0x8")]
		get;
		[Token(Token = "0x60006E6")]
		[Address(RVA = "0x1B5578C", Offset = "0x1B5178C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000108")]
	[field: Token(Token = "0x400044A")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60006E7")]
		[Address(RVA = "0x1B55794", Offset = "0x1B51794", Length = "0x8")]
		get;
		[Token(Token = "0x60006E8")]
		[Address(RVA = "0x1B5579C", Offset = "0x1B5179C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60006E9")]
	[Address(RVA = "0x1B557A4", Offset = "0x1B517A4", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60006EA")]
	[Address(RVA = "0x1B557AC", Offset = "0x1B517AC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
