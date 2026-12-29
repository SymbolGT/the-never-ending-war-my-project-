using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000213")]
public struct AudioBeforeRenderCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170001F2")]
	[field: Token(Token = "0x400068E")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6000A6B")]
		[Address(RVA = "0x1B656D0", Offset = "0x1B616D0", Length = "0x8")]
		get;
		[Token(Token = "0x6000A6C")]
		[Address(RVA = "0x1B656D8", Offset = "0x1B616D8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001F3")]
	[field: Token(Token = "0x400068F")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A6D")]
		[Address(RVA = "0x1B656E0", Offset = "0x1B616E0", Length = "0x8")]
		get;
		[Token(Token = "0x6000A6E")]
		[Address(RVA = "0x1B656E8", Offset = "0x1B616E8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001F4")]
	[field: Token(Token = "0x4000690")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000A6F")]
		[Address(RVA = "0x1B656F0", Offset = "0x1B616F0", Length = "0x8")]
		get;
		[Token(Token = "0x6000A70")]
		[Address(RVA = "0x1B656F8", Offset = "0x1B616F8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001F5")]
	[field: Token(Token = "0x4000691")]
	[field: FieldOffset(Offset = "0x18")]
	public AudioBuffer? Buffer
	{
		[Token(Token = "0x6000A71")]
		[Address(RVA = "0x1B65700", Offset = "0x1B61700", Length = "0x14")]
		get;
		[Token(Token = "0x6000A72")]
		[Address(RVA = "0x1B65714", Offset = "0x1B61714", Length = "0x24")]
		set;
	}

	[Token(Token = "0x170001F6")]
	[field: Token(Token = "0x4000692")]
	[field: FieldOffset(Offset = "0x30")]
	public ProductUserId ParticipantId
	{
		[Token(Token = "0x6000A73")]
		[Address(RVA = "0x1B65738", Offset = "0x1B61738", Length = "0x8")]
		get;
		[Token(Token = "0x6000A74")]
		[Address(RVA = "0x1B65740", Offset = "0x1B61740", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000A75")]
	[Address(RVA = "0x1B65748", Offset = "0x1B61748", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000A76")]
	[Address(RVA = "0x1B65750", Offset = "0x1B61750", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
