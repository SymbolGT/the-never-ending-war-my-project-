using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000124")]
public struct EndSessionCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700010C")]
	[field: Token(Token = "0x4000453")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60006F5")]
		[Address(RVA = "0x1B55A18", Offset = "0x1B51A18", Length = "0x8")]
		get;
		[Token(Token = "0x60006F6")]
		[Address(RVA = "0x1B55A20", Offset = "0x1B51A20", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700010D")]
	[field: Token(Token = "0x4000454")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60006F7")]
		[Address(RVA = "0x1B55A28", Offset = "0x1B51A28", Length = "0x8")]
		get;
		[Token(Token = "0x60006F8")]
		[Address(RVA = "0x1B55A30", Offset = "0x1B51A30", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60006F9")]
	[Address(RVA = "0x1B55A38", Offset = "0x1B51A38", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60006FA")]
	[Address(RVA = "0x1B55A40", Offset = "0x1B51A40", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
