using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000782")]
public struct PersistentSettingValueValue
{
	[Token(Token = "0x400148A")]
	[FieldOffset(Offset = "0x0")]
	private bool? m_AsBool;

	[Token(Token = "0x400148B")]
	[FieldOffset(Offset = "0x8")]
	private long? m_AsInt64;

	[Token(Token = "0x400148C")]
	[FieldOffset(Offset = "0x18")]
	private Utf8String m_AsUtf8;

	[Token(Token = "0x400148D")]
	[FieldOffset(Offset = "0x20")]
	private AttributeType m_ValueType;

	[Token(Token = "0x1700079D")]
	public bool? AsBool
	{
		[Token(Token = "0x6001F15")]
		[Address(RVA = "0x1BBF048", Offset = "0x1BBB048", Length = "0x18")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001F16")]
		[Address(RVA = "0x1BBF060", Offset = "0x1BBB060", Length = "0xC")]
		set
		{
		}
	}

	[Token(Token = "0x1700079E")]
	public long? AsInt64
	{
		[Token(Token = "0x6001F17")]
		[Address(RVA = "0x1BBF06C", Offset = "0x1BBB06C", Length = "0x28")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001F18")]
		[Address(RVA = "0x1BBF094", Offset = "0x1BBB094", Length = "0x10")]
		set
		{
		}
	}

	[Token(Token = "0x1700079F")]
	public Utf8String AsUtf8
	{
		[Token(Token = "0x6001F19")]
		[Address(RVA = "0x1BBF0A4", Offset = "0x1BBB0A4", Length = "0x1C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001F1A")]
		[Address(RVA = "0x1BBF0C0", Offset = "0x1BBB0C0", Length = "0x24")]
		set
		{
		}
	}

	[Token(Token = "0x170007A0")]
	public AttributeType ValueType
	{
		[Token(Token = "0x6001F1B")]
		[Address(RVA = "0x1BBF0E4", Offset = "0x1BBB0E4", Length = "0x8")]
		get
		{
			return AttributeType.Boolean;
		}
	}

	[Token(Token = "0x6001F1C")]
	[Address(RVA = "0x1BBF0EC", Offset = "0x1BBB0EC", Length = "0x18")]
	public static implicit operator PersistentSettingValueValue(bool? value)
	{
		return default;
	}

	[Token(Token = "0x6001F1D")]
	[Address(RVA = "0x1BBF104", Offset = "0x1BBB104", Length = "0x18")]
	public static implicit operator PersistentSettingValueValue(long? value)
	{
		return default;
	}

	[Token(Token = "0x6001F1E")]
	[Address(RVA = "0x1BBF11C", Offset = "0x1BBB11C", Length = "0x4C")]
	public static implicit operator PersistentSettingValueValue(Utf8String value)
	{
		return default;
	}

	[Token(Token = "0x6001F1F")]
	[Address(RVA = "0x1BBF168", Offset = "0x1BBB168", Length = "0xA8")]
	public static implicit operator PersistentSettingValueValue(string value)
	{
		return default;
	}
}
