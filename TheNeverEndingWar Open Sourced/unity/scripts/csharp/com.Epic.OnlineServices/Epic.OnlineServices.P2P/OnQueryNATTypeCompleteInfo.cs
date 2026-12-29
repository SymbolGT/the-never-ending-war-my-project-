using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200088E")]
public struct OnQueryNATTypeCompleteInfo : ICallbackInfo
{
	[Token(Token = "0x170008E9")]
	[field: Token(Token = "0x40017EB")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6002383")]
		[Address(RVA = "0x1BD1A04", Offset = "0x1BCDA04", Length = "0x8")]
		get;
		[Token(Token = "0x6002384")]
		[Address(RVA = "0x1BD1A0C", Offset = "0x1BCDA0C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008EA")]
	[field: Token(Token = "0x40017EC")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6002385")]
		[Address(RVA = "0x1BD1A14", Offset = "0x1BCDA14", Length = "0x8")]
		get;
		[Token(Token = "0x6002386")]
		[Address(RVA = "0x1BD1A1C", Offset = "0x1BCDA1C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008EB")]
	[field: Token(Token = "0x40017ED")]
	[field: FieldOffset(Offset = "0x10")]
	public NATType NATType
	{
		[Token(Token = "0x6002387")]
		[Address(RVA = "0x1BD1A24", Offset = "0x1BCDA24", Length = "0x8")]
		get;
		[Token(Token = "0x6002388")]
		[Address(RVA = "0x1BD1A2C", Offset = "0x1BCDA2C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6002389")]
	[Address(RVA = "0x1BD1A34", Offset = "0x1BCDA34", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600238A")]
	[Address(RVA = "0x1BD1A3C", Offset = "0x1BCDA3C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
