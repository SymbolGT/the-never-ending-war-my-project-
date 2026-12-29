using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200047D")]
public struct LobbyUpdateReceivedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000495")]
	[field: Token(Token = "0x4000D04")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x60013C2")]
		[Address(RVA = "0x1B8E9F4", Offset = "0x1B8A9F4", Length = "0x8")]
		get;
		[Token(Token = "0x60013C3")]
		[Address(RVA = "0x1B8E9FC", Offset = "0x1B8A9FC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000496")]
	[field: Token(Token = "0x4000D05")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x60013C4")]
		[Address(RVA = "0x1B8EA04", Offset = "0x1B8AA04", Length = "0x8")]
		get;
		[Token(Token = "0x60013C5")]
		[Address(RVA = "0x1B8EA0C", Offset = "0x1B8AA0C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60013C6")]
	[Address(RVA = "0x1B8EA14", Offset = "0x1B8AA14", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60013C7")]
	[Address(RVA = "0x1B8EA1C", Offset = "0x1B8AA1C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
