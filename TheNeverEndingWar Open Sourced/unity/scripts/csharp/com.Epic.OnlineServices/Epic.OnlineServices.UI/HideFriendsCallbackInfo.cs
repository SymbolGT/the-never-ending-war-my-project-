using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000067")]
public struct HideFriendsCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000051")]
	[field: Token(Token = "0x400020D")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000441")]
		[Address(RVA = "0x1B4AA9C", Offset = "0x1B46A9C", Length = "0x8")]
		get;
		[Token(Token = "0x6000442")]
		[Address(RVA = "0x1B4AAA4", Offset = "0x1B46AA4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000052")]
	[field: Token(Token = "0x400020E")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000443")]
		[Address(RVA = "0x1B4AAAC", Offset = "0x1B46AAC", Length = "0x8")]
		get;
		[Token(Token = "0x6000444")]
		[Address(RVA = "0x1B4AAB4", Offset = "0x1B46AB4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000053")]
	[field: Token(Token = "0x400020F")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000445")]
		[Address(RVA = "0x1B4AABC", Offset = "0x1B46ABC", Length = "0x8")]
		get;
		[Token(Token = "0x6000446")]
		[Address(RVA = "0x1B4AAC4", Offset = "0x1B46AC4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000447")]
	[Address(RVA = "0x1B4AACC", Offset = "0x1B46ACC", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000448")]
	[Address(RVA = "0x1B4AAD4", Offset = "0x1B46AD4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
