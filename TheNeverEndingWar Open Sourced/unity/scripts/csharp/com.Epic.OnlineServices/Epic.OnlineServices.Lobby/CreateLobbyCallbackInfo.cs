using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003F6")]
public struct CreateLobbyCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170003E8")]
	[field: Token(Token = "0x4000B3B")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001191")]
		[Address(RVA = "0x1B84B5C", Offset = "0x1B80B5C", Length = "0x8")]
		get;
		[Token(Token = "0x6001192")]
		[Address(RVA = "0x1B84B64", Offset = "0x1B80B64", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003E9")]
	[field: Token(Token = "0x4000B3C")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001193")]
		[Address(RVA = "0x1B84B6C", Offset = "0x1B80B6C", Length = "0x8")]
		get;
		[Token(Token = "0x6001194")]
		[Address(RVA = "0x1B84B74", Offset = "0x1B80B74", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003EA")]
	[field: Token(Token = "0x4000B3D")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x6001195")]
		[Address(RVA = "0x1B84B7C", Offset = "0x1B80B7C", Length = "0x8")]
		get;
		[Token(Token = "0x6001196")]
		[Address(RVA = "0x1B84B84", Offset = "0x1B80B84", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001197")]
	[Address(RVA = "0x1B84B8C", Offset = "0x1B80B8C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001198")]
	[Address(RVA = "0x1B84B94", Offset = "0x1B80B94", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
