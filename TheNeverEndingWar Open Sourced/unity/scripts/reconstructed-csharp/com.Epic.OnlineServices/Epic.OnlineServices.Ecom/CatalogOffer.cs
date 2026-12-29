using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005A0")]
public struct CatalogOffer
{
	[Token(Token = "0x1700059E")]
	[field: Token(Token = "0x4000F3E")]
	[field: FieldOffset(Offset = "0x0")]
	public int ServerIndex
	{
		[Token(Token = "0x60017EB")]
		[Address(RVA = "0x1BA0B08", Offset = "0x1B9CB08", Length = "0x8")]
		get;
		[Token(Token = "0x60017EC")]
		[Address(RVA = "0x1BA0B10", Offset = "0x1B9CB10", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700059F")]
	[field: Token(Token = "0x4000F3F")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String CatalogNamespace
	{
		[Token(Token = "0x60017ED")]
		[Address(RVA = "0x1BA0B18", Offset = "0x1B9CB18", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017EE")]
		[Address(RVA = "0x1BA0B20", Offset = "0x1B9CB20", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005A0")]
	[field: Token(Token = "0x4000F40")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String Id
	{
		[Token(Token = "0x60017EF")]
		[Address(RVA = "0x1BA0B28", Offset = "0x1B9CB28", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017F0")]
		[Address(RVA = "0x1BA0B30", Offset = "0x1B9CB30", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005A1")]
	[field: Token(Token = "0x4000F41")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String TitleText
	{
		[Token(Token = "0x60017F1")]
		[Address(RVA = "0x1BA0B38", Offset = "0x1B9CB38", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017F2")]
		[Address(RVA = "0x1BA0B40", Offset = "0x1B9CB40", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005A2")]
	[field: Token(Token = "0x4000F42")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String DescriptionText
	{
		[Token(Token = "0x60017F3")]
		[Address(RVA = "0x1BA0B48", Offset = "0x1B9CB48", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017F4")]
		[Address(RVA = "0x1BA0B50", Offset = "0x1B9CB50", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005A3")]
	[field: Token(Token = "0x4000F43")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String LongDescriptionText
	{
		[Token(Token = "0x60017F5")]
		[Address(RVA = "0x1BA0B58", Offset = "0x1B9CB58", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017F6")]
		[Address(RVA = "0x1BA0B60", Offset = "0x1B9CB60", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005A4")]
	[field: Token(Token = "0x4000F44")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe Utf8String TechnicalDetailsText_DEPRECATED
	{
		[Token(Token = "0x60017F7")]
		[Address(RVA = "0x1BA0B68", Offset = "0x1B9CB68", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017F8")]
		[Address(RVA = "0x1BA0B70", Offset = "0x1B9CB70", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005A5")]
	[field: Token(Token = "0x4000F45")]
	[field: FieldOffset(Offset = "0x38")]
	public unsafe Utf8String CurrencyCode
	{
		[Token(Token = "0x60017F9")]
		[Address(RVA = "0x1BA0B78", Offset = "0x1B9CB78", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017FA")]
		[Address(RVA = "0x1BA0B80", Offset = "0x1B9CB80", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005A6")]
	[field: Token(Token = "0x4000F46")]
	[field: FieldOffset(Offset = "0x40")]
	public Result PriceResult
	{
		[Token(Token = "0x60017FB")]
		[Address(RVA = "0x1BA0B88", Offset = "0x1B9CB88", Length = "0x8")]
		get;
		[Token(Token = "0x60017FC")]
		[Address(RVA = "0x1BA0B90", Offset = "0x1B9CB90", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005A7")]
	[field: Token(Token = "0x4000F47")]
	[field: FieldOffset(Offset = "0x44")]
	public uint OriginalPrice_DEPRECATED
	{
		[Token(Token = "0x60017FD")]
		[Address(RVA = "0x1BA0B98", Offset = "0x1B9CB98", Length = "0x8")]
		get;
		[Token(Token = "0x60017FE")]
		[Address(RVA = "0x1BA0BA0", Offset = "0x1B9CBA0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005A8")]
	[field: Token(Token = "0x4000F48")]
	[field: FieldOffset(Offset = "0x48")]
	public uint CurrentPrice_DEPRECATED
	{
		[Token(Token = "0x60017FF")]
		[Address(RVA = "0x1BA0BA8", Offset = "0x1B9CBA8", Length = "0x8")]
		get;
		[Token(Token = "0x6001800")]
		[Address(RVA = "0x1BA0BB0", Offset = "0x1B9CBB0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005A9")]
	[field: Token(Token = "0x4000F49")]
	[field: FieldOffset(Offset = "0x4C")]
	public byte DiscountPercentage
	{
		[Token(Token = "0x6001801")]
		[Address(RVA = "0x1BA0BB8", Offset = "0x1B9CBB8", Length = "0x8")]
		get;
		[Token(Token = "0x6001802")]
		[Address(RVA = "0x1BA0BC0", Offset = "0x1B9CBC0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005AA")]
	[field: Token(Token = "0x4000F4A")]
	[field: FieldOffset(Offset = "0x50")]
	public long ExpirationTimestamp
	{
		[Token(Token = "0x6001803")]
		[Address(RVA = "0x1BA0BC8", Offset = "0x1B9CBC8", Length = "0x8")]
		get;
		[Token(Token = "0x6001804")]
		[Address(RVA = "0x1BA0BD0", Offset = "0x1B9CBD0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005AB")]
	[field: Token(Token = "0x4000F4B")]
	[field: FieldOffset(Offset = "0x58")]
	public uint PurchasedCount_DEPRECATED
	{
		[Token(Token = "0x6001805")]
		[Address(RVA = "0x1BA0BD8", Offset = "0x1B9CBD8", Length = "0x8")]
		get;
		[Token(Token = "0x6001806")]
		[Address(RVA = "0x1BA0BE0", Offset = "0x1B9CBE0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005AC")]
	[field: Token(Token = "0x4000F4C")]
	[field: FieldOffset(Offset = "0x5C")]
	public int PurchaseLimit
	{
		[Token(Token = "0x6001807")]
		[Address(RVA = "0x1BA0BE8", Offset = "0x1B9CBE8", Length = "0x8")]
		get;
		[Token(Token = "0x6001808")]
		[Address(RVA = "0x1BA0BF0", Offset = "0x1B9CBF0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005AD")]
	[field: Token(Token = "0x4000F4D")]
	[field: FieldOffset(Offset = "0x60")]
	public bool AvailableForPurchase
	{
		[Token(Token = "0x6001809")]
		[Address(RVA = "0x1BA0BF8", Offset = "0x1B9CBF8", Length = "0x8")]
		get;
		[Token(Token = "0x600180A")]
		[Address(RVA = "0x1BA0C00", Offset = "0x1B9CC00", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005AE")]
	[field: Token(Token = "0x4000F4E")]
	[field: FieldOffset(Offset = "0x68")]
	public ulong OriginalPrice64
	{
		[Token(Token = "0x600180B")]
		[Address(RVA = "0x1BA0C08", Offset = "0x1B9CC08", Length = "0x8")]
		get;
		[Token(Token = "0x600180C")]
		[Address(RVA = "0x1BA0C10", Offset = "0x1B9CC10", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005AF")]
	[field: Token(Token = "0x4000F4F")]
	[field: FieldOffset(Offset = "0x70")]
	public ulong CurrentPrice64
	{
		[Token(Token = "0x600180D")]
		[Address(RVA = "0x1BA0C18", Offset = "0x1B9CC18", Length = "0x8")]
		get;
		[Token(Token = "0x600180E")]
		[Address(RVA = "0x1BA0C20", Offset = "0x1B9CC20", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005B0")]
	[field: Token(Token = "0x4000F50")]
	[field: FieldOffset(Offset = "0x78")]
	public uint DecimalPoint
	{
		[Token(Token = "0x600180F")]
		[Address(RVA = "0x1BA0C28", Offset = "0x1B9CC28", Length = "0x8")]
		get;
		[Token(Token = "0x6001810")]
		[Address(RVA = "0x1BA0C30", Offset = "0x1B9CC30", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005B1")]
	[field: Token(Token = "0x4000F51")]
	[field: FieldOffset(Offset = "0x80")]
	public long ReleaseDateTimestamp
	{
		[Token(Token = "0x6001811")]
		[Address(RVA = "0x1BA0C38", Offset = "0x1B9CC38", Length = "0x8")]
		get;
		[Token(Token = "0x6001812")]
		[Address(RVA = "0x1BA0C40", Offset = "0x1B9CC40", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005B2")]
	[field: Token(Token = "0x4000F52")]
	[field: FieldOffset(Offset = "0x88")]
	public long EffectiveDateTimestamp
	{
		[Token(Token = "0x6001813")]
		[Address(RVA = "0x1BA0C48", Offset = "0x1B9CC48", Length = "0x8")]
		get;
		[Token(Token = "0x6001814")]
		[Address(RVA = "0x1BA0C50", Offset = "0x1B9CC50", Length = "0x8")]
		set;
	}
}
