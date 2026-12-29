using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x200054D")]
internal struct ClearUserPreLogoutCallbackOptionsInternal : ISettable<ClearUserPreLogoutCallbackOptions>, IDisposable
{
	[Token(Token = "0x4000E71")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60016AC")]
	[Address(RVA = "0x1B9B6CC", Offset = "0x1B976CC", Length = "0xC")]
	public void Set(ref ClearUserPreLogoutCallbackOptions other)
	{
	}

	[Token(Token = "0x60016AD")]
	[Address(RVA = "0x1B9B6D8", Offset = "0x1B976D8", Length = "0x4")]
	public void Dispose()
	{
	}
}
