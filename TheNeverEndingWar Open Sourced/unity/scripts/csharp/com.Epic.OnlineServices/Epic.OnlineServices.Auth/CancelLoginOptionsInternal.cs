using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007C3")]
internal struct CancelLoginOptionsInternal : ISettable<CancelLoginOptions>, IDisposable
{
	[Token(Token = "0x40015AC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600205B")]
	[Address(RVA = "0x1BC2DE4", Offset = "0x1BBEDE4", Length = "0xC")]
	public void Set(ref CancelLoginOptions other)
	{
	}

	[Token(Token = "0x600205C")]
	[Address(RVA = "0x1BC430C", Offset = "0x1BC030C", Length = "0x4")]
	public void Dispose()
	{
	}
}
