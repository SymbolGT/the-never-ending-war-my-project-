using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200040E")]
public struct JoinLobbyAcceptedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000414")]
	[field: Token(Token = "0x4000B97")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6001201")]
		[Address(RVA = "0x1B859C8", Offset = "0x1B819C8", Length = "0x8")]
		get;
		[Token(Token = "0x6001202")]
		[Address(RVA = "0x1B859D0", Offset = "0x1B819D0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000415")]
	[field: Token(Token = "0x4000B98")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001203")]
		[Address(RVA = "0x1B859D8", Offset = "0x1B819D8", Length = "0x8")]
		get;
		[Token(Token = "0x6001204")]
		[Address(RVA = "0x1B859E0", Offset = "0x1B819E0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000416")]
	[field: Token(Token = "0x4000B99")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong UiEventId
	{
		[Token(Token = "0x6001205")]
		[Address(RVA = "0x1B859E8", Offset = "0x1B819E8", Length = "0x8")]
		get;
		[Token(Token = "0x6001206")]
		[Address(RVA = "0x1B859F0", Offset = "0x1B819F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001207")]
	[Address(RVA = "0x1B859F8", Offset = "0x1B819F8", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001208")]
	[Address(RVA = "0x1B85A00", Offset = "0x1B81A00", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
