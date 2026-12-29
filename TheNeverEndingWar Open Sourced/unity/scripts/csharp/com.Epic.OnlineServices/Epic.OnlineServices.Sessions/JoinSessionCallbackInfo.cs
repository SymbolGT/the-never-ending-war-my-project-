using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000130")]
public struct JoinSessionCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000119")]
	[field: Token(Token = "0x400046D")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600071B")]
		[Address(RVA = "0x1B55FBC", Offset = "0x1B51FBC", Length = "0x8")]
		get;
		[Token(Token = "0x600071C")]
		[Address(RVA = "0x1B55FC4", Offset = "0x1B51FC4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700011A")]
	[field: Token(Token = "0x400046E")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600071D")]
		[Address(RVA = "0x1B55FCC", Offset = "0x1B51FCC", Length = "0x8")]
		get;
		[Token(Token = "0x600071E")]
		[Address(RVA = "0x1B55FD4", Offset = "0x1B51FD4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600071F")]
	[Address(RVA = "0x1B55FDC", Offset = "0x1B51FDC", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000720")]
	[Address(RVA = "0x1B55FE4", Offset = "0x1B51FE4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
