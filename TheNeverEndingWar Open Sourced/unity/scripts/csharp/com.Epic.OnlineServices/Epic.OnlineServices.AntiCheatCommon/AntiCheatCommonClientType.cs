using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200071A")]
public enum AntiCheatCommonClientType
{
	[Token(Token = "0x400131C")]
	ProtectedClient,
	[Token(Token = "0x400131D")]
	UnprotectedClient,
	[Token(Token = "0x400131E")]
	AIBot
}
