using Cpp2ILInjected;

namespace Epic.OnlineServices.Metrics;

[Token(Token = "0x20003C5")]
public struct BeginPlayerSessionOptionsAccountId
{
	[Token(Token = "0x4000AC4")]
	[FieldOffset(Offset = "0x0")]
	private EpicAccountId m_Epic;

	[Token(Token = "0x4000AC5")]
	[FieldOffset(Offset = "0x8")]
	private Utf8String m_External;

	[Token(Token = "0x4000AC6")]
	[FieldOffset(Offset = "0x10")]
	private MetricsAccountIdType m_AccountIdType;

	[Token(Token = "0x170003CE")]
	public EpicAccountId Epic
	{
		[Token(Token = "0x600111E")]
		[Address(RVA = "0x1B82FB0", Offset = "0x1B7EFB0", Length = "0x18")]
		get
		{
			return null;
		}
		[Token(Token = "0x600111F")]
		[Address(RVA = "0x1B82FC8", Offset = "0x1B7EFC8", Length = "0x1C")]
		set
		{
		}
	}

	[Token(Token = "0x170003CF")]
	public Utf8String External
	{
		[Token(Token = "0x6001120")]
		[Address(RVA = "0x1B82FE4", Offset = "0x1B7EFE4", Length = "0x1C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001121")]
		[Address(RVA = "0x1B83000", Offset = "0x1B7F000", Length = "0x24")]
		set
		{
		}
	}

	[Token(Token = "0x170003D0")]
	public MetricsAccountIdType AccountIdType
	{
		[Token(Token = "0x6001122")]
		[Address(RVA = "0x1B83024", Offset = "0x1B7F024", Length = "0x8")]
		get
		{
			return MetricsAccountIdType.Epic;
		}
	}

	[Token(Token = "0x6001123")]
	[Address(RVA = "0x1B8302C", Offset = "0x1B7F02C", Length = "0x40")]
	public static implicit operator BeginPlayerSessionOptionsAccountId(EpicAccountId value)
	{
		return default;
	}

	[Token(Token = "0x6001124")]
	[Address(RVA = "0x1B8306C", Offset = "0x1B7F06C", Length = "0x48")]
	public static implicit operator BeginPlayerSessionOptionsAccountId(Utf8String value)
	{
		return default;
	}

	[Token(Token = "0x6001125")]
	[Address(RVA = "0x1B830B4", Offset = "0x1B7F0B4", Length = "0xA0")]
	public static implicit operator BeginPlayerSessionOptionsAccountId(string value)
	{
		return default;
	}
}
