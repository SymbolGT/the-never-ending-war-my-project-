using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Flags]
[Token(Token = "0x2000716")]
public enum AntiCheatCommonClientFlags
{
	[Token(Token = "0x40012FF")]
	None = 0,
	[Token(Token = "0x4001300")]
	Admin = 1
}
