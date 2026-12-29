using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x200059F")]
internal struct CatalogItemInternal : IGettable<CatalogItem>
{
	[Token(Token = "0x4000F33")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000F34")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_CatalogNamespace;

	[Token(Token = "0x4000F35")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Id;

	[Token(Token = "0x4000F36")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_EntitlementName;

	[Token(Token = "0x4000F37")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_TitleText;

	[Token(Token = "0x4000F38")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_DescriptionText;

	[Token(Token = "0x4000F39")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_LongDescriptionText;

	[Token(Token = "0x4000F3A")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_TechnicalDetailsText;

	[Token(Token = "0x4000F3B")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_DeveloperText;

	[Token(Token = "0x4000F3C")]
	[FieldOffset(Offset = "0x48")]
	private EcomItemType m_ItemType;

	[Token(Token = "0x4000F3D")]
	[FieldOffset(Offset = "0x50")]
	private long m_EntitlementEndTimestamp;

	[Token(Token = "0x60017EA")]
	[Address(RVA = "0x1BA096C", Offset = "0x1B9C96C", Length = "0x19C")]
	public unsafe void Get(out CatalogItem other)
	{
		other.CatalogNamespace__BackingField = null;
		other.EntitlementName__BackingField = null;
		other.DescriptionText__BackingField = null;
		other.TechnicalDetailsText__BackingField = null;
		other.ItemType__BackingField = EcomItemType.Durable;
		Helper.Get(m_CatalogNamespace, out Utf8String to);
		other.CatalogNamespace__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_Id, out Utf8String to2);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_EntitlementName, out Utf8String to3);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_TitleText, out Utf8String to4);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj3 = to4;
		// not recovered: Method not found @1833880
		Helper.Get(m_DescriptionText, out Utf8String to5);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj4 = to5;
		// not recovered: Method not found @1833880
		Helper.Get(m_LongDescriptionText, out Utf8String to6);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj5 = to6;
		// not recovered: Method not found @1833880
		Helper.Get(m_TechnicalDetailsText, out Utf8String to7);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 48));
		obj6 = to7;
		// not recovered: Method not found @1833880
		Helper.Get(m_DeveloperText, out Utf8String to8);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 56));
		obj7 = to8;
		// not recovered: Method not found @1833880
		_ = m_ItemType;
		_ = m_EntitlementEndTimestamp;
	}
}
