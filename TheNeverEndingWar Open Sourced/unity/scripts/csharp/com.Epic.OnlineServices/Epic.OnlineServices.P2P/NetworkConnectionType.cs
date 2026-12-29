using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000876")]
public enum NetworkConnectionType
{
	[Token(Token = "0x40017BB")]
	NoConnection,
	[Token(Token = "0x40017BC")]
	DirectConnection,
	[Token(Token = "0x40017BD")]
	RelayedConnection
}
