using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005DC")]
internal struct GetOfferItemCountOptionsInternal : ISettable<GetOfferItemCountOptions>, IDisposable
{
	[Token(Token = "0x4001052")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001053")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001054")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_OfferId;

	[Token(Token = "0x60018FA")]
	[Address(RVA = "0x1BA3B88", Offset = "0x1B9FB88", Length = "0x8C")]
	public void Set(ref GetOfferItemCountOptions other)
	{
	}

	[Token(Token = "0x60018FB")]
	[Address(RVA = "0x1BA5634", Offset = "0x1BA1634", Length = "0x64")]
	public void Dispose()
	{
	}
}
