using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200022E")]
internal struct GetAudioOutputDevicesCountOptionsInternal : ISettable<GetAudioOutputDevicesCountOptions>, IDisposable
{
	[Token(Token = "0x40006D5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6000ACC")]
	[Address(RVA = "0x1B66264", Offset = "0x1B62264", Length = "0xC")]
	public void Set(ref GetAudioOutputDevicesCountOptions other)
	{
	}

	[Token(Token = "0x6000ACD")]
	[Address(RVA = "0x1B66270", Offset = "0x1B62270", Length = "0x4")]
	public void Dispose()
	{
	}
}
