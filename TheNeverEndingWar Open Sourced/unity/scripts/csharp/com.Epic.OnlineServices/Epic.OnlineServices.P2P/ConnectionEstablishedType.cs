using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200086C")]
public enum ConnectionEstablishedType
{
	[Token(Token = "0x40017AF")]
	NewConnection,
	[Token(Token = "0x40017B0")]
	Reconnection
}
