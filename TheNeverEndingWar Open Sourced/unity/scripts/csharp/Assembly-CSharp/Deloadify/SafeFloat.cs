using System;
using Cpp2ILInjected;

namespace Deloadify;

[Token(Token = "0x200028C")]
public struct SafeFloat(float _1) : IEquatable<SafeFloat>
{
	[Token(Token = "0x4001908")]
	[FieldOffset(Offset = "0x0")]
	private readonly SafeInt bits = default;

	[Token(Token = "0x17000282")]
	public float Value
	{
		[Token(Token = "0x60013C3")]
		[Address(RVA = "0x1A8104C", Offset = "0x1A7D04C", Length = "0x7C")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x60013C4")]
	[Address(RVA = "0x1A810C8", Offset = "0x1A7D0C8", Length = "0x24")]
	public static implicit operator float(SafeFloat _1)
	{
		return 0f;
	}

	[Token(Token = "0x60013C5")]
	[Address(RVA = "0x1A810EC", Offset = "0x1A7D0EC", Length = "0x2C")]
	public static implicit operator SafeFloat(float _1)
	{
		return default;
	}

	[Token(Token = "0x60013C6")]
	[Address(RVA = "0x1A81118", Offset = "0x1A7D118", Length = "0x3C")]
	public bool Equals(SafeFloat _1)
	{
		return false;
	}

	[Token(Token = "0x60013C7")]
	[Address(RVA = "0x1A81154", Offset = "0x1A7D154", Length = "0x74")]
	public override bool Equals(object _1)
	{
		return false;
	}

	[Token(Token = "0x60013C8")]
	[Address(RVA = "0x1A811C8", Offset = "0x1A7D1C8", Length = "0x20")]
	public override int GetHashCode()
	{
		return 0;
	}

	[Token(Token = "0x60013C9")]
	[Address(RVA = "0x1A811E8", Offset = "0x1A7D1E8", Length = "0x20")]
	public override string ToString()
	{
		return null;
	}
}
