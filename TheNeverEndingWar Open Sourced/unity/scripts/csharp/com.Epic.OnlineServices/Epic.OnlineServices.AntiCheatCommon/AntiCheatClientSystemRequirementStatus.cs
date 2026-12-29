using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000712")]
public enum AntiCheatClientSystemRequirementStatus
{
	[Token(Token = "0x40012E8")]
	NotMet,
	[Token(Token = "0x40012E9")]
	MetWithWarning,
	[Token(Token = "0x40012EA")]
	FullyMet
}
