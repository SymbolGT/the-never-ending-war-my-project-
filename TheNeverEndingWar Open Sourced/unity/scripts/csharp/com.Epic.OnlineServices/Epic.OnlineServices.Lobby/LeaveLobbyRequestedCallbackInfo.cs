using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000424")]
public struct LeaveLobbyRequestedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000440")]
	[field: Token(Token = "0x4000BE8")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x600126F")]
		[Address(RVA = "0x1B8680C", Offset = "0x1B8280C", Length = "0x8")]
		get;
		[Token(Token = "0x6001270")]
		[Address(RVA = "0x1B86814", Offset = "0x1B82814", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000441")]
	[field: Token(Token = "0x4000BE9")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001271")]
		[Address(RVA = "0x1B8681C", Offset = "0x1B8281C", Length = "0x8")]
		get;
		[Token(Token = "0x6001272")]
		[Address(RVA = "0x1B86824", Offset = "0x1B82824", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000442")]
	[field: Token(Token = "0x4000BEA")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x6001273")]
		[Address(RVA = "0x1B8682C", Offset = "0x1B8282C", Length = "0x8")]
		get;
		[Token(Token = "0x6001274")]
		[Address(RVA = "0x1B86834", Offset = "0x1B82834", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001275")]
	[Address(RVA = "0x1B8683C", Offset = "0x1B8283C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001276")]
	[Address(RVA = "0x1B86844", Offset = "0x1B82844", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
