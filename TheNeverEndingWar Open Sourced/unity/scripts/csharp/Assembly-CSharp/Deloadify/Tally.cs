using Cpp2ILInjected;

namespace Deloadify;

[Token(Token = "0x2000290")]
internal class Tally
{
	[Token(Token = "0x400191A")]
	[FieldOffset(Offset = "0x10")]
	private float first;

	[Token(Token = "0x400191B")]
	[FieldOffset(Offset = "0x14")]
	private float last;

	[Token(Token = "0x400191C")]
	[FieldOffset(Offset = "0x18")]
	private int hits;

	[Token(Token = "0x60013D7")]
	[Address(RVA = "0x1A7E064", Offset = "0x1A7A064", Length = "0x58")]
	public bool Hit(float _1, int _2, float _3, float _4)
	{
		return false;
	}

	[Token(Token = "0x60013D8")]
	[Address(RVA = "0x1A7ED6C", Offset = "0x1A7AD6C", Length = "0x10")]
	public Tally()
	{
	}
}
