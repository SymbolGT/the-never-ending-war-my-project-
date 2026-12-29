using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000121")]
internal struct DestroySessionOptionsInternal : ISettable<DestroySessionOptions>, IDisposable
{
	[Token(Token = "0x400044E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400044F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x60006EF")]
	[Address(RVA = "0x1B55870", Offset = "0x1B51870", Length = "0x78")]
	public void Set(ref DestroySessionOptions other)
	{
	}

	[Token(Token = "0x60006F0")]
	[Address(RVA = "0x1B558E8", Offset = "0x1B518E8", Length = "0x54")]
	public void Dispose()
	{
	}
}
