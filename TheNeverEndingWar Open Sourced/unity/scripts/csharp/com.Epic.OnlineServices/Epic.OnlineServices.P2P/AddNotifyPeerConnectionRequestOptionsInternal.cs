using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000864")]
internal struct AddNotifyPeerConnectionRequestOptionsInternal : ISettable<AddNotifyPeerConnectionRequestOptions>, IDisposable
{
	[Token(Token = "0x400178B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400178C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400178D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SocketId;

	[Token(Token = "0x60022F9")]
	[Address(RVA = "0x1BCDF70", Offset = "0x1BC9F70", Length = "0xC0")]
	public void Set(ref AddNotifyPeerConnectionRequestOptions other)
	{
	}

	[Token(Token = "0x60022FA")]
	[Address(RVA = "0x1BCFD3C", Offset = "0x1BCBD3C", Length = "0x64")]
	public void Dispose()
	{
	}
}
