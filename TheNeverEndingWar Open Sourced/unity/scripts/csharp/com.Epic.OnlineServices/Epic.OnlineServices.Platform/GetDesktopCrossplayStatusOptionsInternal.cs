using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007A5")]
internal struct GetDesktopCrossplayStatusOptionsInternal : ISettable<GetDesktopCrossplayStatusOptions>, IDisposable
{
	[Token(Token = "0x4001514")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001FC7")]
	[Address(RVA = "0x1BC09D8", Offset = "0x1BBC9D8", Length = "0xC")]
	public void Set(ref GetDesktopCrossplayStatusOptions other)
	{
	}

	[Token(Token = "0x6001FC8")]
	[Address(RVA = "0x1BC1D8C", Offset = "0x1BBDD8C", Length = "0x4")]
	public void Dispose()
	{
	}
}
