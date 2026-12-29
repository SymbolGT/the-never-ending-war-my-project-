using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Flags]
[Token(Token = "0x20007D8")]
public enum LoginFlags : ulong
{
	[Token(Token = "0x40015F4")]
	None = 0uL,
	[Token(Token = "0x40015F5")]
	NoUserInterface = 1uL,
	[Token(Token = "0x40015F6")]
	NoInternalRetry = 2uL
}
