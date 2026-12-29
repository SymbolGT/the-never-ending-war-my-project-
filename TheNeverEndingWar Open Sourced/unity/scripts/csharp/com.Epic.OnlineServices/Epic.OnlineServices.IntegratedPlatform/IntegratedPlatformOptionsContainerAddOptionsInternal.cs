using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000556")]
internal struct IntegratedPlatformOptionsContainerAddOptionsInternal : ISettable<IntegratedPlatformOptionsContainerAddOptions>, IDisposable
{
	[Token(Token = "0x4000E8C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000E8D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Options;

	[Token(Token = "0x60016C7")]
	[Address(RVA = "0x1B9C0C0", Offset = "0x1B980C0", Length = "0xA8")]
	public void Set(ref IntegratedPlatformOptionsContainerAddOptions other)
	{
	}

	[Token(Token = "0x60016C8")]
	[Address(RVA = "0x1B9C1A8", Offset = "0x1B981A8", Length = "0x58")]
	public void Dispose()
	{
	}
}
