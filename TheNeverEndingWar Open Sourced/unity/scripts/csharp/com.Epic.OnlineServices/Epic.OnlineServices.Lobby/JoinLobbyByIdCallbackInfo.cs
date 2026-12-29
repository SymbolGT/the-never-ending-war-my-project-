using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000410")]
public struct JoinLobbyByIdCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000418")]
	[field: Token(Token = "0x4000B9D")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600120B")]
		[Address(RVA = "0x1B85AE4", Offset = "0x1B81AE4", Length = "0x8")]
		get;
		[Token(Token = "0x600120C")]
		[Address(RVA = "0x1B85AEC", Offset = "0x1B81AEC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000419")]
	[field: Token(Token = "0x4000B9E")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600120D")]
		[Address(RVA = "0x1B85AF4", Offset = "0x1B81AF4", Length = "0x8")]
		get;
		[Token(Token = "0x600120E")]
		[Address(RVA = "0x1B85AFC", Offset = "0x1B81AFC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700041A")]
	[field: Token(Token = "0x4000B9F")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x600120F")]
		[Address(RVA = "0x1B85B04", Offset = "0x1B81B04", Length = "0x8")]
		get;
		[Token(Token = "0x6001210")]
		[Address(RVA = "0x1B85B0C", Offset = "0x1B81B0C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001211")]
	[Address(RVA = "0x1B85B14", Offset = "0x1B81B14", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001212")]
	[Address(RVA = "0x1B85B1C", Offset = "0x1B81B1C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
