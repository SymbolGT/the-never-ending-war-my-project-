using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200085F")]
public struct AddNotifyPeerConnectionEstablishedOptions
{
	[Token(Token = "0x170008BE")]
	[field: Token(Token = "0x400177F")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60022E9")]
		[Address(RVA = "0x1BCFB84", Offset = "0x1BCBB84", Length = "0x8")]
		get;
		[Token(Token = "0x60022EA")]
		[Address(RVA = "0x1BCFB8C", Offset = "0x1BCBB8C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008BF")]
	[field: Token(Token = "0x4001780")]
	[field: FieldOffset(Offset = "0x8")]
	public SocketId? SocketId
	{
		[Token(Token = "0x60022EB")]
		[Address(RVA = "0x1BCFB94", Offset = "0x1BCBB94", Length = "0x18")]
		get;
		[Token(Token = "0x60022EC")]
		[Address(RVA = "0x1BCFBAC", Offset = "0x1BCBBAC", Length = "0x28")]
		set;
	}
}
