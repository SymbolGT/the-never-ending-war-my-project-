using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000414")]
public struct JoinLobbyCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000422")]
	[field: Token(Token = "0x4000BB0")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001223")]
		[Address(RVA = "0x1B85DE0", Offset = "0x1B81DE0", Length = "0x8")]
		get;
		[Token(Token = "0x6001224")]
		[Address(RVA = "0x1B85DE8", Offset = "0x1B81DE8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000423")]
	[field: Token(Token = "0x4000BB1")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001225")]
		[Address(RVA = "0x1B85DF0", Offset = "0x1B81DF0", Length = "0x8")]
		get;
		[Token(Token = "0x6001226")]
		[Address(RVA = "0x1B85DF8", Offset = "0x1B81DF8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000424")]
	[field: Token(Token = "0x4000BB2")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x6001227")]
		[Address(RVA = "0x1B85E00", Offset = "0x1B81E00", Length = "0x8")]
		get;
		[Token(Token = "0x6001228")]
		[Address(RVA = "0x1B85E08", Offset = "0x1B81E08", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001229")]
	[Address(RVA = "0x1B85E10", Offset = "0x1B81E10", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600122A")]
	[Address(RVA = "0x1B85E18", Offset = "0x1B81E18", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
