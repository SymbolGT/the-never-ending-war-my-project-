using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000862")]
internal struct AddNotifyPeerConnectionInterruptedOptionsInternal : ISettable<AddNotifyPeerConnectionInterruptedOptions>, IDisposable
{
	[Token(Token = "0x4001786")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001787")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001788")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SocketId;

	[Token(Token = "0x60022F3")]
	[Address(RVA = "0x1BCDC60", Offset = "0x1BC9C60", Length = "0xC0")]
	public void Set(ref AddNotifyPeerConnectionInterruptedOptions other)
	{
	}

	[Token(Token = "0x60022F4")]
	[Address(RVA = "0x1BCFC88", Offset = "0x1BCBC88", Length = "0x64")]
	public void Dispose()
	{
	}
}
