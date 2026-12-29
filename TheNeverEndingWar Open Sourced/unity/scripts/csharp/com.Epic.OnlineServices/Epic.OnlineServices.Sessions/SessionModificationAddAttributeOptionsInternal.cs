using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000192")]
internal struct SessionModificationAddAttributeOptionsInternal : ISettable<SessionModificationAddAttributeOptions>, IDisposable
{
	[Token(Token = "0x4000521")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000522")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionAttribute;

	[Token(Token = "0x4000523")]
	[FieldOffset(Offset = "0x10")]
	private SessionAttributeAdvertisementType m_AdvertisementType;

	[Token(Token = "0x6000891")]
	[Address(RVA = "0x1B5C430", Offset = "0x1B58430", Length = "0xC0")]
	public void Set(ref SessionModificationAddAttributeOptions other)
	{
	}

	[Token(Token = "0x6000892")]
	[Address(RVA = "0x1B5CD50", Offset = "0x1B58D50", Length = "0x58")]
	public void Dispose()
	{
	}
}
