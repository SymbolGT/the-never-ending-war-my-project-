using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000408")]
public struct HardMuteMemberCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000409")]
	[field: Token(Token = "0x4000B81")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60011E5")]
		[Address(RVA = "0x1B855F8", Offset = "0x1B815F8", Length = "0x8")]
		get;
		[Token(Token = "0x60011E6")]
		[Address(RVA = "0x1B85600", Offset = "0x1B81600", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700040A")]
	[field: Token(Token = "0x4000B82")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60011E7")]
		[Address(RVA = "0x1B85608", Offset = "0x1B81608", Length = "0x8")]
		get;
		[Token(Token = "0x60011E8")]
		[Address(RVA = "0x1B85610", Offset = "0x1B81610", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700040B")]
	[field: Token(Token = "0x4000B83")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x60011E9")]
		[Address(RVA = "0x1B85618", Offset = "0x1B81618", Length = "0x8")]
		get;
		[Token(Token = "0x60011EA")]
		[Address(RVA = "0x1B85620", Offset = "0x1B81620", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700040C")]
	[field: Token(Token = "0x4000B84")]
	[field: FieldOffset(Offset = "0x18")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x60011EB")]
		[Address(RVA = "0x1B85628", Offset = "0x1B81628", Length = "0x8")]
		get;
		[Token(Token = "0x60011EC")]
		[Address(RVA = "0x1B85630", Offset = "0x1B81630", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60011ED")]
	[Address(RVA = "0x1B85638", Offset = "0x1B81638", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60011EE")]
	[Address(RVA = "0x1B85640", Offset = "0x1B81640", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
