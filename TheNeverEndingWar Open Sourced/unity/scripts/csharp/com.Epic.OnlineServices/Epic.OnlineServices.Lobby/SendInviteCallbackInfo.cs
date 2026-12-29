using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004D9")]
public struct SendInviteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170004CE")]
	[field: Token(Token = "0x4000D59")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001508")]
		[Address(RVA = "0x1B94EDC", Offset = "0x1B90EDC", Length = "0x8")]
		get;
		[Token(Token = "0x6001509")]
		[Address(RVA = "0x1B94EE4", Offset = "0x1B90EE4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004CF")]
	[field: Token(Token = "0x4000D5A")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600150A")]
		[Address(RVA = "0x1B94EEC", Offset = "0x1B90EEC", Length = "0x8")]
		get;
		[Token(Token = "0x600150B")]
		[Address(RVA = "0x1B94EF4", Offset = "0x1B90EF4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004D0")]
	[field: Token(Token = "0x4000D5B")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x600150C")]
		[Address(RVA = "0x1B94EFC", Offset = "0x1B90EFC", Length = "0x8")]
		get;
		[Token(Token = "0x600150D")]
		[Address(RVA = "0x1B94F04", Offset = "0x1B90F04", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600150E")]
	[Address(RVA = "0x1B94F0C", Offset = "0x1B90F0C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600150F")]
	[Address(RVA = "0x1B94F14", Offset = "0x1B90F14", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
