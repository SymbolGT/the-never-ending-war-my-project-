using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000022")]
public class LobbyInvite
{
	[Token(Token = "0x40000A3")]
	[FieldOffset(Offset = "0x10")]
	public Lobby Lobby;

	[Token(Token = "0x40000A4")]
	[FieldOffset(Offset = "0x18")]
	public LobbyDetails LobbyInfo;

	[Token(Token = "0x40000A5")]
	[FieldOffset(Offset = "0x20")]
	public ProductUserId FriendId;

	[Token(Token = "0x40000A6")]
	[FieldOffset(Offset = "0x28")]
	public EpicAccountId FriendEpicId;

	[Token(Token = "0x40000A7")]
	[FieldOffset(Offset = "0x30")]
	public string FriendDisplayName;

	[Token(Token = "0x40000A8")]
	[FieldOffset(Offset = "0x38")]
	public string InviteId;

	[Token(Token = "0x60000E6")]
	[Address(RVA = "0x1C00684", Offset = "0x1BFC684", Length = "0x2C")]
	public bool IsValid()
	{
		return false;
	}

	[Token(Token = "0x60000E7")]
	[Address(RVA = "0x1C006B0", Offset = "0x1BFC6B0", Length = "0xF0")]
	public void Clear()
	{
	}

	[Token(Token = "0x60000E8")]
	[Address(RVA = "0x1C007A0", Offset = "0x1BFC7A0", Length = "0xA8")]
	public LobbyInvite()
	{
	}
}
