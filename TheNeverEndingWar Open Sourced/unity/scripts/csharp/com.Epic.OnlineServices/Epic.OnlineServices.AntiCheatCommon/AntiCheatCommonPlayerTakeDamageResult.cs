using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000720")]
public enum AntiCheatCommonPlayerTakeDamageResult
{
	[Token(Token = "0x400134E")]
	None,
	[Token(Token = "0x400134F")]
	DownedDeprecated,
	[Token(Token = "0x4001350")]
	EliminatedDeprecated,
	[Token(Token = "0x4001351")]
	NormalToDowned,
	[Token(Token = "0x4001352")]
	NormalToEliminated,
	[Token(Token = "0x4001353")]
	DownedToEliminated
}
