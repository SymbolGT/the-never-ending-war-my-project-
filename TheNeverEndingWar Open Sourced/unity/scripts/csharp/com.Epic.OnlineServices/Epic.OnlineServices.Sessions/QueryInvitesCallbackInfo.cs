using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000168")]
public struct QueryInvitesCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000134")]
	[field: Token(Token = "0x400049D")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60007D7")]
		[Address(RVA = "0x1B5AB48", Offset = "0x1B56B48", Length = "0x8")]
		get;
		[Token(Token = "0x60007D8")]
		[Address(RVA = "0x1B5AB50", Offset = "0x1B56B50", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000135")]
	[field: Token(Token = "0x400049E")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60007D9")]
		[Address(RVA = "0x1B5AB58", Offset = "0x1B56B58", Length = "0x8")]
		get;
		[Token(Token = "0x60007DA")]
		[Address(RVA = "0x1B5AB60", Offset = "0x1B56B60", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000136")]
	[field: Token(Token = "0x400049F")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60007DB")]
		[Address(RVA = "0x1B5AB68", Offset = "0x1B56B68", Length = "0x8")]
		get;
		[Token(Token = "0x60007DC")]
		[Address(RVA = "0x1B5AB70", Offset = "0x1B56B70", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60007DD")]
	[Address(RVA = "0x1B5AB78", Offset = "0x1B56B78", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60007DE")]
	[Address(RVA = "0x1B5AB80", Offset = "0x1B56B80", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
