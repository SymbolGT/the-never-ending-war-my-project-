using System;

namespace Deloadify;

[Token(Token = "0x200028C")]
public struct SafeFloat : IEquatable<SafeFloat>
{
	[Token(Token = "0x4001908")]
	[FieldOffset(Offset = "0x0")]
	private readonly SafeInt bits;

	[Token(Token = "0x17000282")]
	public float Value
	{
		[Token(Token = "0x60013C3")]
		[Address(RVA = "0x1A8104C", Offset = "0x1A7D04C", Length = "0x7C")]
		get
		{
			SafeInt safeInt = default;
			int value = safeInt.Value;
			return value;
		}
	}

	[Token(Token = "0x60013C2")]
	[Address(RVA = "0x1A80FC4", Offset = "0x1A7CFC4", Length = "0x88")]
	public SafeFloat(float _1)
	{
		SafeInt safeInt = new SafeInt((int)_1);
		bits = (SafeInt)0;
		_ = 0;
	}

	[Token(Token = "0x60013C4")]
	[Address(RVA = "0x1A810C8", Offset = "0x1A7D0C8", Length = "0x24")]
	public static implicit operator float(SafeFloat _1)
	{
		SafeFloat safeFloat = default;
		return safeFloat.Value;
	}

	[Token(Token = "0x60013C5")]
	[Address(RVA = "0x1A810EC", Offset = "0x1A7D0EC", Length = "0x2C")]
	public static implicit operator SafeFloat(float _1)
	{
		SafeFloat safeFloat = new SafeFloat(_1);
		return (SafeFloat)0;
	}

	[Token(Token = "0x60013C6")]
	[Address(RVA = "0x1A81118", Offset = "0x1A7D118", Length = "0x3C")]
	public bool Equals(SafeFloat _1)
	{
		float value = Value;
		SafeFloat safeFloat = default;
		float value2 = safeFloat.Value;
		float num = default;
		return num.Equals(value2);
	}

	[Token(Token = "0x60013C7")]
	[Address(RVA = "0x1A81154", Offset = "0x1A7D154", Length = "0x74")]
	public override bool Equals(object _1)
	{
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD9030]
			object obj = 0;
			if (_1 == obj)
			{
				// not recovered: Unmanaged memory load: [_1 @ X1 (System.Object)+10]
				return Equals((SafeFloat)0);
			}
		}
		return false;
	}

	[Token(Token = "0x60013C8")]
	[Address(RVA = "0x1A811C8", Offset = "0x1A7D1C8", Length = "0x20")]
	public override int GetHashCode()
	{
		float value = Value;
		float num = default;
		return num.GetHashCode();
	}

	[Token(Token = "0x60013C9")]
	[Address(RVA = "0x1A811E8", Offset = "0x1A7D1E8", Length = "0x20")]
	public override string ToString()
	{
		float value = Value;
		float num = default;
		return num.ToString();
	}
}
