using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000167")]
public enum OnlineSessionState
{
	[Token(Token = "0x4000495")]
	NoSession,
	[Token(Token = "0x4000496")]
	Creating,
	[Token(Token = "0x4000497")]
	Pending,
	[Token(Token = "0x4000498")]
	Starting,
	[Token(Token = "0x4000499")]
	InProgress,
	[Token(Token = "0x400049A")]
	Ending,
	[Token(Token = "0x400049B")]
	Ended,
	[Token(Token = "0x400049C")]
	Destroying
}
