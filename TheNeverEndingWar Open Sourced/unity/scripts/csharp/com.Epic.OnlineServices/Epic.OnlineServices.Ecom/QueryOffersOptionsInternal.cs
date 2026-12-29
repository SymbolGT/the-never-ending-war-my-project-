using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000607")]
internal struct QueryOffersOptionsInternal : ISettable<QueryOffersOptions>, IDisposable
{
	[Token(Token = "0x4001097")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001098")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001099")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_OverrideCatalogNamespace;

	[Token(Token = "0x6001992")]
	[Address(RVA = "0x1BA4464", Offset = "0x1BA0464", Length = "0x8C")]
	public void Set(ref QueryOffersOptions other)
	{
	}

	[Token(Token = "0x6001993")]
	[Address(RVA = "0x1BA7C64", Offset = "0x1BA3C64", Length = "0x64")]
	public void Dispose()
	{
	}
}
