using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007A9")]
internal struct InitializeThreadAffinityInternal : ISettable<InitializeThreadAffinity>, IDisposable
{
	[Token(Token = "0x400152F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001530")]
	[FieldOffset(Offset = "0x8")]
	private ulong m_NetworkWork;

	[Token(Token = "0x4001531")]
	[FieldOffset(Offset = "0x10")]
	private ulong m_StorageIo;

	[Token(Token = "0x4001532")]
	[FieldOffset(Offset = "0x18")]
	private ulong m_WebSocketIo;

	[Token(Token = "0x4001533")]
	[FieldOffset(Offset = "0x20")]
	private ulong m_P2PIo;

	[Token(Token = "0x4001534")]
	[FieldOffset(Offset = "0x28")]
	private ulong m_HttpRequestIo;

	[Token(Token = "0x4001535")]
	[FieldOffset(Offset = "0x30")]
	private ulong m_RTCIo;

	[Token(Token = "0x4001536")]
	[FieldOffset(Offset = "0x38")]
	private ulong m_EmbeddedOverlayMainThread;

	[Token(Token = "0x4001537")]
	[FieldOffset(Offset = "0x40")]
	private ulong m_EmbeddedOverlayWorkerThreads;

	[Token(Token = "0x4001538")]
	[FieldOffset(Offset = "0x48")]
	private ulong m_CryptographyWork;

	[Token(Token = "0x6001FED")]
	[Address(RVA = "0x1BC1F34", Offset = "0x1BBDF34", Length = "0x54")]
	public void Set(ref InitializeThreadAffinity other)
	{
	}

	[Token(Token = "0x6001FEE")]
	[Address(RVA = "0x1BC1F88", Offset = "0x1BBDF88", Length = "0x4")]
	public void Dispose()
	{
	}
}
