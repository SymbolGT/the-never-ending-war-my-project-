using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000596")]
public struct RejectInviteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000586")]
	[field: Token(Token = "0x4000F0F")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60017B2")]
		[Address(RVA = "0x1BA04FC", Offset = "0x1B9C4FC", Length = "0x8")]
		get;
		[Token(Token = "0x60017B3")]
		[Address(RVA = "0x1BA0504", Offset = "0x1B9C504", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000587")]
	[field: Token(Token = "0x4000F10")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60017B4")]
		[Address(RVA = "0x1BA050C", Offset = "0x1B9C50C", Length = "0x8")]
		get;
		[Token(Token = "0x60017B5")]
		[Address(RVA = "0x1BA0514", Offset = "0x1B9C514", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000588")]
	[field: Token(Token = "0x4000F11")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60017B6")]
		[Address(RVA = "0x1BA051C", Offset = "0x1B9C51C", Length = "0x8")]
		get;
		[Token(Token = "0x60017B7")]
		[Address(RVA = "0x1BA0524", Offset = "0x1B9C524", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000589")]
	[field: Token(Token = "0x4000F12")]
	[field: FieldOffset(Offset = "0x18")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x60017B8")]
		[Address(RVA = "0x1BA052C", Offset = "0x1B9C52C", Length = "0x8")]
		get;
		[Token(Token = "0x60017B9")]
		[Address(RVA = "0x1BA0534", Offset = "0x1B9C534", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60017BA")]
	[Address(RVA = "0x1BA053C", Offset = "0x1B9C53C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60017BB")]
	[Address(RVA = "0x1BA0544", Offset = "0x1B9C544", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
