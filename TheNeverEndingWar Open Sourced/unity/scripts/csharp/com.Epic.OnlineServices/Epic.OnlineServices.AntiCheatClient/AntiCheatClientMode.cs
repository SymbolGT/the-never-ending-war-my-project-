using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200075C")]
public enum AntiCheatClientMode
{
	[Token(Token = "0x4001449")]
	Invalid,
	[Token(Token = "0x400144A")]
	ClientServer,
	[Token(Token = "0x400144B")]
	PeerToPeer
}
