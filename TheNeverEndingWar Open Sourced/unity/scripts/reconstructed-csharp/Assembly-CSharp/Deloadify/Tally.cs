
namespace Deloadify;

[Token(Token = "0x2000290")]
internal class Tally
{
	[Token(Token = "0x400191A")]
	[FieldOffset(Offset = "0x10")]
	private float first;

	[Token(Token = "0x400191B")]
	[FieldOffset(Offset = "0x14")]
	private float last = -3.4028235E+38f;

	[Token(Token = "0x400191C")]
	[FieldOffset(Offset = "0x18")]
	private int hits;

	[Token(Token = "0x60013D7")]
	[Address(RVA = "0x1A7E064", Offset = "0x1A7A064", Length = "0x58")]
	public bool Hit(float _1, int _2, float _3, float _4)
	{
		float num = _1 - last;
		if (num < _4)
		{
			return false;
		}
		int num2 = hits;
		if (hits != 0)
		{
			float num3 = _1 - first;
			if (!(num3 > _3))
			{
				goto IL_00d5;
			}
		}
		first = _1;
		num2 = 0;
		goto IL_00d5;
		IL_00d5:
		object obj = num2 + 1;
		last = _1;
		object obj2 = obj - _2;
		bool flag = (nint)obj2 < 0;
		int num4 = obj ^ _2;
		object obj3 = obj ^ obj2;
		int num5 = num4 & obj3;
		bool flag2 = num5 < 0;
		int num6 = (((nint)obj < _2) ? (num2 + 1) : 0);
		bool result = flag == flag2;
		hits = num6;
		return result;
	}

	[Token(Token = "0x60013D8")]
	[Address(RVA = "0x1A7ED6C", Offset = "0x1A7AD6C", Length = "0x10")]
	public Tally()
	{
	}
}
