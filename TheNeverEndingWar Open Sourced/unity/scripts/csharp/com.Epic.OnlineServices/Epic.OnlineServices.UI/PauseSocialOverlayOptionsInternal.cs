using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000095")]
internal struct PauseSocialOverlayOptionsInternal : ISettable<PauseSocialOverlayOptions>, IDisposable
{
	[Token(Token = "0x40002D4")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40002D5")]
	[FieldOffset(Offset = "0x4")]
	private int m_IsPaused;

	[Token(Token = "0x60004D5")]
	[Address(RVA = "0x1B4D630", Offset = "0x1B49630", Length = "0x74")]
	public void Set(ref PauseSocialOverlayOptions other)
	{
	}

	[Token(Token = "0x60004D6")]
	[Address(RVA = "0x1B4D6A4", Offset = "0x1B496A4", Length = "0x4")]
	public void Dispose()
	{
	}
}
