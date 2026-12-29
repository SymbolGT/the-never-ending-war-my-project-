using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200046A")]
public struct LobbySearchFindCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000489")]
	[field: Token(Token = "0x4000CE8")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001392")]
		[Address(RVA = "0x1B8E2E8", Offset = "0x1B8A2E8", Length = "0x8")]
		get;
		[Token(Token = "0x6001393")]
		[Address(RVA = "0x1B8E2F0", Offset = "0x1B8A2F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700048A")]
	[field: Token(Token = "0x4000CE9")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001394")]
		[Address(RVA = "0x1B8E2F8", Offset = "0x1B8A2F8", Length = "0x8")]
		get;
		[Token(Token = "0x6001395")]
		[Address(RVA = "0x1B8E300", Offset = "0x1B8A300", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001396")]
	[Address(RVA = "0x1B8E308", Offset = "0x1B8A308", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001397")]
	[Address(RVA = "0x1B8E310", Offset = "0x1B8A310", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
