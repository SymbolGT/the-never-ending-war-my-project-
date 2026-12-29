using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20000FB")]
internal struct ActiveSessionCopyInfoOptionsInternal : ISettable<ActiveSessionCopyInfoOptions>, IDisposable
{
	[Token(Token = "0x4000405")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600068A")]
	[Address(RVA = "0x1B54748", Offset = "0x1B50748", Length = "0xC")]
	public void Set(ref ActiveSessionCopyInfoOptions other)
	{
	}

	[Token(Token = "0x600068B")]
	[Address(RVA = "0x1B548C8", Offset = "0x1B508C8", Length = "0x4")]
	public void Dispose()
	{
	}
}
