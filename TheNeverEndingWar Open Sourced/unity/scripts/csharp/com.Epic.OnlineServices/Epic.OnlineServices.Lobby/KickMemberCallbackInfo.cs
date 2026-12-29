using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200041C")]
public struct KickMemberCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000433")]
	[field: Token(Token = "0x4000BD0")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600124D")]
		[Address(RVA = "0x1B86380", Offset = "0x1B82380", Length = "0x8")]
		get;
		[Token(Token = "0x600124E")]
		[Address(RVA = "0x1B86388", Offset = "0x1B82388", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000434")]
	[field: Token(Token = "0x4000BD1")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600124F")]
		[Address(RVA = "0x1B86390", Offset = "0x1B82390", Length = "0x8")]
		get;
		[Token(Token = "0x6001250")]
		[Address(RVA = "0x1B86398", Offset = "0x1B82398", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000435")]
	[field: Token(Token = "0x4000BD2")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x6001251")]
		[Address(RVA = "0x1B863A0", Offset = "0x1B823A0", Length = "0x8")]
		get;
		[Token(Token = "0x6001252")]
		[Address(RVA = "0x1B863A8", Offset = "0x1B823A8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001253")]
	[Address(RVA = "0x1B863B0", Offset = "0x1B823B0", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001254")]
	[Address(RVA = "0x1B863B8", Offset = "0x1B823B8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
