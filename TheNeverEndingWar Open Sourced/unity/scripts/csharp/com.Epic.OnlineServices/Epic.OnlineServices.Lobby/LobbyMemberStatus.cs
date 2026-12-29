using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200044D")]
public enum LobbyMemberStatus
{
	[Token(Token = "0x4000CAA")]
	Joined,
	[Token(Token = "0x4000CAB")]
	Left,
	[Token(Token = "0x4000CAC")]
	Disconnected,
	[Token(Token = "0x4000CAD")]
	Kicked,
	[Token(Token = "0x4000CAE")]
	Promoted,
	[Token(Token = "0x4000CAF")]
	Closed
}
