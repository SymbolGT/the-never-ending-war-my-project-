using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000563")]
internal struct SetUserPreLogoutCallbackOptionsInternal : ISettable<SetUserPreLogoutCallbackOptions>, IDisposable
{
	[Token(Token = "0x4000EA1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60016ED")]
	[Address(RVA = "0x1B9BF54", Offset = "0x1B97F54", Length = "0xC")]
	public void Set(ref SetUserPreLogoutCallbackOptions other)
	{
	}

	[Token(Token = "0x60016EE")]
	[Address(RVA = "0x1B9CB7C", Offset = "0x1B98B7C", Length = "0x4")]
	public void Dispose()
	{
	}
}
