using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005BE")]
internal struct CopyOfferByIndexOptionsInternal : ISettable<CopyOfferByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000FC8")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000FC9")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000FCA")]
	[FieldOffset(Offset = "0x10")]
	private uint m_OfferIndex;

	[Token(Token = "0x600187F")]
	[Address(RVA = "0x1BA1DA8", Offset = "0x1B9DDA8", Length = "0x88")]
	public void Set(ref CopyOfferByIndexOptions other)
	{
	}

	[Token(Token = "0x6001880")]
	[Address(RVA = "0x1BA1E30", Offset = "0x1B9DE30", Length = "0x58")]
	public void Dispose()
	{
	}
}
