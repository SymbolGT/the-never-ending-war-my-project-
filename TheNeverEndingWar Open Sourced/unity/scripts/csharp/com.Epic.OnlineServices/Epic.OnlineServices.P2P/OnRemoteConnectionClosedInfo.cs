using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000893")]
public struct OnRemoteConnectionClosedInfo : ICallbackInfo
{
	[Token(Token = "0x170008EE")]
	[field: Token(Token = "0x40017F2")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6002397")]
		[Address(RVA = "0x1BD1ED4", Offset = "0x1BCDED4", Length = "0x8")]
		get;
		[Token(Token = "0x6002398")]
		[Address(RVA = "0x1BD1EDC", Offset = "0x1BCDEDC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008EF")]
	[field: Token(Token = "0x40017F3")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6002399")]
		[Address(RVA = "0x1BD1EE4", Offset = "0x1BCDEE4", Length = "0x8")]
		get;
		[Token(Token = "0x600239A")]
		[Address(RVA = "0x1BD1EEC", Offset = "0x1BCDEEC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008F0")]
	[field: Token(Token = "0x40017F4")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId RemoteUserId
	{
		[Token(Token = "0x600239B")]
		[Address(RVA = "0x1BD1EF4", Offset = "0x1BCDEF4", Length = "0x8")]
		get;
		[Token(Token = "0x600239C")]
		[Address(RVA = "0x1BD1EFC", Offset = "0x1BCDEFC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008F1")]
	[field: Token(Token = "0x40017F5")]
	[field: FieldOffset(Offset = "0x18")]
	public SocketId? SocketId
	{
		[Token(Token = "0x600239D")]
		[Address(RVA = "0x1BD1F04", Offset = "0x1BCDF04", Length = "0x18")]
		get;
		[Token(Token = "0x600239E")]
		[Address(RVA = "0x1BD1F1C", Offset = "0x1BCDF1C", Length = "0x28")]
		set;
	}

	[Token(Token = "0x170008F2")]
	[field: Token(Token = "0x40017F6")]
	[field: FieldOffset(Offset = "0x40")]
	public ConnectionClosedReason Reason
	{
		[Token(Token = "0x600239F")]
		[Address(RVA = "0x1BD1F44", Offset = "0x1BCDF44", Length = "0x8")]
		get;
		[Token(Token = "0x60023A0")]
		[Address(RVA = "0x1BD1F4C", Offset = "0x1BCDF4C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60023A1")]
	[Address(RVA = "0x1BD1F54", Offset = "0x1BCDF54", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60023A2")]
	[Address(RVA = "0x1BD1F5C", Offset = "0x1BCDF5C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
