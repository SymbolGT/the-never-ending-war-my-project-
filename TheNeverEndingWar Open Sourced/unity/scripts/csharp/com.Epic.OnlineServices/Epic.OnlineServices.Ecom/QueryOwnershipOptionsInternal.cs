using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x200060F")]
internal struct QueryOwnershipOptionsInternal : ISettable<QueryOwnershipOptions>, IDisposable
{
	[Token(Token = "0x40010B5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40010B6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40010B7")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_CatalogItemIds;

	[Token(Token = "0x40010B8")]
	[FieldOffset(Offset = "0x18")]
	private uint m_CatalogItemIdCount;

	[Token(Token = "0x40010B9")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_CatalogNamespace;

	[Token(Token = "0x60019B8")]
	[Address(RVA = "0x1BA4728", Offset = "0x1BA0728", Length = "0xA4")]
	public void Set(ref QueryOwnershipOptions other)
	{
	}

	[Token(Token = "0x60019B9")]
	[Address(RVA = "0x1BA807C", Offset = "0x1BA407C", Length = "0x70")]
	public void Dispose()
	{
	}
}
