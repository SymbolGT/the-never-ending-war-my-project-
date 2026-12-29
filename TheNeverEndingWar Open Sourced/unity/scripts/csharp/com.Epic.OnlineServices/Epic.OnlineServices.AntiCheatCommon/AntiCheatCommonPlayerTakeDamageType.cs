using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000722")]
public enum AntiCheatCommonPlayerTakeDamageType
{
	[Token(Token = "0x400135A")]
	None,
	[Token(Token = "0x400135B")]
	PointDamage,
	[Token(Token = "0x400135C")]
	RadialDamage,
	[Token(Token = "0x400135D")]
	DamageOverTime
}
