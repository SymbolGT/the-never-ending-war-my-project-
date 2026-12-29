using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200089A")]
public enum RelayControl
{
	[Token(Token = "0x400180E")]
	NoRelays,
	[Token(Token = "0x400180F")]
	AllowRelays,
	[Token(Token = "0x4001810")]
	ForceRelays
}
