using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000447")]
public struct LobbyInviteAcceptedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000463")]
	[field: Token(Token = "0x4000C8D")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6001311")]
		[Address(RVA = "0x1B8C514", Offset = "0x1B88514", Length = "0x8")]
		get;
		[Token(Token = "0x6001312")]
		[Address(RVA = "0x1B8C51C", Offset = "0x1B8851C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000464")]
	[field: Token(Token = "0x4000C8E")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String InviteId
	{
		[Token(Token = "0x6001313")]
		[Address(RVA = "0x1B8C524", Offset = "0x1B88524", Length = "0x8")]
		get;
		[Token(Token = "0x6001314")]
		[Address(RVA = "0x1B8C52C", Offset = "0x1B8852C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000465")]
	[field: Token(Token = "0x4000C8F")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001315")]
		[Address(RVA = "0x1B8C534", Offset = "0x1B88534", Length = "0x8")]
		get;
		[Token(Token = "0x6001316")]
		[Address(RVA = "0x1B8C53C", Offset = "0x1B8853C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000466")]
	[field: Token(Token = "0x4000C90")]
	[field: FieldOffset(Offset = "0x18")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001317")]
		[Address(RVA = "0x1B8C544", Offset = "0x1B88544", Length = "0x8")]
		get;
		[Token(Token = "0x6001318")]
		[Address(RVA = "0x1B8C54C", Offset = "0x1B8854C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000467")]
	[field: Token(Token = "0x4000C91")]
	[field: FieldOffset(Offset = "0x20")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x6001319")]
		[Address(RVA = "0x1B8C554", Offset = "0x1B88554", Length = "0x8")]
		get;
		[Token(Token = "0x600131A")]
		[Address(RVA = "0x1B8C55C", Offset = "0x1B8855C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600131B")]
	[Address(RVA = "0x1B8C564", Offset = "0x1B88564", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600131C")]
	[Address(RVA = "0x1B8C56C", Offset = "0x1B8856C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
