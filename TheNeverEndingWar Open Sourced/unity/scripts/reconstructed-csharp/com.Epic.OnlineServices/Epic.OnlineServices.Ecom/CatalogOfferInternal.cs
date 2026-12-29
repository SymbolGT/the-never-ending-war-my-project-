using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005A1")]
internal struct CatalogOfferInternal : IGettable<CatalogOffer>
{
	[Token(Token = "0x4000F53")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000F54")]
	[FieldOffset(Offset = "0x4")]
	private int m_ServerIndex;

	[Token(Token = "0x4000F55")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_CatalogNamespace;

	[Token(Token = "0x4000F56")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Id;

	[Token(Token = "0x4000F57")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TitleText;

	[Token(Token = "0x4000F58")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_DescriptionText;

	[Token(Token = "0x4000F59")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_LongDescriptionText;

	[Token(Token = "0x4000F5A")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_TechnicalDetailsText_DEPRECATED;

	[Token(Token = "0x4000F5B")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_CurrencyCode;

	[Token(Token = "0x4000F5C")]
	[FieldOffset(Offset = "0x40")]
	private Result m_PriceResult;

	[Token(Token = "0x4000F5D")]
	[FieldOffset(Offset = "0x44")]
	private uint m_OriginalPrice_DEPRECATED;

	[Token(Token = "0x4000F5E")]
	[FieldOffset(Offset = "0x48")]
	private uint m_CurrentPrice_DEPRECATED;

	[Token(Token = "0x4000F5F")]
	[FieldOffset(Offset = "0x4C")]
	private byte m_DiscountPercentage;

	[Token(Token = "0x4000F60")]
	[FieldOffset(Offset = "0x50")]
	private long m_ExpirationTimestamp;

	[Token(Token = "0x4000F61")]
	[FieldOffset(Offset = "0x58")]
	private uint m_PurchasedCount_DEPRECATED;

	[Token(Token = "0x4000F62")]
	[FieldOffset(Offset = "0x5C")]
	private int m_PurchaseLimit;

	[Token(Token = "0x4000F63")]
	[FieldOffset(Offset = "0x60")]
	private int m_AvailableForPurchase;

	[Token(Token = "0x4000F64")]
	[FieldOffset(Offset = "0x68")]
	private ulong m_OriginalPrice64;

	[Token(Token = "0x4000F65")]
	[FieldOffset(Offset = "0x70")]
	private ulong m_CurrentPrice64;

	[Token(Token = "0x4000F66")]
	[FieldOffset(Offset = "0x78")]
	private uint m_DecimalPoint;

	[Token(Token = "0x4000F67")]
	[FieldOffset(Offset = "0x80")]
	private long m_ReleaseDateTimestamp;

	[Token(Token = "0x4000F68")]
	[FieldOffset(Offset = "0x88")]
	private long m_EffectiveDateTimestamp;

	[Token(Token = "0x6001815")]
	[Address(RVA = "0x1BA0C58", Offset = "0x1B9CC58", Length = "0x1EC")]
	public unsafe void Get(out CatalogOffer other)
	{
		// not recovered: Method not found @3AE3E90
		other.ServerIndex__BackingField = m_ServerIndex;
		Helper.Get(m_CatalogNamespace, out Utf8String to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_Id, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_TitleText, out Utf8String to3);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj3 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_DescriptionText, out Utf8String to4);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj4 = to4;
		// not recovered: Method not found @1833880
		Helper.Get(m_LongDescriptionText, out Utf8String to5);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj5 = to5;
		// not recovered: Method not found @1833880
		Helper.Get(m_TechnicalDetailsText_DEPRECATED, out Utf8String to6);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 48));
		obj6 = to6;
		// not recovered: Method not found @1833880
		Helper.Get(m_CurrencyCode, out Utf8String to7);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 56));
		obj7 = to7;
		// not recovered: Method not found @1833880
		_ = m_PriceResult;
		_ = m_OriginalPrice_DEPRECATED;
		_ = m_CurrentPrice_DEPRECATED;
		_ = m_DiscountPercentage;
		_ = m_ExpirationTimestamp;
		_ = m_PurchasedCount_DEPRECATED;
		_ = m_PurchaseLimit;
		Helper.Get(m_AvailableForPurchase, out bool _);
		_ = m_OriginalPrice64;
		_ = m_CurrentPrice64;
		_ = m_DecimalPoint;
		_ = m_ReleaseDateTimestamp;
		_ = m_EffectiveDateTimestamp;
	}
}
