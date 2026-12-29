using System;

namespace Deloadify;

[Token(Token = "0x200028B")]
public struct SafeInt : IEquatable<SafeInt>
{
	[Token(Token = "0x4001905")]
	[FieldOffset(Offset = "0x0")]
	private readonly int key;

	[Token(Token = "0x4001906")]
	[FieldOffset(Offset = "0x4")]
	private readonly int hidden;

	[Token(Token = "0x4001907")]
	[FieldOffset(Offset = "0x8")]
	private readonly int check;

	[Token(Token = "0x17000281")]
	public int Value
	{
		[Token(Token = "0x60013BB")]
		[Address(RVA = "0x1A80DC4", Offset = "0x1A7CDC4", Length = "0xC0")]
		get
		{
			int num = key ^ hidden;
			object obj = key * 16777619;
			object obj2 = num * 486187739;
			object obj3 = obj + obj2;
			if (check != (nint)obj3)
			{
				// not recovered: Unmanaged memory load: [3CD9020]
				object _ = 0;
				Guard.Tampered((string)_);
			}
			return num;
		}
	}

	[Token(Token = "0x60013BA")]
	[Address(RVA = "0x1A80D40", Offset = "0x1A7CD40", Length = "0x84")]
	public SafeInt(int _1)
	{
		int num = SafeKey.Next();
		object obj = _1 * 486187739;
		object obj2 = num * 16777619;
		int num2 = (int)(obj + obj2);
		int num3 = num ^ _1;
		key = num;
		hidden = num3;
		check = num2;
	}

	[Token(Token = "0x60013BC")]
	[Address(RVA = "0x1A80E84", Offset = "0x1A7CE84", Length = "0x24")]
	public static implicit operator int(SafeInt _1)
	{
		SafeInt safeInt = default;
		return safeInt.Value;
	}

	[Token(Token = "0x60013BD")]
	[Address(RVA = "0x1A80EA8", Offset = "0x1A7CEA8", Length = "0x30")]
	public static implicit operator SafeInt(int _1)
	{
		SafeInt safeInt = new SafeInt(_1);
		return (SafeInt)0;
	}

	[Token(Token = "0x60013BE")]
	[Address(RVA = "0x1A80ED8", Offset = "0x1A7CED8", Length = "0x34")]
	public bool Equals(SafeInt _1)
	{
		int value = Value;
		SafeInt safeInt = default;
		int value2 = safeInt.Value;
		object obj = value - value2;
		return obj == null;
	}

	[Token(Token = "0x60013BF")]
	[Address(RVA = "0x1A80F0C", Offset = "0x1A7CF0C", Length = "0x94")]
	public override bool Equals(object _1)
	{
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD9028]
			object obj = 0;
			if (_1 == obj)
			{
				int value = Value;
				SafeInt safeInt = default;
				int value2 = safeInt.Value;
				object obj2 = value - value2;
				return obj2 == null;
			}
		}
		return false;
	}

	[Token(Token = "0x60013C0")]
	[Address(RVA = "0x1A80FA0", Offset = "0x1A7CFA0", Length = "0x4")]
	public override int GetHashCode()
	{
		return Value;
	}

	[Token(Token = "0x60013C1")]
	[Address(RVA = "0x1A80FA4", Offset = "0x1A7CFA4", Length = "0x20")]
	public override string ToString()
	{
		int value = Value;
		int num = default;
		return num.ToString();
	}
}
