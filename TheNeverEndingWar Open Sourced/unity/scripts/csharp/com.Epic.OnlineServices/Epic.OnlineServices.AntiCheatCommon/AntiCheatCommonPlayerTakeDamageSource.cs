using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000721")]
public enum AntiCheatCommonPlayerTakeDamageSource
{
	[Token(Token = "0x4001355")]
	None,
	[Token(Token = "0x4001356")]
	Player,
	[Token(Token = "0x4001357")]
	NonPlayerCharacter,
	[Token(Token = "0x4001358")]
	World
}
