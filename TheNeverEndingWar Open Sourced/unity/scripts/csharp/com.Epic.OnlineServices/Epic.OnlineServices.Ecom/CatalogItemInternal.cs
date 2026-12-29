using System;
using Cpp2ILInjected;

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
	public void Get(out CatalogItem other)
	{
		other = default;
	}
}
