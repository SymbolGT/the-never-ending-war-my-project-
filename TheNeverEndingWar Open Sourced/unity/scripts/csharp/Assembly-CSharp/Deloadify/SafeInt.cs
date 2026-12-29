using System;
using Cpp2ILInjected;

namespace Deloadify;

[Token(Token = "0x200028B")]
public struct SafeInt(int _1) : IEquatable<SafeInt>
{
	[Token(Token = "0x4001905")]
	[FieldOffset(Offset = "0x0")]
	private readonly int key = 0;

	[Token(Token = "0x4001906")]
	[FieldOffset(Offset = "0x4")]
	private readonly int hidden = 0;

	[Token(Token = "0x4001907")]
	[FieldOffset(Offset = "0x8")]
	private readonly int check = 0;

	[Token(Token = "0x17000281")]
	public int Value
	{
		[Token(Token = "0x60013BB")]
		[Address(RVA = "0x1A80DC4", Offset = "0x1A7CDC4", Length = "0xC0")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x60013BC")]
	[Address(RVA = "0x1A80E84", Offset = "0x1A7CE84", Length = "0x24")]
	public static implicit operator int(SafeInt _1)
	{
		return 0;
	}

	[Token(Token = "0x60013BD")]
	[Address(RVA = "0x1A80EA8", Offset = "0x1A7CEA8", Length = "0x30")]
	public static implicit operator SafeInt(int _1)
	{
		return default;
	}

	[Token(Token = "0x60013BE")]
	[Address(RVA = "0x1A80ED8", Offset = "0x1A7CED8", Length = "0x34")]
	public bool Equals(SafeInt _1)
	{
		return false;
	}

	[Token(Token = "0x60013BF")]
	[Address(RVA = "0x1A80F0C", Offset = "0x1A7CF0C", Length = "0x94")]
	public override bool Equals(object _1)
	{
		return false;
	}

	[Token(Token = "0x60013C0")]
	[Address(RVA = "0x1A80FA0", Offset = "0x1A7CFA0", Length = "0x4")]
	public override int GetHashCode()
	{
		return 0;
	}

	[Token(Token = "0x60013C1")]
	[Address(RVA = "0x1A80FA4", Offset = "0x1A7CFA4", Length = "0x20")]
	public override string ToString()
	{
		return null;
	}
}
