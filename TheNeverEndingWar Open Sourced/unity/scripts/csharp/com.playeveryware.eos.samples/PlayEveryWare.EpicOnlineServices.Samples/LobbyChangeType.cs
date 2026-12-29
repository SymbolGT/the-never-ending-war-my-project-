using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000020")]
public enum LobbyChangeType
{
	[Token(Token = "0x4000089")]
	Create,
	[Token(Token = "0x400008A")]
	Join,
	[Token(Token = "0x400008B")]
	Leave,
	[Token(Token = "0x400008C")]
	Kicked
}
