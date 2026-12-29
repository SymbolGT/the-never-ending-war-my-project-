using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000420")]
public struct LeaveLobbyCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700043A")]
	[field: Token(Token = "0x4000BDD")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600125F")]
		[Address(RVA = "0x1B865DC", Offset = "0x1B825DC", Length = "0x8")]
		get;
		[Token(Token = "0x6001260")]
		[Address(RVA = "0x1B865E4", Offset = "0x1B825E4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700043B")]
	[field: Token(Token = "0x4000BDE")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001261")]
		[Address(RVA = "0x1B865EC", Offset = "0x1B825EC", Length = "0x8")]
		get;
		[Token(Token = "0x6001262")]
		[Address(RVA = "0x1B865F4", Offset = "0x1B825F4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700043C")]
	[field: Token(Token = "0x4000BDF")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x6001263")]
		[Address(RVA = "0x1B865FC", Offset = "0x1B825FC", Length = "0x8")]
		get;
		[Token(Token = "0x6001264")]
		[Address(RVA = "0x1B86604", Offset = "0x1B82604", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001265")]
	[Address(RVA = "0x1B8660C", Offset = "0x1B8260C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001266")]
	[Address(RVA = "0x1B86614", Offset = "0x1B82614", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
