using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005C0")]
internal struct CopyOfferImageInfoByIndexOptionsInternal : ISettable<CopyOfferImageInfoByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000FCE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000FCF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000FD0")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_OfferId;

	[Token(Token = "0x4000FD1")]
	[FieldOffset(Offset = "0x18")]
	private uint m_ImageInfoIndex;

	[Token(Token = "0x6001887")]
	[Address(RVA = "0x1BA1EB8", Offset = "0x1B9DEB8", Length = "0x98")]
	public void Set(ref CopyOfferImageInfoByIndexOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyOfferImageInfoByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.OfferId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyOfferImageInfoByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		m_ImageInfoIndex = other.ImageInfoIndex__BackingField;
	}

	[Token(Token = "0x6001888")]
	[Address(RVA = "0x1BA1F50", Offset = "0x1B9DF50", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyOfferImageInfoByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyOfferImageInfoByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
