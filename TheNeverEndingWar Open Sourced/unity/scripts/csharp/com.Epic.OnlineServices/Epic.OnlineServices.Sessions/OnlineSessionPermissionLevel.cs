using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000166")]
public enum OnlineSessionPermissionLevel
{
	[Token(Token = "0x4000491")]
	PublicAdvertised,
	[Token(Token = "0x4000492")]
	JoinViaPresence,
	[Token(Token = "0x4000493")]
	InviteOnly
}
