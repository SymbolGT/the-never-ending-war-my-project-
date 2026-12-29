using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000867")]
public struct CloseConnectionOptions
{
	[Token(Token = "0x170008C7")]
	[field: Token(Token = "0x4001795")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6002303")]
		[Address(RVA = "0x1BCFE68", Offset = "0x1BCBE68", Length = "0x8")]
		get;
		[Token(Token = "0x6002304")]
		[Address(RVA = "0x1BCFE70", Offset = "0x1BCBE70", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008C8")]
	[field: Token(Token = "0x4001796")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId RemoteUserId
	{
		[Token(Token = "0x6002305")]
		[Address(RVA = "0x1BCFE78", Offset = "0x1BCBE78", Length = "0x8")]
		get;
		[Token(Token = "0x6002306")]
		[Address(RVA = "0x1BCFE80", Offset = "0x1BCBE80", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008C9")]
	[field: Token(Token = "0x4001797")]
	[field: FieldOffset(Offset = "0x10")]
	public SocketId? SocketId
	{
		[Token(Token = "0x6002307")]
		[Address(RVA = "0x1BCFE88", Offset = "0x1BCBE88", Length = "0x14")]
		get;
		[Token(Token = "0x6002308")]
		[Address(RVA = "0x1BCFE9C", Offset = "0x1BCBE9C", Length = "0x24")]
		set;
	}
}
