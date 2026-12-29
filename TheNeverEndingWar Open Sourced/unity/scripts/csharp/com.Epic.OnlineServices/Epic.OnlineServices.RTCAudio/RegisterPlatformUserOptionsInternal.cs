using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000283")]
internal struct RegisterPlatformUserOptionsInternal : ISettable<RegisterPlatformUserOptions>, IDisposable
{
	[Token(Token = "0x400075C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400075D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PlatformUserId;

	[Token(Token = "0x6000C02")]
	[Address(RVA = "0x1B6CE24", Offset = "0x1B68E24", Length = "0x7C")]
	public void Set(ref RegisterPlatformUserOptions other)
	{
	}

	[Token(Token = "0x6000C03")]
	[Address(RVA = "0x1B6E084", Offset = "0x1B6A084", Length = "0x58")]
	public void Dispose()
	{
	}
}
