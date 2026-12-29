using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200017F")]
internal struct SessionDetailsCopyInfoOptionsInternal : ISettable<SessionDetailsCopyInfoOptions>, IDisposable
{
	[Token(Token = "0x40004DE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6000831")]
	[Address(RVA = "0x1B5B6A0", Offset = "0x1B576A0", Length = "0xC")]
	public void Set(ref SessionDetailsCopyInfoOptions other)
	{
	}

	[Token(Token = "0x6000832")]
	[Address(RVA = "0x1B5BABC", Offset = "0x1B57ABC", Length = "0x4")]
	public void Dispose()
	{
	}
}
