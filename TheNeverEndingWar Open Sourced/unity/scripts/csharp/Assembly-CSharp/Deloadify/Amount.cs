using System;
using Cpp2ILInjected;

namespace Deloadify;

[Serializable]
[Token(Token = "0x2000255")]
public class Amount
{
	[Token(Token = "0x400181C")]
	[FieldOffset(Offset = "0x10")]
	public string name;

	[Token(Token = "0x400181D")]
	[FieldOffset(Offset = "0x18")]
	public int value;

	[Token(Token = "0x6001308")]
	[Address(RVA = "0x1A73FD0", Offset = "0x1A6FFD0", Length = "0x8")]
	public Amount()
	{
	}
}
