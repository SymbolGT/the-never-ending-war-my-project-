using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000449")]
public struct LobbyInviteReceivedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000469")]
	[field: Token(Token = "0x4000C97")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x600131F")]
		[Address(RVA = "0x1B8C6B0", Offset = "0x1B886B0", Length = "0x8")]
		get;
		[Token(Token = "0x6001320")]
		[Address(RVA = "0x1B8C6B8", Offset = "0x1B886B8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700046A")]
	[field: Token(Token = "0x4000C98")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String InviteId
	{
		[Token(Token = "0x6001321")]
		[Address(RVA = "0x1B8C6C0", Offset = "0x1B886C0", Length = "0x8")]
		get;
		[Token(Token = "0x6001322")]
		[Address(RVA = "0x1B8C6C8", Offset = "0x1B886C8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700046B")]
	[field: Token(Token = "0x4000C99")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001323")]
		[Address(RVA = "0x1B8C6D0", Offset = "0x1B886D0", Length = "0x8")]
		get;
		[Token(Token = "0x6001324")]
		[Address(RVA = "0x1B8C6D8", Offset = "0x1B886D8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700046C")]
	[field: Token(Token = "0x4000C9A")]
	[field: FieldOffset(Offset = "0x18")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001325")]
		[Address(RVA = "0x1B8C6E0", Offset = "0x1B886E0", Length = "0x8")]
		get;
		[Token(Token = "0x6001326")]
		[Address(RVA = "0x1B8C6E8", Offset = "0x1B886E8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001327")]
	[Address(RVA = "0x1B8C6F0", Offset = "0x1B886F0", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001328")]
	[Address(RVA = "0x1B8C6F8", Offset = "0x1B886F8", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
