using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000808")]
public struct VerifyUserAuthCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000852")]
	[field: Token(Token = "0x4001660")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600217A")]
		[Address(RVA = "0x1BC83A8", Offset = "0x1BC43A8", Length = "0x8")]
		get;
		[Token(Token = "0x600217B")]
		[Address(RVA = "0x1BC83B0", Offset = "0x1BC43B0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000853")]
	[field: Token(Token = "0x4001661")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600217C")]
		[Address(RVA = "0x1BC83B8", Offset = "0x1BC43B8", Length = "0x8")]
		get;
		[Token(Token = "0x600217D")]
		[Address(RVA = "0x1BC83C0", Offset = "0x1BC43C0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600217E")]
	[Address(RVA = "0x1BC83C8", Offset = "0x1BC43C8", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600217F")]
	[Address(RVA = "0x1BC83D0", Offset = "0x1BC43D0", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
