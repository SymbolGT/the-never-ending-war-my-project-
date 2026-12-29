using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000613")]
internal struct QueryOwnershipTokenOptionsInternal : ISettable<QueryOwnershipTokenOptions>, IDisposable
{
	[Token(Token = "0x40010C5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40010C6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40010C7")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_CatalogItemIds;

	[Token(Token = "0x40010C8")]
	[FieldOffset(Offset = "0x18")]
	private uint m_CatalogItemIdCount;

	[Token(Token = "0x40010C9")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_CatalogNamespace;

	[Token(Token = "0x60019CC")]
	[Address(RVA = "0x1BA4CCC", Offset = "0x1BA0CCC", Length = "0xA4")]
	public void Set(ref QueryOwnershipTokenOptions other)
	{
	}

	[Token(Token = "0x60019CD")]
	[Address(RVA = "0x1BA8280", Offset = "0x1BA4280", Length = "0x70")]
	public void Dispose()
	{
	}
}
