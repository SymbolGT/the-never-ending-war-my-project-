using System;
using Cpp2ILInjected;

namespace Deloadify;

[Serializable]
[Token(Token = "0x2000256")]
public class Profile
{
	[Token(Token = "0x400181E")]
	[FieldOffset(Offset = "0x10")]
	public Amount[] coins;

	[Token(Token = "0x400181F")]
	[FieldOffset(Offset = "0x18")]
	public Amount[] stats;

	[Token(Token = "0x6001309")]
	[Address(RVA = "0x1A73FD8", Offset = "0x1A6FFD8", Length = "0x8")]
	public Profile()
	{
	}
}
