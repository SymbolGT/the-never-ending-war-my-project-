using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005A9")]
internal struct CheckoutOptionsInternal : ISettable<CheckoutOptions>, IDisposable
{
	[Token(Token = "0x4000F87")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000F88")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000F89")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_OverrideCatalogNamespace;

	[Token(Token = "0x4000F8A")]
	[FieldOffset(Offset = "0x18")]
	private uint m_EntryCount;

	[Token(Token = "0x4000F8B")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Entries;

	[Token(Token = "0x4000F8C")]
	[FieldOffset(Offset = "0x28")]
	private CheckoutOrientation m_PreferredOrientation;

	[Token(Token = "0x600183B")]
	[Address(RVA = "0x1BA1288", Offset = "0x1B9D288", Length = "0xC4")]
	public unsafe void Set(ref CheckoutOptions other)
	{
		// not recovered: Unmanaged memory load: [3CDF260]
		object obj = 0;
		Dispose();
		m_ApiVersion = 2;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CheckoutOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.OverrideCatalogNamespace__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CheckoutOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
		// not recovered: Method not found @1EB5364
		m_PreferredOrientation = other.PreferredOrientation__BackingField;
	}

	[Token(Token = "0x600183C")]
	[Address(RVA = "0x1BA134C", Offset = "0x1B9D34C", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CheckoutOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CheckoutOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CheckoutOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}
}
