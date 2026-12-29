using System;
using Cpp2ILInjected;

namespace Deloadify;

[Serializable]
[Token(Token = "0x2000254")]
public class Reward
{
	[Token(Token = "0x4001819")]
	[FieldOffset(Offset = "0x10")]
	public string currency;

	[Token(Token = "0x400181A")]
	[FieldOffset(Offset = "0x18")]
	public int amount;

	[Token(Token = "0x400181B")]
	[FieldOffset(Offset = "0x1C")]
	public int balance;

	[Token(Token = "0x6001307")]
	[Address(RVA = "0x1A73FC8", Offset = "0x1A6FFC8", Length = "0x8")]
	public Reward()
	{
	}
}
