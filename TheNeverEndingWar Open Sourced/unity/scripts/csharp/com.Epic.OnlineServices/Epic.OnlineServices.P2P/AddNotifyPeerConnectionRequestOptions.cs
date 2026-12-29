using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000863")]
public struct AddNotifyPeerConnectionRequestOptions
{
	[Token(Token = "0x170008C2")]
	[field: Token(Token = "0x4001789")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60022F5")]
		[Address(RVA = "0x1BCFCEC", Offset = "0x1BCBCEC", Length = "0x8")]
		get;
		[Token(Token = "0x60022F6")]
		[Address(RVA = "0x1BCFCF4", Offset = "0x1BCBCF4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008C3")]
	[field: Token(Token = "0x400178A")]
	[field: FieldOffset(Offset = "0x8")]
	public SocketId? SocketId
	{
		[Token(Token = "0x60022F7")]
		[Address(RVA = "0x1BCFCFC", Offset = "0x1BCBCFC", Length = "0x18")]
		get;
		[Token(Token = "0x60022F8")]
		[Address(RVA = "0x1BCFD14", Offset = "0x1BCBD14", Length = "0x28")]
		set;
	}
}
