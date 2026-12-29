using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000110")]
public struct AttributeDataValue
{
	[Token(Token = "0x400041F")]
	[FieldOffset(Offset = "0x0")]
	private long? m_AsInt64;

	[Token(Token = "0x4000420")]
	[FieldOffset(Offset = "0x10")]
	private double? m_AsDouble;

	[Token(Token = "0x4000421")]
	[FieldOffset(Offset = "0x20")]
	private bool? m_AsBool;

	[Token(Token = "0x4000422")]
	[FieldOffset(Offset = "0x28")]
	private Utf8String m_AsUtf8;

	[Token(Token = "0x4000423")]
	[FieldOffset(Offset = "0x30")]
	private AttributeType m_ValueType;

	[Token(Token = "0x170000F5")]
	public long? AsInt64
	{
		[Token(Token = "0x60006AE")]
		[Address(RVA = "0x1B54EC8", Offset = "0x1B50EC8", Length = "0x28")]
		get
		{
			return null;
		}
		[Token(Token = "0x60006AF")]
		[Address(RVA = "0x1B54EF0", Offset = "0x1B50EF0", Length = "0x10")]
		set
		{
		}
	}

	[Token(Token = "0x170000F6")]
	public double? AsDouble
	{
		[Token(Token = "0x60006B0")]
		[Address(RVA = "0x1B54F00", Offset = "0x1B50F00", Length = "0x28")]
		get
		{
			return null;
		}
		[Token(Token = "0x60006B1")]
		[Address(RVA = "0x1B54F28", Offset = "0x1B50F28", Length = "0x10")]
		set
		{
		}
	}

	[Token(Token = "0x170000F7")]
	public bool? AsBool
	{
		[Token(Token = "0x60006B2")]
		[Address(RVA = "0x1B54F38", Offset = "0x1B50F38", Length = "0x18")]
		get
		{
			return null;
		}
		[Token(Token = "0x60006B3")]
		[Address(RVA = "0x1B54F50", Offset = "0x1B50F50", Length = "0xC")]
		set
		{
		}
	}

	[Token(Token = "0x170000F8")]
	public Utf8String AsUtf8
	{
		[Token(Token = "0x60006B4")]
		[Address(RVA = "0x1B54F5C", Offset = "0x1B50F5C", Length = "0x1C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60006B5")]
		[Address(RVA = "0x1B54F78", Offset = "0x1B50F78", Length = "0x24")]
		set
		{
		}
	}

	[Token(Token = "0x170000F9")]
	public AttributeType ValueType
	{
		[Token(Token = "0x60006B6")]
		[Address(RVA = "0x1B54F9C", Offset = "0x1B50F9C", Length = "0x8")]
		get
		{
			return AttributeType.Boolean;
		}
	}

	[Token(Token = "0x60006B7")]
	[Address(RVA = "0x1B54FA4", Offset = "0x1B50FA4", Length = "0x1C")]
	public static implicit operator AttributeDataValue(long? value)
	{
		return default;
	}

	[Token(Token = "0x60006B8")]
	[Address(RVA = "0x1B54FC0", Offset = "0x1B50FC0", Length = "0x24")]
	public static implicit operator AttributeDataValue(double? value)
	{
		return default;
	}

	[Token(Token = "0x60006B9")]
	[Address(RVA = "0x1B54FE4", Offset = "0x1B50FE4", Length = "0x1C")]
	public static implicit operator AttributeDataValue(bool? value)
	{
		return default;
	}

	[Token(Token = "0x60006BA")]
	[Address(RVA = "0x1B55000", Offset = "0x1B51000", Length = "0x58")]
	public static implicit operator AttributeDataValue(Utf8String value)
	{
		return default;
	}

	[Token(Token = "0x60006BB")]
	[Address(RVA = "0x1B55058", Offset = "0x1B51058", Length = "0xB0")]
	public static implicit operator AttributeDataValue(string value)
	{
		return default;
	}
}
