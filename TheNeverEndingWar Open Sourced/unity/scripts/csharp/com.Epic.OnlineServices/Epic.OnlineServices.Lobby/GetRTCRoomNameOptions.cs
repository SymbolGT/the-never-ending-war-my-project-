using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000406")]
public struct GetRTCRoomNameOptions
{
	[Token(Token = "0x17000407")]
	[field: Token(Token = "0x4000B7C")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x60011DF")]
		[Address(RVA = "0x1B854E8", Offset = "0x1B814E8", Length = "0x8")]
		get;
		[Token(Token = "0x60011E0")]
		[Address(RVA = "0x1B854F0", Offset = "0x1B814F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000408")]
	[field: Token(Token = "0x4000B7D")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60011E1")]
		[Address(RVA = "0x1B854F8", Offset = "0x1B814F8", Length = "0x8")]
		get;
		[Token(Token = "0x60011E2")]
		[Address(RVA = "0x1B85500", Offset = "0x1B81500", Length = "0x8")]
		set;
	}
}
