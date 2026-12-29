using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000230")]
internal struct GetInputDevicesCountOptionsInternal : ISettable<GetInputDevicesCountOptions>, IDisposable
{
	[Token(Token = "0x40006D6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6000ACE")]
	[Address(RVA = "0x1B66274", Offset = "0x1B62274", Length = "0xC")]
	public void Set(ref GetInputDevicesCountOptions other)
	{
	}

	[Token(Token = "0x6000ACF")]
	[Address(RVA = "0x1B66280", Offset = "0x1B62280", Length = "0x4")]
	public void Dispose()
	{
	}
}
