using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005DA")]
internal struct GetOfferImageInfoCountOptionsInternal : ISettable<GetOfferImageInfoCountOptions>, IDisposable
{
	[Token(Token = "0x400104D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400104E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400104F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_OfferId;

	[Token(Token = "0x60018F4")]
	[Address(RVA = "0x1BA3A5C", Offset = "0x1B9FA5C", Length = "0x8C")]
	public void Set(ref GetOfferImageInfoCountOptions other)
	{
	}

	[Token(Token = "0x60018F5")]
	[Address(RVA = "0x1BA55B0", Offset = "0x1BA15B0", Length = "0x64")]
	public void Dispose()
	{
	}
}
