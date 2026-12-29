using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20000FF")]
internal struct ActiveSessionGetRegisteredPlayerCountOptionsInternal : ISettable<ActiveSessionGetRegisteredPlayerCountOptions>, IDisposable
{
	[Token(Token = "0x4000409")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6000690")]
	[Address(RVA = "0x1B548A8", Offset = "0x1B508A8", Length = "0xC")]
	public void Set(ref ActiveSessionGetRegisteredPlayerCountOptions other)
	{
	}

	[Token(Token = "0x6000691")]
	[Address(RVA = "0x1B548E0", Offset = "0x1B508E0", Length = "0x4")]
	public void Dispose()
	{
	}
}
