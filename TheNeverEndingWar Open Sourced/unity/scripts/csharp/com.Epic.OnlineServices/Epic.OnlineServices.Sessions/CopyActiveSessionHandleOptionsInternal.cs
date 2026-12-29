using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000113")]
internal struct CopyActiveSessionHandleOptionsInternal : ISettable<CopyActiveSessionHandleOptions>, IDisposable
{
	[Token(Token = "0x4000429")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400042A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x60006C1")]
	[Address(RVA = "0x1B552D4", Offset = "0x1B512D4", Length = "0x78")]
	public void Set(ref CopyActiveSessionHandleOptions other)
	{
	}

	[Token(Token = "0x60006C2")]
	[Address(RVA = "0x1B5534C", Offset = "0x1B5134C", Length = "0x54")]
	public void Dispose()
	{
	}
}
