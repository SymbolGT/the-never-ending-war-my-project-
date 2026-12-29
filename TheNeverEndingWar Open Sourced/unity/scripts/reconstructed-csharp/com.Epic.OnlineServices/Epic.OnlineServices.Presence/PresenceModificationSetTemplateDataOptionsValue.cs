using System.Runtime.CompilerServices;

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
			if (m_ValueType == PresenceModificationTemplateType.Int)
			{
				return m_AsInt32;
			}
			return (int?)(object)0;
		}
		[Token(Token = "0x6000F0B")]
		[Address(RVA = "0x1B7A060", Offset = "0x1B76060", Length = "0x10")]
		set
		{
			m_AsInt32 = value;
			m_ValueType = PresenceModificationTemplateType.Int;
		}
	}

	[Token(Token = "0x17000335")]
	public unsafe Utf8String AsStringId
	{
		[Token(Token = "0x6000F0C")]
		[Address(RVA = "0x1B7A070", Offset = "0x1B76070", Length = "0x1C")]
		get
		{
			if (m_ValueType == PresenceModificationTemplateType.String)
			{
				return m_AsStringId;
			}
			return null;
		}
		[Token(Token = "0x6000F0D")]
		[Address(RVA = "0x1B7A08C", Offset = "0x1B7608C", Length = "0x24")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
			_ = 2;
		}
	}

	[Token(Token = "0x17000336")]
	public PresenceModificationTemplateType ValueType
	{
		[Token(Token = "0x6000F0E")]
		[Address(RVA = "0x1B7A0B0", Offset = "0x1B760B0", Length = "0x8")]
		get
		{
			return m_ValueType;
		}
	}

	[Token(Token = "0x6000F0F")]
	[Address(RVA = "0x1B7A0B8", Offset = "0x1B760B8", Length = "0x14")]
	public unsafe static implicit operator PresenceModificationSetTemplateDataOptionsValue(int? value)
	{
		PresenceModificationSetTemplateDataOptionsValue presenceModificationSetTemplateDataOptionsValue = default;
		((PresenceModificationSetTemplateDataOptionsValue*)(nint)presenceModificationSetTemplateDataOptionsValue)->m_AsInt32 = value;
		System.Runtime.CompilerServices.Unsafe.Write(&((PresenceModificationSetTemplateDataOptionsValue*)(nint)presenceModificationSetTemplateDataOptionsValue)->m_AsStringId, null);
		// not recovered: Unmanaged memory load: [A1CB48]
		((PresenceModificationSetTemplateDataOptionsValue*)(nint)presenceModificationSetTemplateDataOptionsValue)->m_ValueType = (PresenceModificationTemplateType)0;
		return value;
	}

	[Token(Token = "0x6000F10")]
	[Address(RVA = "0x1B7A0CC", Offset = "0x1B760CC", Length = "0x48")]
	public unsafe static implicit operator PresenceModificationSetTemplateDataOptionsValue(Utf8String value)
	{
		object obj2 = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
		// not recovered: Method not found @1833880
		PresenceModificationSetTemplateDataOptionsValue presenceModificationSetTemplateDataOptionsValue = default;
		((PresenceModificationSetTemplateDataOptionsValue*)(nint)presenceModificationSetTemplateDataOptionsValue)->m_AsInt32 = (int?)(object)0;
		((PresenceModificationSetTemplateDataOptionsValue*)(nint)presenceModificationSetTemplateDataOptionsValue)->m_ValueType = PresenceModificationTemplateType.String;
		PresenceModificationSetTemplateDataOptionsValue result = default;
		return result;
	}

	[Token(Token = "0x6000F11")]
	[Address(RVA = "0x1B7A114", Offset = "0x1B76114", Length = "0xA0")]
	public unsafe static implicit operator PresenceModificationSetTemplateDataOptionsValue(string value)
	{
		Utf8String utf8String = value;
		int? asInt = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref asInt, 8));
		// not recovered: Method not found @1833880
		PresenceModificationSetTemplateDataOptionsValue presenceModificationSetTemplateDataOptionsValue = default;
		((PresenceModificationSetTemplateDataOptionsValue*)(nint)presenceModificationSetTemplateDataOptionsValue)->m_AsInt32 = asInt;
		((PresenceModificationSetTemplateDataOptionsValue*)(nint)presenceModificationSetTemplateDataOptionsValue)->m_ValueType = PresenceModificationTemplateType.String;
		PresenceModificationSetTemplateDataOptionsValue result = default;
		return result;
	}
}
