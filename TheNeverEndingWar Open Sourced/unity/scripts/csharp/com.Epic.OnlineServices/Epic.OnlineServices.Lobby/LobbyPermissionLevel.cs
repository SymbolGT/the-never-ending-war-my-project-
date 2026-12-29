using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000465")]
public enum LobbyPermissionLevel
{
	[Token(Token = "0x4000CDF")]
	Publicadvertised,
	[Token(Token = "0x4000CE0")]
	Joinviapresence,
	[Token(Token = "0x4000CE1")]
	Inviteonly
}
