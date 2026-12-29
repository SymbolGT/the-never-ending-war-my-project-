using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200018C")]
public struct SessionInviteReceivedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000169")]
	[field: Token(Token = "0x400050D")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6000867")]
		[Address(RVA = "0x1B5C07C", Offset = "0x1B5807C", Length = "0x8")]
		get;
		[Token(Token = "0x6000868")]
		[Address(RVA = "0x1B5C084", Offset = "0x1B58084", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700016A")]
	[field: Token(Token = "0x400050E")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000869")]
		[Address(RVA = "0x1B5C08C", Offset = "0x1B5808C", Length = "0x8")]
		get;
		[Token(Token = "0x600086A")]
		[Address(RVA = "0x1B5C094", Offset = "0x1B58094", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700016B")]
	[field: Token(Token = "0x400050F")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x600086B")]
		[Address(RVA = "0x1B5C09C", Offset = "0x1B5809C", Length = "0x8")]
		get;
		[Token(Token = "0x600086C")]
		[Address(RVA = "0x1B5C0A4", Offset = "0x1B580A4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700016C")]
	[field: Token(Token = "0x4000510")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String InviteId
	{
		[Token(Token = "0x600086D")]
		[Address(RVA = "0x1B5C0AC", Offset = "0x1B580AC", Length = "0x8")]
		get;
		[Token(Token = "0x600086E")]
		[Address(RVA = "0x1B5C0B4", Offset = "0x1B580B4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600086F")]
	[Address(RVA = "0x1B5C0BC", Offset = "0x1B580BC", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000870")]
	[Address(RVA = "0x1B5C0C4", Offset = "0x1B580C4", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
