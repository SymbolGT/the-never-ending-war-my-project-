using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000592")]
public struct QueryFriendsCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000581")]
	[field: Token(Token = "0x4000F06")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60017A4")]
		[Address(RVA = "0x1BA0360", Offset = "0x1B9C360", Length = "0x8")]
		get;
		[Token(Token = "0x60017A5")]
		[Address(RVA = "0x1BA0368", Offset = "0x1B9C368", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000582")]
	[field: Token(Token = "0x4000F07")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60017A6")]
		[Address(RVA = "0x1BA0370", Offset = "0x1B9C370", Length = "0x8")]
		get;
		[Token(Token = "0x60017A7")]
		[Address(RVA = "0x1BA0378", Offset = "0x1B9C378", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000583")]
	[field: Token(Token = "0x4000F08")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60017A8")]
		[Address(RVA = "0x1BA0380", Offset = "0x1B9C380", Length = "0x8")]
		get;
		[Token(Token = "0x60017A9")]
		[Address(RVA = "0x1BA0388", Offset = "0x1B9C388", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60017AA")]
	[Address(RVA = "0x1BA0390", Offset = "0x1B9C390", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60017AB")]
	[Address(RVA = "0x1BA0398", Offset = "0x1B9C398", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
