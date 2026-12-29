using System;
using System.Runtime.CompilerServices;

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
		Dispose();
		m_ApiVersion = 2;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.CatalogItemIds__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)), out System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipTokenOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)), true);
		Helper.Set(other.CatalogNamespace__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}

	[Token(Token = "0x60019CD")]
	[Address(RVA = "0x1BA8280", Offset = "0x1BA4280", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryOwnershipTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}
}
