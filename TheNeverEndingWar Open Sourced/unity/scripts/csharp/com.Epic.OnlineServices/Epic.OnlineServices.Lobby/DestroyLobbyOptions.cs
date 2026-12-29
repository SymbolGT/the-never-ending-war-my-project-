using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003FE")]
public struct DestroyLobbyOptions
{
	[Token(Token = "0x17000400")]
	[field: Token(Token = "0x4000B6A")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60011C9")]
		[Address(RVA = "0x1B850E4", Offset = "0x1B810E4", Length = "0x8")]
		get;
		[Token(Token = "0x60011CA")]
		[Address(RVA = "0x1B850EC", Offset = "0x1B810EC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000401")]
	[field: Token(Token = "0x4000B6B")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x60011CB")]
		[Address(RVA = "0x1B850F4", Offset = "0x1B810F4", Length = "0x8")]
		get;
		[Token(Token = "0x60011CC")]
		[Address(RVA = "0x1B850FC", Offset = "0x1B810FC", Length = "0x8")]
		set;
	}
}
