using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x200050C")]
public struct OnQueryLeaderboardUserScoresCompleteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000501")]
	[field: Token(Token = "0x4000DD7")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60015B9")]
		[Address(RVA = "0x1B97AA0", Offset = "0x1B93AA0", Length = "0x8")]
		get;
		[Token(Token = "0x60015BA")]
		[Address(RVA = "0x1B97AA8", Offset = "0x1B93AA8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000502")]
	[field: Token(Token = "0x4000DD8")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60015BB")]
		[Address(RVA = "0x1B97AB0", Offset = "0x1B93AB0", Length = "0x8")]
		get;
		[Token(Token = "0x60015BC")]
		[Address(RVA = "0x1B97AB8", Offset = "0x1B93AB8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60015BD")]
	[Address(RVA = "0x1B97AC0", Offset = "0x1B93AC0", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60015BE")]
	[Address(RVA = "0x1B97AC8", Offset = "0x1B93AC8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
