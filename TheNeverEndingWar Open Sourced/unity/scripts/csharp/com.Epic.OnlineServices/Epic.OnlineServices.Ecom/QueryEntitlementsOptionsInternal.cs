using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000603")]
internal struct QueryEntitlementsOptionsInternal : ISettable<QueryEntitlementsOptions>, IDisposable
{
	[Token(Token = "0x4001089")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400108A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400108B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_EntitlementNames;

	[Token(Token = "0x400108C")]
	[FieldOffset(Offset = "0x18")]
	private uint m_EntitlementNameCount;

	[Token(Token = "0x400108D")]
	[FieldOffset(Offset = "0x1C")]
	private int m_IncludeRedeemed;

	[Token(Token = "0x400108E")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_OverrideCatalogNamespace;

	[Token(Token = "0x6001982")]
	[Address(RVA = "0x1BA4178", Offset = "0x1BA0178", Length = "0xB4")]
	public void Set(ref QueryEntitlementsOptions other)
	{
	}

	[Token(Token = "0x6001983")]
	[Address(RVA = "0x1BA7AA0", Offset = "0x1BA3AA0", Length = "0x70")]
	public void Dispose()
	{
	}
}
