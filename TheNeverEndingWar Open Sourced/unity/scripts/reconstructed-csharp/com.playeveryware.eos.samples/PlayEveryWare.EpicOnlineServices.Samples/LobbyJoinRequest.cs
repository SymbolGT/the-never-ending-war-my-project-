using Epic.OnlineServices.Lobby;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000026")]
public class LobbyJoinRequest
{
	[Token(Token = "0x40000BB")]
	[FieldOffset(Offset = "0x10")]
	private string Id;

	[Token(Token = "0x40000BC")]
	[FieldOffset(Offset = "0x18")]
	private LobbyDetails LobbyInfo;

	[Token(Token = "0x60000F1")]
	[Address(RVA = "0x1C00BDC", Offset = "0x1BFCBDC", Length = "0x20")]
	public bool IsValid()
	{
		bool flag = string.IsNullOrEmpty(Id);
		object obj = !flag;
		return (byte)(1 & obj) != 0;
	}

	[Token(Token = "0x60000F2")]
	[Address(RVA = "0x1C00BFC", Offset = "0x1BFCBFC", Length = "0x80")]
	public void Clear()
	{
		// not recovered: Unmanaged memory load: [3CE2A98]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v41 @ X8_v5+98]
		object obj4 = 0;
		object obj5 = this + 16;
		obj5 = obj4;
		// not recovered: Method not found @1833880
		LobbyDetails lobbyDetails = new LobbyDetails();
		object obj6 = this + 24;
		obj6 = lobbyDetails;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60000F3")]
	[Address(RVA = "0x1C00C7C", Offset = "0x1BFCC7C", Length = "0x8C")]
	public LobbyJoinRequest()
	{
		// not recovered: Unmanaged memory load: [3CE2A98]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v41 @ X8_v5+98]
		object obj4 = 0;
		object obj5 = this + 16;
		obj5 = obj4;
		// not recovered: Method not found @1833880
		LobbyDetails lobbyDetails = new LobbyDetails();
		object obj6 = this + 24;
		obj6 = lobbyDetails;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
