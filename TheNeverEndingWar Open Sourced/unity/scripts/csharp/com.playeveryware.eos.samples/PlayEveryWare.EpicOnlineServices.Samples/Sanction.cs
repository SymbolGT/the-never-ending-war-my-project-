using System;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000037")]
public struct Sanction
{
	[Token(Token = "0x4000102")]
	[FieldOffset(Offset = "0x0")]
	public string Action;

	[Token(Token = "0x4000103")]
	[FieldOffset(Offset = "0x8")]
	public DateTime TimePlaced;
}
