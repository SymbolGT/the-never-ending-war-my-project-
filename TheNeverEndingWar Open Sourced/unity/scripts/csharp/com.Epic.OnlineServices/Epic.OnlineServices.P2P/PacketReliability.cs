using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000897")]
public enum PacketReliability
{
	[Token(Token = "0x4001809")]
	UnreliableUnordered,
	[Token(Token = "0x400180A")]
	ReliableUnordered,
	[Token(Token = "0x400180B")]
	ReliableOrdered
}
