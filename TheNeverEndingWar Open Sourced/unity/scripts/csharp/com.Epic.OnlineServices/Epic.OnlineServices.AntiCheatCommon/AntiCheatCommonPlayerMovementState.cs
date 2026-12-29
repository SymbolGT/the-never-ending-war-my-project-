using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200071F")]
public enum AntiCheatCommonPlayerMovementState
{
	[Token(Token = "0x4001345")]
	None,
	[Token(Token = "0x4001346")]
	Crouching,
	[Token(Token = "0x4001347")]
	Prone,
	[Token(Token = "0x4001348")]
	Mounted,
	[Token(Token = "0x4001349")]
	Swimming,
	[Token(Token = "0x400134A")]
	Falling,
	[Token(Token = "0x400134B")]
	Flying,
	[Token(Token = "0x400134C")]
	OnLadder
}
