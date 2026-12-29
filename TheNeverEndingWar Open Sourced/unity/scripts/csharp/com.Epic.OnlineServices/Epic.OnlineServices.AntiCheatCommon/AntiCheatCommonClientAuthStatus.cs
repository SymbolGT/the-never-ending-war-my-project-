using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000715")]
public enum AntiCheatCommonClientAuthStatus
{
	[Token(Token = "0x40012FB")]
	Invalid,
	[Token(Token = "0x40012FC")]
	LocalAuthComplete,
	[Token(Token = "0x40012FD")]
	RemoteAuthComplete
}
