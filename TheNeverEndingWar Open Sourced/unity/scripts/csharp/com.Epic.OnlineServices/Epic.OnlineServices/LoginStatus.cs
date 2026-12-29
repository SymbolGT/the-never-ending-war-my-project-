using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000025")]
public enum LoginStatus
{
	[Token(Token = "0x4000060")]
	NotLoggedIn,
	[Token(Token = "0x4000061")]
	UsingLocalProfile,
	[Token(Token = "0x4000062")]
	LoggedIn
}
