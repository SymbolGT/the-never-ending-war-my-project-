using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200087A")]
public struct OnIncomingConnectionRequestInfo : ICallbackInfo
{
	[Token(Token = "0x170008CD")]
	[field: Token(Token = "0x40017BF")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6002323")]
		[Address(RVA = "0x1BD03C8", Offset = "0x1BCC3C8", Length = "0x8")]
		get;
		[Token(Token = "0x6002324")]
		[Address(RVA = "0x1BD03D0", Offset = "0x1BCC3D0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008CE")]
	[field: Token(Token = "0x40017C0")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6002325")]
		[Address(RVA = "0x1BD03D8", Offset = "0x1BCC3D8", Length = "0x8")]
		get;
		[Token(Token = "0x6002326")]
		[Address(RVA = "0x1BD03E0", Offset = "0x1BCC3E0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008CF")]
	[field: Token(Token = "0x40017C1")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId RemoteUserId
	{
		[Token(Token = "0x6002327")]
		[Address(RVA = "0x1BD03E8", Offset = "0x1BCC3E8", Length = "0x8")]
		get;
		[Token(Token = "0x6002328")]
		[Address(RVA = "0x1BD03F0", Offset = "0x1BCC3F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008D0")]
	[field: Token(Token = "0x40017C2")]
	[field: FieldOffset(Offset = "0x18")]
	public SocketId? SocketId
	{
		[Token(Token = "0x6002329")]
		[Address(RVA = "0x1BD03F8", Offset = "0x1BCC3F8", Length = "0x18")]
		get;
		[Token(Token = "0x600232A")]
		[Address(RVA = "0x1BD0410", Offset = "0x1BCC410", Length = "0x28")]
		set;
	}

	[Token(Token = "0x600232B")]
	[Address(RVA = "0x1BD0438", Offset = "0x1BCC438", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600232C")]
	[Address(RVA = "0x1BD0440", Offset = "0x1BCC440", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
