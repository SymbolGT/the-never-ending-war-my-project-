using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000502")]
public struct OnQueryLeaderboardDefinitionsCompleteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170004F8")]
	[field: Token(Token = "0x4000DCB")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001593")]
		[Address(RVA = "0x1B97100", Offset = "0x1B93100", Length = "0x8")]
		get;
		[Token(Token = "0x6001594")]
		[Address(RVA = "0x1B97108", Offset = "0x1B93108", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004F9")]
	[field: Token(Token = "0x4000DCC")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001595")]
		[Address(RVA = "0x1B97110", Offset = "0x1B93110", Length = "0x8")]
		get;
		[Token(Token = "0x6001596")]
		[Address(RVA = "0x1B97118", Offset = "0x1B93118", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001597")]
	[Address(RVA = "0x1B97120", Offset = "0x1B93120", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001598")]
	[Address(RVA = "0x1B97128", Offset = "0x1B93128", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
