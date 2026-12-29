using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000717")]
public enum AntiCheatCommonClientInput
{
	[Token(Token = "0x4001302")]
	Unknown,
	[Token(Token = "0x4001303")]
	MouseKeyboard,
	[Token(Token = "0x4001304")]
	Gamepad,
	[Token(Token = "0x4001305")]
	TouchInput
}
