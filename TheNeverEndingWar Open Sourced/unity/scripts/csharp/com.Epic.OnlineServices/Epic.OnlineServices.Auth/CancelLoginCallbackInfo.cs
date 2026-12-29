using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007C0")]
public struct CancelLoginCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170007F8")]
	[field: Token(Token = "0x40015A8")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6002053")]
		[Address(RVA = "0x1BC422C", Offset = "0x1BC022C", Length = "0x8")]
		get;
		[Token(Token = "0x6002054")]
		[Address(RVA = "0x1BC4234", Offset = "0x1BC0234", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007F9")]
	[field: Token(Token = "0x40015A9")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6002055")]
		[Address(RVA = "0x1BC423C", Offset = "0x1BC023C", Length = "0x8")]
		get;
		[Token(Token = "0x6002056")]
		[Address(RVA = "0x1BC4244", Offset = "0x1BC0244", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6002057")]
	[Address(RVA = "0x1BC424C", Offset = "0x1BC024C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6002058")]
	[Address(RVA = "0x1BC4254", Offset = "0x1BC0254", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
