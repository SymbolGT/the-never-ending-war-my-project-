using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x200054F")]
internal struct CreateIntegratedPlatformOptionsContainerOptionsInternal : ISettable<CreateIntegratedPlatformOptionsContainerOptions>, IDisposable
{
	[Token(Token = "0x4000E72")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60016AE")]
	[Address(RVA = "0x1B9B6DC", Offset = "0x1B976DC", Length = "0xC")]
	public void Set(ref CreateIntegratedPlatformOptionsContainerOptions other)
	{
	}

	[Token(Token = "0x60016AF")]
	[Address(RVA = "0x1B9B6E8", Offset = "0x1B976E8", Length = "0x4")]
	public void Dispose()
	{
	}
}
