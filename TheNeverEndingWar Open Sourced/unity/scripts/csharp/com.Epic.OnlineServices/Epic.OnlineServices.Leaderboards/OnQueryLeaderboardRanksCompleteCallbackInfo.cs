using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000507")]
public struct OnQueryLeaderboardRanksCompleteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170004FC")]
	[field: Token(Token = "0x4000DD0")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60015A5")]
		[Address(RVA = "0x1B975B4", Offset = "0x1B935B4", Length = "0x8")]
		get;
		[Token(Token = "0x60015A6")]
		[Address(RVA = "0x1B975BC", Offset = "0x1B935BC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004FD")]
	[field: Token(Token = "0x4000DD1")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60015A7")]
		[Address(RVA = "0x1B975C4", Offset = "0x1B935C4", Length = "0x8")]
		get;
		[Token(Token = "0x60015A8")]
		[Address(RVA = "0x1B975CC", Offset = "0x1B935CC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004FE")]
	[field: Token(Token = "0x4000DD2")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LeaderboardId
	{
		[Token(Token = "0x60015A9")]
		[Address(RVA = "0x1B975D4", Offset = "0x1B935D4", Length = "0x8")]
		get;
		[Token(Token = "0x60015AA")]
		[Address(RVA = "0x1B975DC", Offset = "0x1B935DC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60015AB")]
	[Address(RVA = "0x1B975E4", Offset = "0x1B935E4", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60015AC")]
	[Address(RVA = "0x1B975EC", Offset = "0x1B935EC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
