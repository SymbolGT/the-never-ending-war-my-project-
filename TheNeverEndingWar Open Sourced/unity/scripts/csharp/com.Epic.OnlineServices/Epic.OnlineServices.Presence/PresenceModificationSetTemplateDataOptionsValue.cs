using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000342")]
public struct PresenceModificationSetTemplateDataOptionsValue
{
	[Token(Token = "0x4000974")]
	[FieldOffset(Offset = "0x0")]
	private int? m_AsInt32;

	[Token(Token = "0x4000975")]
	[FieldOffset(Offset = "0x8")]
	private Utf8String m_AsStringId;

	[Token(Token = "0x4000976")]
	[FieldOffset(Offset = "0x10")]
	private PresenceModificationTemplateType m_ValueType;

	[Token(Token = "0x17000334")]
	public int? AsInt32
	{
		[Token(Token = "0x6000F0A")]
		[Address(RVA = "0x1B7A044", Offset = "0x1B76044", Length = "0x1C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000F0B")]
		[Address(RVA = "0x1B7A060", Offset = "0x1B76060", Length = "0x10")]
		set
		{
		}
	}

	[Token(Token = "0x17000335")]
	public Utf8String AsStringId
	{
		[Token(Token = "0x6000F0C")]
		[Address(RVA = "0x1B7A070", Offset = "0x1B76070", Length = "0x1C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000F0D")]
		[Address(RVA = "0x1B7A08C", Offset = "0x1B7608C", Length = "0x24")]
		set
		{
		}
	}

	[Token(Token = "0x17000336")]
	public PresenceModificationTemplateType ValueType
	{
		[Token(Token = "0x6000F0E")]
		[Address(RVA = "0x1B7A0B0", Offset = "0x1B760B0", Length = "0x8")]
		get
		{
			return (PresenceModificationTemplateType)0;
		}
	}

	[Token(Token = "0x6000F0F")]
	[Address(RVA = "0x1B7A0B8", Offset = "0x1B760B8", Length = "0x14")]
	public static implicit operator PresenceModificationSetTemplateDataOptionsValue(int? value)
	{
		return default;
	}

	[Token(Token = "0x6000F10")]
	[Address(RVA = "0x1B7A0CC", Offset = "0x1B760CC", Length = "0x48")]
	public static implicit operator PresenceModificationSetTemplateDataOptionsValue(Utf8String value)
	{
		return default;
	}

	[Token(Token = "0x6000F11")]
	[Address(RVA = "0x1B7A114", Offset = "0x1B76114", Length = "0xA0")]
	public static implicit operator PresenceModificationSetTemplateDataOptionsValue(string value)
	{
		return default;
	}
}
