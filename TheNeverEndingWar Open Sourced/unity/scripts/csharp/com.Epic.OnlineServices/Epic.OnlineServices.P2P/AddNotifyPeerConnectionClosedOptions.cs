using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200085D")]
public struct AddNotifyPeerConnectionClosedOptions
{
	[Token(Token = "0x170008BC")]
	[field: Token(Token = "0x400177A")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60022E3")]
		[Address(RVA = "0x1BCFAD0", Offset = "0x1BCBAD0", Length = "0x8")]
		get;
		[Token(Token = "0x60022E4")]
		[Address(RVA = "0x1BCFAD8", Offset = "0x1BCBAD8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008BD")]
	[field: Token(Token = "0x400177B")]
	[field: FieldOffset(Offset = "0x8")]
	public SocketId? SocketId
	{
		[Token(Token = "0x60022E5")]
		[Address(RVA = "0x1BCFAE0", Offset = "0x1BCBAE0", Length = "0x18")]
		get;
		[Token(Token = "0x60022E6")]
		[Address(RVA = "0x1BCFAF8", Offset = "0x1BCBAF8", Length = "0x28")]
		set;
	}
}
