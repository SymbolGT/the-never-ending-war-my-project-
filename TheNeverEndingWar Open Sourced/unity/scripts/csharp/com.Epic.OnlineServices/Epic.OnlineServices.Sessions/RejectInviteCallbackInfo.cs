using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000170")]
public struct RejectInviteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000140")]
	[field: Token(Token = "0x40004B6")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60007F7")]
		[Address(RVA = "0x1B5AFF8", Offset = "0x1B56FF8", Length = "0x8")]
		get;
		[Token(Token = "0x60007F8")]
		[Address(RVA = "0x1B5B000", Offset = "0x1B57000", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000141")]
	[field: Token(Token = "0x40004B7")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60007F9")]
		[Address(RVA = "0x1B5B008", Offset = "0x1B57008", Length = "0x8")]
		get;
		[Token(Token = "0x60007FA")]
		[Address(RVA = "0x1B5B010", Offset = "0x1B57010", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60007FB")]
	[Address(RVA = "0x1B5B018", Offset = "0x1B57018", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60007FC")]
	[Address(RVA = "0x1B5B020", Offset = "0x1B57020", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
