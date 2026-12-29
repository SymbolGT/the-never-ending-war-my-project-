using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200035F")]
public struct DuplicateFileCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000356")]
	[field: Token(Token = "0x40009BE")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000F70")]
		[Address(RVA = "0x1B7B134", Offset = "0x1B77134", Length = "0x8")]
		get;
		[Token(Token = "0x6000F71")]
		[Address(RVA = "0x1B7B13C", Offset = "0x1B7713C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000357")]
	[field: Token(Token = "0x40009BF")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000F72")]
		[Address(RVA = "0x1B7B144", Offset = "0x1B77144", Length = "0x8")]
		get;
		[Token(Token = "0x6000F73")]
		[Address(RVA = "0x1B7B14C", Offset = "0x1B7714C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000358")]
	[field: Token(Token = "0x40009C0")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000F74")]
		[Address(RVA = "0x1B7B154", Offset = "0x1B77154", Length = "0x8")]
		get;
		[Token(Token = "0x6000F75")]
		[Address(RVA = "0x1B7B15C", Offset = "0x1B7715C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000F76")]
	[Address(RVA = "0x1B7B164", Offset = "0x1B77164", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000F77")]
	[Address(RVA = "0x1B7B16C", Offset = "0x1B7716C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
