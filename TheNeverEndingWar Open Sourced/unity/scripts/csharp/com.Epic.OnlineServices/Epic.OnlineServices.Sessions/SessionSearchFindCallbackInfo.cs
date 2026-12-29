using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001A6")]
public struct SessionSearchFindCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700017F")]
	[field: Token(Token = "0x4000540")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60008C2")]
		[Address(RVA = "0x1B5D964", Offset = "0x1B59964", Length = "0x8")]
		get;
		[Token(Token = "0x60008C3")]
		[Address(RVA = "0x1B5D96C", Offset = "0x1B5996C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000180")]
	[field: Token(Token = "0x4000541")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60008C4")]
		[Address(RVA = "0x1B5D974", Offset = "0x1B59974", Length = "0x8")]
		get;
		[Token(Token = "0x60008C5")]
		[Address(RVA = "0x1B5D97C", Offset = "0x1B5997C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60008C6")]
	[Address(RVA = "0x1B5D984", Offset = "0x1B59984", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60008C7")]
	[Address(RVA = "0x1B5D98C", Offset = "0x1B5998C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
