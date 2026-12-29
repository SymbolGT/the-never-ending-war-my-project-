using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000646")]
public struct OnCustomInviteReceivedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700065B")]
	[field: Token(Token = "0x400112F")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6001A76")]
		[Address(RVA = "0x1BABDE4", Offset = "0x1BA7DE4", Length = "0x8")]
		get;
		[Token(Token = "0x6001A77")]
		[Address(RVA = "0x1BABDEC", Offset = "0x1BA7DEC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700065C")]
	[field: Token(Token = "0x4001130")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001A78")]
		[Address(RVA = "0x1BABDF4", Offset = "0x1BA7DF4", Length = "0x8")]
		get;
		[Token(Token = "0x6001A79")]
		[Address(RVA = "0x1BABDFC", Offset = "0x1BA7DFC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700065D")]
	[field: Token(Token = "0x4001131")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001A7A")]
		[Address(RVA = "0x1BABE04", Offset = "0x1BA7E04", Length = "0x8")]
		get;
		[Token(Token = "0x6001A7B")]
		[Address(RVA = "0x1BABE0C", Offset = "0x1BA7E0C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700065E")]
	[field: Token(Token = "0x4001132")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String CustomInviteId
	{
		[Token(Token = "0x6001A7C")]
		[Address(RVA = "0x1BABE14", Offset = "0x1BA7E14", Length = "0x8")]
		get;
		[Token(Token = "0x6001A7D")]
		[Address(RVA = "0x1BABE1C", Offset = "0x1BA7E1C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700065F")]
	[field: Token(Token = "0x4001133")]
	[field: FieldOffset(Offset = "0x20")]
	public Utf8String Payload
	{
		[Token(Token = "0x6001A7E")]
		[Address(RVA = "0x1BABE24", Offset = "0x1BA7E24", Length = "0x8")]
		get;
		[Token(Token = "0x6001A7F")]
		[Address(RVA = "0x1BABE2C", Offset = "0x1BA7E2C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001A80")]
	[Address(RVA = "0x1BABE34", Offset = "0x1BA7E34", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001A81")]
	[Address(RVA = "0x1BABE3C", Offset = "0x1BA7E3C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
