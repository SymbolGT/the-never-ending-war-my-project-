using System;
using Cpp2ILInjected;

namespace Deloadify;

[Serializable]
[Token(Token = "0x2000257")]
public class Score
{
	[Token(Token = "0x4001820")]
	[FieldOffset(Offset = "0x10")]
	public string playerId;

	[Token(Token = "0x4001821")]
	[FieldOffset(Offset = "0x18")]
	public int value;

	[Token(Token = "0x600130A")]
	[Address(RVA = "0x1A73FE0", Offset = "0x1A6FFE0", Length = "0x8")]
	public Score()
	{
	}
}
