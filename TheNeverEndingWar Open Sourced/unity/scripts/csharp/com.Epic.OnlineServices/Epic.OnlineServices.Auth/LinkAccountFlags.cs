using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Flags]
[Token(Token = "0x20007D2")]
public enum LinkAccountFlags
{
	[Token(Token = "0x40015D3")]
	NoFlags = 0,
	[Token(Token = "0x40015D4")]
	NintendoNsaId = 1
}
