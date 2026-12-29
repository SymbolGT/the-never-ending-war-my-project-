using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200022A")]
internal struct GetAudioInputDevicesCountOptionsInternal : ISettable<GetAudioInputDevicesCountOptions>, IDisposable
{
	[Token(Token = "0x40006D1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6000AC6")]
	[Address(RVA = "0x1B6622C", Offset = "0x1B6222C", Length = "0xC")]
	public void Set(ref GetAudioInputDevicesCountOptions other)
	{
	}

	[Token(Token = "0x6000AC7")]
	[Address(RVA = "0x1B66238", Offset = "0x1B62238", Length = "0x4")]
	public void Dispose()
	{
	}
}
