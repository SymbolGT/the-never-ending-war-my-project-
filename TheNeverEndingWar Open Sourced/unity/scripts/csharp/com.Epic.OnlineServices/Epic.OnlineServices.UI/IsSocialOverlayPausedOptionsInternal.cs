using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200006D")]
internal struct IsSocialOverlayPausedOptionsInternal : ISettable<IsSocialOverlayPausedOptions>, IDisposable
{
	[Token(Token = "0x4000228")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600044F")]
	[Address(RVA = "0x1B4ACA8", Offset = "0x1B46CA8", Length = "0xC")]
	public void Set(ref IsSocialOverlayPausedOptions other)
	{
	}

	[Token(Token = "0x6000450")]
	[Address(RVA = "0x1B4ACB4", Offset = "0x1B46CB4", Length = "0x4")]
	public void Dispose()
	{
	}
}
