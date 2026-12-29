using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Metrics;

[Token(Token = "0x20003C9")]
public struct EndPlayerSessionOptionsAccountId
{
	[Token(Token = "0x4000ACD")]
	[FieldOffset(Offset = "0x0")]
	private EpicAccountId m_Epic;

	[Token(Token = "0x4000ACE")]
	[FieldOffset(Offset = "0x8")]
	private Utf8String m_External;

	[Token(Token = "0x4000ACF")]
	[FieldOffset(Offset = "0x10")]
	private MetricsAccountIdType m_AccountIdType;

	[Token(Token = "0x170003D2")]
	public EpicAccountId Epic
	{
		[Token(Token = "0x600112C")]
		[Address(RVA = "0x1B833C4", Offset = "0x1B7F3C4", Length = "0x18")]
		get
		{
			if (m_AccountIdType != MetricsAccountIdType.Epic)
			{
				return null;
			}
			return m_Epic;
		}
		[Token(Token = "0x600112D")]
		[Address(RVA = "0x1B833DC", Offset = "0x1B7F3DC", Length = "0x1C")]
		set
		{
			m_Epic = value;
			// not recovered: Method not found @1833880
			m_AccountIdType = MetricsAccountIdType.Epic;
		}
	}

	[Token(Token = "0x170003D3")]
	public unsafe Utf8String External
	{
		[Token(Token = "0x600112E")]
		[Address(RVA = "0x1B833F8", Offset = "0x1B7F3F8", Length = "0x1C")]
		get
		{
			if (m_AccountIdType == MetricsAccountIdType.External)
			{
				return m_External;
			}
			return null;
		}
		[Token(Token = "0x600112F")]
		[Address(RVA = "0x1B83414", Offset = "0x1B7F414", Length = "0x24")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
			_ = 1;
		}
	}

	[Token(Token = "0x170003D4")]
	public MetricsAccountIdType AccountIdType
	{
		[Token(Token = "0x6001130")]
		[Address(RVA = "0x1B83438", Offset = "0x1B7F438", Length = "0x8")]
		get
		{
			return m_AccountIdType;
		}
	}

	[Token(Token = "0x6001131")]
	[Address(RVA = "0x1B83440", Offset = "0x1B7F440", Length = "0x40")]
	public unsafe static implicit operator EndPlayerSessionOptionsAccountId(EpicAccountId value)
	{
		// not recovered: Method not found @1833880
		EndPlayerSessionOptionsAccountId endPlayerSessionOptionsAccountId = default;
		EpicAccountId epic = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((EndPlayerSessionOptionsAccountId*)(nint)endPlayerSessionOptionsAccountId)->m_Epic, epic);
		((EndPlayerSessionOptionsAccountId*)(nint)endPlayerSessionOptionsAccountId)->m_AccountIdType = MetricsAccountIdType.Epic;
		EndPlayerSessionOptionsAccountId result = default;
		return result;
	}

	[Token(Token = "0x6001132")]
	[Address(RVA = "0x1B83480", Offset = "0x1B7F480", Length = "0x48")]
	public unsafe static implicit operator EndPlayerSessionOptionsAccountId(Utf8String value)
	{
		object obj2 = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
		// not recovered: Method not found @1833880
		EndPlayerSessionOptionsAccountId endPlayerSessionOptionsAccountId = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((EndPlayerSessionOptionsAccountId*)(nint)endPlayerSessionOptionsAccountId)->m_Epic, null);
		((EndPlayerSessionOptionsAccountId*)(nint)endPlayerSessionOptionsAccountId)->m_AccountIdType = MetricsAccountIdType.External;
		EndPlayerSessionOptionsAccountId result = default;
		return result;
	}

	[Token(Token = "0x6001133")]
	[Address(RVA = "0x1B834C8", Offset = "0x1B7F4C8", Length = "0xA0")]
	public unsafe static implicit operator EndPlayerSessionOptionsAccountId(string value)
	{
		Utf8String utf8String = value;
		EpicAccountId epic = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref epic, 8));
		// not recovered: Method not found @1833880
		EndPlayerSessionOptionsAccountId endPlayerSessionOptionsAccountId = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((EndPlayerSessionOptionsAccountId*)(nint)endPlayerSessionOptionsAccountId)->m_Epic, epic);
		((EndPlayerSessionOptionsAccountId*)(nint)endPlayerSessionOptionsAccountId)->m_AccountIdType = MetricsAccountIdType.External;
		EndPlayerSessionOptionsAccountId result = default;
		return result;
	}
}
