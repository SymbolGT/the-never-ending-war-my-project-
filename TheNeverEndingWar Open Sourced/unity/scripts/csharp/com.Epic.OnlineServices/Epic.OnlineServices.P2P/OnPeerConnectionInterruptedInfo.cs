using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000889")]
public struct OnPeerConnectionInterruptedInfo : ICallbackInfo
{
	[Token(Token = "0x170008E3")]
	[field: Token(Token = "0x40017E2")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x600236D")]
		[Address(RVA = "0x1BD1468", Offset = "0x1BCD468", Length = "0x8")]
		get;
		[Token(Token = "0x600236E")]
		[Address(RVA = "0x1BD1470", Offset = "0x1BCD470", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008E4")]
	[field: Token(Token = "0x40017E3")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600236F")]
		[Address(RVA = "0x1BD1478", Offset = "0x1BCD478", Length = "0x8")]
		get;
		[Token(Token = "0x6002370")]
		[Address(RVA = "0x1BD1480", Offset = "0x1BCD480", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008E5")]
	[field: Token(Token = "0x40017E4")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId RemoteUserId
	{
		[Token(Token = "0x6002371")]
		[Address(RVA = "0x1BD1488", Offset = "0x1BCD488", Length = "0x8")]
		get;
		[Token(Token = "0x6002372")]
		[Address(RVA = "0x1BD1490", Offset = "0x1BCD490", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008E6")]
	[field: Token(Token = "0x40017E5")]
	[field: FieldOffset(Offset = "0x18")]
	public SocketId? SocketId
	{
		[Token(Token = "0x6002373")]
		[Address(RVA = "0x1BD1498", Offset = "0x1BCD498", Length = "0x18")]
		get;
		[Token(Token = "0x6002374")]
		[Address(RVA = "0x1BD14B0", Offset = "0x1BCD4B0", Length = "0x28")]
		set;
	}

	[Token(Token = "0x6002375")]
	[Address(RVA = "0x1BD14D8", Offset = "0x1BCD4D8", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6002376")]
	[Address(RVA = "0x1BD14E0", Offset = "0x1BCD4E0", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
