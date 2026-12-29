using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005A7")]
internal struct CheckoutEntryInternal : ISettable<CheckoutEntry>, IDisposable
{
	[Token(Token = "0x4000F81")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000F82")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_OfferId;

	[Token(Token = "0x6001831")]
	[Address(RVA = "0x1BA1174", Offset = "0x1B9D174", Length = "0x7C")]
	public void Set(ref CheckoutEntry other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.OfferId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CheckoutEntryInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6001832")]
	[Address(RVA = "0x1BA11F0", Offset = "0x1B9D1F0", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CheckoutEntryInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
