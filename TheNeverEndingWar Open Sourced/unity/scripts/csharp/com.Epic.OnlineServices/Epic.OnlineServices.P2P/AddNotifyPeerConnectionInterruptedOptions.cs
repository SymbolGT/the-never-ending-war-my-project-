using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000861")]
public struct AddNotifyPeerConnectionInterruptedOptions
{
	[Token(Token = "0x170008C0")]
	[field: Token(Token = "0x4001784")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60022EF")]
		[Address(RVA = "0x1BCFC38", Offset = "0x1BCBC38", Length = "0x8")]
		get;
		[Token(Token = "0x60022F0")]
		[Address(RVA = "0x1BCFC40", Offset = "0x1BCBC40", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008C1")]
	[field: Token(Token = "0x4001785")]
	[field: FieldOffset(Offset = "0x8")]
	public SocketId? SocketId
	{
		[Token(Token = "0x60022F1")]
		[Address(RVA = "0x1BCFC48", Offset = "0x1BCBC48", Length = "0x18")]
		get;
		[Token(Token = "0x60022F2")]
		[Address(RVA = "0x1BCFC60", Offset = "0x1BCBC60", Length = "0x28")]
		set;
	}
}
