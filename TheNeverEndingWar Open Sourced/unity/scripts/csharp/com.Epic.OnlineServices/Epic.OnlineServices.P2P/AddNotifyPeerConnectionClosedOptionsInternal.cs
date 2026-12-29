using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200085E")]
internal struct AddNotifyPeerConnectionClosedOptionsInternal : ISettable<AddNotifyPeerConnectionClosedOptions>, IDisposable
{
	[Token(Token = "0x400177C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400177D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400177E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SocketId;

	[Token(Token = "0x60022E7")]
	[Address(RVA = "0x1BCD640", Offset = "0x1BC9640", Length = "0xC0")]
	public void Set(ref AddNotifyPeerConnectionClosedOptions other)
	{
	}

	[Token(Token = "0x60022E8")]
	[Address(RVA = "0x1BCFB20", Offset = "0x1BCBB20", Length = "0x64")]
	public void Dispose()
	{
	}
}
