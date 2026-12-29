using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000792")]
public struct SetPersistentSettingOptionsValue
{
	[Token(Token = "0x40014C2")]
	[FieldOffset(Offset = "0x0")]
	private bool? m_AsBool;

	[Token(Token = "0x40014C3")]
	[FieldOffset(Offset = "0x8")]
	private long? m_AsInt64;

	[Token(Token = "0x40014C4")]
	[FieldOffset(Offset = "0x18")]
	private Utf8String m_AsUtf8;

	[Token(Token = "0x40014C5")]
	[FieldOffset(Offset = "0x20")]
	private AttributeType m_ValueType;

	[Token(Token = "0x170007B4")]
	public bool? AsBool
	{
		[Token(Token = "0x6001F55")]
		[Address(RVA = "0x1BBF5BC", Offset = "0x1BBB5BC", Length = "0x18")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001F56")]
		[Address(RVA = "0x1BBF5D4", Offset = "0x1BBB5D4", Length = "0xC")]
		set
		{
		}
	}

	[Token(Token = "0x170007B5")]
	public long? AsInt64
	{
		[Token(Token = "0x6001F57")]
		[Address(RVA = "0x1BBF5E0", Offset = "0x1BBB5E0", Length = "0x28")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001F58")]
		[Address(RVA = "0x1BBF608", Offset = "0x1BBB608", Length = "0x10")]
		set
		{
		}
	}

	[Token(Token = "0x170007B6")]
	public Utf8String AsUtf8
	{
		[Token(Token = "0x6001F59")]
		[Address(RVA = "0x1BBF618", Offset = "0x1BBB618", Length = "0x1C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001F5A")]
		[Address(RVA = "0x1BBF634", Offset = "0x1BBB634", Length = "0x24")]
		set
		{
		}
	}

	[Token(Token = "0x170007B7")]
	public AttributeType ValueType
	{
		[Token(Token = "0x6001F5B")]
		[Address(RVA = "0x1BBF658", Offset = "0x1BBB658", Length = "0x8")]
		get
		{
			return AttributeType.Boolean;
		}
	}

	[Token(Token = "0x6001F5C")]
	[Address(RVA = "0x1BBF660", Offset = "0x1BBB660", Length = "0x18")]
	public static implicit operator SetPersistentSettingOptionsValue(bool? value)
	{
		return default;
	}

	[Token(Token = "0x6001F5D")]
	[Address(RVA = "0x1BBF678", Offset = "0x1BBB678", Length = "0x18")]
	public static implicit operator SetPersistentSettingOptionsValue(long? value)
	{
		return default;
	}

	[Token(Token = "0x6001F5E")]
	[Address(RVA = "0x1BBF690", Offset = "0x1BBB690", Length = "0x4C")]
	public static implicit operator SetPersistentSettingOptionsValue(Utf8String value)
	{
		return default;
	}

	[Token(Token = "0x6001F5F")]
	[Address(RVA = "0x1BBF6DC", Offset = "0x1BBB6DC", Length = "0xA8")]
	public static implicit operator SetPersistentSettingOptionsValue(string value)
	{
		return default;
	}
}
