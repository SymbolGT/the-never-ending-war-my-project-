using System;
using Cpp2ILInjected;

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
	}

	[Token(Token = "0x6001888")]
	[Address(RVA = "0x1BA1F50", Offset = "0x1B9DF50", Length = "0x64")]
	public void Dispose()
	{
	}
}
