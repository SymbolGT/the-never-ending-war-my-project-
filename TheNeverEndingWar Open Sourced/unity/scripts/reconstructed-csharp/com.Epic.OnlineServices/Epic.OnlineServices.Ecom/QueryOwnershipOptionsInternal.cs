using System;
using System.Runtime.CompilerServices;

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
		Dispose();
		m_ApiVersion = 2;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.CatalogItemIds__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)), out System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)), true);
		Helper.Set(other.CatalogNamespace__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}

	[Token(Token = "0x60019B9")]
	[Address(RVA = "0x1BA807C", Offset = "0x1BA407C", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}
}
