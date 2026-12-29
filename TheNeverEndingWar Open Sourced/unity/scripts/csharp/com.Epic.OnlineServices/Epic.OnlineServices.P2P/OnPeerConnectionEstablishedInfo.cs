using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000884")]
public struct OnPeerConnectionEstablishedInfo : ICallbackInfo
{
	[Token(Token = "0x170008DB")]
	[field: Token(Token = "0x40017D5")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6002353")]
		[Address(RVA = "0x1BD0E9C", Offset = "0x1BCCE9C", Length = "0x8")]
		get;
		[Token(Token = "0x6002354")]
		[Address(RVA = "0x1BD0EA4", Offset = "0x1BCCEA4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008DC")]
	[field: Token(Token = "0x40017D6")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6002355")]
		[Address(RVA = "0x1BD0EAC", Offset = "0x1BCCEAC", Length = "0x8")]
		get;
		[Token(Token = "0x6002356")]
		[Address(RVA = "0x1BD0EB4", Offset = "0x1BCCEB4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008DD")]
	[field: Token(Token = "0x40017D7")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId RemoteUserId
	{
		[Token(Token = "0x6002357")]
		[Address(RVA = "0x1BD0EBC", Offset = "0x1BCCEBC", Length = "0x8")]
		get;
		[Token(Token = "0x6002358")]
		[Address(RVA = "0x1BD0EC4", Offset = "0x1BCCEC4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008DE")]
	[field: Token(Token = "0x40017D8")]
	[field: FieldOffset(Offset = "0x18")]
	public SocketId? SocketId
	{
		[Token(Token = "0x6002359")]
		[Address(RVA = "0x1BD0ECC", Offset = "0x1BCCECC", Length = "0x18")]
		get;
		[Token(Token = "0x600235A")]
		[Address(RVA = "0x1BD0EE4", Offset = "0x1BCCEE4", Length = "0x28")]
		set;
	}

	[Token(Token = "0x170008DF")]
	[field: Token(Token = "0x40017D9")]
	[field: FieldOffset(Offset = "0x40")]
	public ConnectionEstablishedType ConnectionType
	{
		[Token(Token = "0x600235B")]
		[Address(RVA = "0x1BD0F0C", Offset = "0x1BCCF0C", Length = "0x8")]
		get;
		[Token(Token = "0x600235C")]
		[Address(RVA = "0x1BD0F14", Offset = "0x1BCCF14", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008E0")]
	[field: Token(Token = "0x40017DA")]
	[field: FieldOffset(Offset = "0x44")]
	public NetworkConnectionType NetworkType
	{
		[Token(Token = "0x600235D")]
		[Address(RVA = "0x1BD0F1C", Offset = "0x1BCCF1C", Length = "0x8")]
		get;
		[Token(Token = "0x600235E")]
		[Address(RVA = "0x1BD0F24", Offset = "0x1BCCF24", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600235F")]
	[Address(RVA = "0x1BD0F2C", Offset = "0x1BCCF2C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6002360")]
	[Address(RVA = "0x1BD0F34", Offset = "0x1BCCF34", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
