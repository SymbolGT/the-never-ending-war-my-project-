using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000859")]
public struct AcceptConnectionOptions
{
	[Token(Token = "0x170008B9")]
	[field: Token(Token = "0x4001772")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60022D9")]
		[Address(RVA = "0x1BCFA04", Offset = "0x1BCBA04", Length = "0x8")]
		get;
		[Token(Token = "0x60022DA")]
		[Address(RVA = "0x1BCFA0C", Offset = "0x1BCBA0C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008BA")]
	[field: Token(Token = "0x4001773")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId RemoteUserId
	{
		[Token(Token = "0x60022DB")]
		[Address(RVA = "0x1BCFA14", Offset = "0x1BCBA14", Length = "0x8")]
		get;
		[Token(Token = "0x60022DC")]
		[Address(RVA = "0x1BCFA1C", Offset = "0x1BCBA1C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008BB")]
	[field: Token(Token = "0x4001774")]
	[field: FieldOffset(Offset = "0x10")]
	public SocketId? SocketId
	{
		[Token(Token = "0x60022DD")]
		[Address(RVA = "0x1BCFA24", Offset = "0x1BCBA24", Length = "0x14")]
		get;
		[Token(Token = "0x60022DE")]
		[Address(RVA = "0x1BCFA38", Offset = "0x1BCBA38", Length = "0x24")]
		set;
	}
}
