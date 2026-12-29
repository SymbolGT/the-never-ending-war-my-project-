using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000523")]
public enum KWSPermissionStatus
{
	[Token(Token = "0x4000E25")]
	Granted,
	[Token(Token = "0x4000E26")]
	Rejected,
	[Token(Token = "0x4000E27")]
	Pending
}
