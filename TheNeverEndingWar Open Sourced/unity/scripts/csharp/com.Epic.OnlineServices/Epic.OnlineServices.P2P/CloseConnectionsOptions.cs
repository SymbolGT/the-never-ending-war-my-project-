using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000869")]
public struct CloseConnectionsOptions
{
	[Token(Token = "0x170008CA")]
	[field: Token(Token = "0x400179C")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600230B")]
		[Address(RVA = "0x1BCFF30", Offset = "0x1BCBF30", Length = "0x8")]
		get;
		[Token(Token = "0x600230C")]
		[Address(RVA = "0x1BCFF38", Offset = "0x1BCBF38", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008CB")]
	[field: Token(Token = "0x400179D")]
	[field: FieldOffset(Offset = "0x8")]
	public SocketId? SocketId
	{
		[Token(Token = "0x600230D")]
		[Address(RVA = "0x1BCFF40", Offset = "0x1BCBF40", Length = "0x18")]
		get;
		[Token(Token = "0x600230E")]
		[Address(RVA = "0x1BCFF58", Offset = "0x1BCBF58", Length = "0x28")]
		set;
	}
}
