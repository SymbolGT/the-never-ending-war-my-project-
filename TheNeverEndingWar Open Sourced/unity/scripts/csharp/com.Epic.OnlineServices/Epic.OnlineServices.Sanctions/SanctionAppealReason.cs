using Cpp2ILInjected;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001DC")]
public enum SanctionAppealReason
{
	[Token(Token = "0x40005F1")]
	Invalid,
	[Token(Token = "0x40005F2")]
	IncorrectSanction,
	[Token(Token = "0x40005F3")]
	CompromisedAccount,
	[Token(Token = "0x40005F4")]
	UnfairPunishment,
	[Token(Token = "0x40005F5")]
	AppealForForgiveness
}
