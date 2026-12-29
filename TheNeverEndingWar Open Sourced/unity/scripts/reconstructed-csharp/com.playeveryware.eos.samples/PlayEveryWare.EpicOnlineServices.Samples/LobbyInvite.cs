using System;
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
		Lobby lobby = Lobby;
		if (Lobby != null)
		{
			bool flag = string.IsNullOrEmpty(lobby.Id);
			object obj = !flag;
			return (byte)(1 & obj) != 0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60000E7")]
	[Address(RVA = "0x1C006B0", Offset = "0x1BFC6B0", Length = "0xF0")]
	public void Clear()
	{
		Lobby.Clear();
		// not recovered: Unmanaged memory load: [3CD9D20]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE2500]
		object obj2 = 0;
		LobbyInfo.Release();
		ProductUserId productUserId = new ProductUserId();
		object obj3 = this + 32;
		obj3 = productUserId;
		// not recovered: Method not found @1833880
		EpicAccountId epicAccountId = new EpicAccountId();
		object obj4 = this + 40;
		obj4 = epicAccountId;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v85 @ X8_v3+98]
		object obj7 = 0;
		object obj8 = this + 48;
		obj8 = obj7;
		// not recovered: Method not found @1833880
		object obj9 = obj5;
		// not recovered: Unmanaged memory load: [v90 @ X8_v5+98]
		object obj10 = 0;
		object obj11 = this + 56;
		obj11 = obj10;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60000E8")]
	[Address(RVA = "0x1C007A0", Offset = "0x1BFC7A0", Length = "0xA8")]
	public LobbyInvite()
	{
		// not recovered: Unmanaged memory load: [3CE2A90]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE2A98]
		object obj2 = 0;
		Lobby lobby = new Lobby();
		object obj3 = this + 16;
		obj3 = lobby;
		// not recovered: Method not found @1833880
		LobbyDetails lobbyDetails = new LobbyDetails();
		object obj4 = this + 24;
		obj4 = lobbyDetails;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
