using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200035A")]
internal struct DeleteCacheOptionsInternal : ISettable<DeleteCacheOptions>, IDisposable
{
	[Token(Token = "0x40009B1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40009B2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6000F5E")]
	[Address(RVA = "0x1B7AE1C", Offset = "0x1B76E1C", Length = "0x7C")]
	public void Set(ref DeleteCacheOptions other)
	{
	}

	[Token(Token = "0x6000F5F")]
	[Address(RVA = "0x1B7AE98", Offset = "0x1B76E98", Length = "0x58")]
	public void Dispose()
	{
	}
}
