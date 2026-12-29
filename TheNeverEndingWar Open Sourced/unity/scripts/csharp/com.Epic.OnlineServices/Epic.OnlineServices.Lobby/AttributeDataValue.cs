using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003EE")]
public struct AttributeDataValue
{
	[Token(Token = "0x4000B27")]
	[FieldOffset(Offset = "0x0")]
	private long? m_AsInt64;

	[Token(Token = "0x4000B28")]
	[FieldOffset(Offset = "0x10")]
	private double? m_AsDouble;

	[Token(Token = "0x4000B29")]
	[FieldOffset(Offset = "0x20")]
	private bool? m_AsBool;

	[Token(Token = "0x4000B2A")]
	[FieldOffset(Offset = "0x28")]
	private Utf8String m_AsUtf8;

	[Token(Token = "0x4000B2B")]
	[FieldOffset(Offset = "0x30")]
	private AttributeType m_ValueType;

	[Token(Token = "0x170003DF")]
	public long? AsInt64
	{
		[Token(Token = "0x6001172")]
		[Address(RVA = "0x1B84534", Offset = "0x1B80534", Length = "0x28")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001173")]
		[Address(RVA = "0x1B8455C", Offset = "0x1B8055C", Length = "0x10")]
		set
		{
		}
	}

	[Token(Token = "0x170003E0")]
	public double? AsDouble
	{
		[Token(Token = "0x6001174")]
		[Address(RVA = "0x1B8456C", Offset = "0x1B8056C", Length = "0x28")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001175")]
		[Address(RVA = "0x1B84594", Offset = "0x1B80594", Length = "0x10")]
		set
		{
		}
	}

	[Token(Token = "0x170003E1")]
	public bool? AsBool
	{
		[Token(Token = "0x6001176")]
		[Address(RVA = "0x1B845A4", Offset = "0x1B805A4", Length = "0x18")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001177")]
		[Address(RVA = "0x1B845BC", Offset = "0x1B805BC", Length = "0xC")]
		set
		{
		}
	}

	[Token(Token = "0x170003E2")]
	public Utf8String AsUtf8
	{
		[Token(Token = "0x6001178")]
		[Address(RVA = "0x1B845C8", Offset = "0x1B805C8", Length = "0x1C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001179")]
		[Address(RVA = "0x1B845E4", Offset = "0x1B805E4", Length = "0x24")]
		set
		{
		}
	}

	[Token(Token = "0x170003E3")]
	public AttributeType ValueType
	{
		[Token(Token = "0x600117A")]
		[Address(RVA = "0x1B84608", Offset = "0x1B80608", Length = "0x8")]
		get
		{
			return AttributeType.Boolean;
		}
	}

	[Token(Token = "0x600117B")]
	[Address(RVA = "0x1B84610", Offset = "0x1B80610", Length = "0x1C")]
	public static implicit operator AttributeDataValue(long? value)
	{
		return default;
	}

	[Token(Token = "0x600117C")]
	[Address(RVA = "0x1B8462C", Offset = "0x1B8062C", Length = "0x24")]
	public static implicit operator AttributeDataValue(double? value)
	{
		return default;
	}

	[Token(Token = "0x600117D")]
	[Address(RVA = "0x1B84650", Offset = "0x1B80650", Length = "0x1C")]
	public static implicit operator AttributeDataValue(bool? value)
	{
		return default;
	}

	[Token(Token = "0x600117E")]
	[Address(RVA = "0x1B8466C", Offset = "0x1B8066C", Length = "0x58")]
	public static implicit operator AttributeDataValue(Utf8String value)
	{
		return default;
	}

	[Token(Token = "0x600117F")]
	[Address(RVA = "0x1B846C4", Offset = "0x1B806C4", Length = "0xB4")]
	public static implicit operator AttributeDataValue(string value)
	{
		return default;
	}
}
