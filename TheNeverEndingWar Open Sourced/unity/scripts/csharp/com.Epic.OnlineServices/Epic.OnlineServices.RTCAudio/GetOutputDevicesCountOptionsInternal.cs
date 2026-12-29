using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000232")]
internal struct GetOutputDevicesCountOptionsInternal : ISettable<GetOutputDevicesCountOptions>, IDisposable
{
	[Token(Token = "0x40006D7")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6000AD0")]
	[Address(RVA = "0x1B66284", Offset = "0x1B62284", Length = "0xC")]
	public void Set(ref GetOutputDevicesCountOptions other)
	{
	}

	[Token(Token = "0x6000AD1")]
	[Address(RVA = "0x1B66290", Offset = "0x1B62290", Length = "0x4")]
	public void Dispose()
	{
	}
}
