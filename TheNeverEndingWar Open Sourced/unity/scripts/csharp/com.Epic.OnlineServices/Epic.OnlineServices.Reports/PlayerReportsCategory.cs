using Cpp2ILInjected;

namespace Epic.OnlineServices.Reports;

[Token(Token = "0x20001E1")]
public enum PlayerReportsCategory
{
	[Token(Token = "0x40005FD")]
	Invalid,
	[Token(Token = "0x40005FE")]
	Cheating,
	[Token(Token = "0x40005FF")]
	Exploiting,
	[Token(Token = "0x4000600")]
	OffensiveProfile,
	[Token(Token = "0x4000601")]
	VerbalAbuse,
	[Token(Token = "0x4000602")]
	Scamming,
	[Token(Token = "0x4000603")]
	Spamming,
	[Token(Token = "0x4000604")]
	Other
}
