using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200086B")]
public enum ConnectionClosedReason
{
	[Token(Token = "0x40017A2")]
	Unknown,
	[Token(Token = "0x40017A3")]
	ClosedByLocalUser,
	[Token(Token = "0x40017A4")]
	ClosedByPeer,
	[Token(Token = "0x40017A5")]
	TimedOut,
	[Token(Token = "0x40017A6")]
	TooManyConnections,
	[Token(Token = "0x40017A7")]
	InvalidMessage,
	[Token(Token = "0x40017A8")]
	InvalidData,
	[Token(Token = "0x40017A9")]
	ConnectionFailed,
	[Token(Token = "0x40017AA")]
	ConnectionClosed,
	[Token(Token = "0x40017AB")]
	NegotiationFailed,
	[Token(Token = "0x40017AC")]
	UnexpectedError,
	[Token(Token = "0x40017AD")]
	ConnectionIgnored
}
