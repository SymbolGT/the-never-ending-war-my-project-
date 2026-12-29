using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000789")]
internal struct ReceiveMessageFromPeerOptionsInternal : ISettable<ReceiveMessageFromPeerOptions>, IDisposable
{
	[Token(Token = "0x400149C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400149D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PeerHandle;

	[Token(Token = "0x400149E")]
	[FieldOffset(Offset = "0x10")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x400149F")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Data;

	[Token(Token = "0x6001F2F")]
	[Address(RVA = "0x1BBCDC0", Offset = "0x1BB8DC0", Length = "0x8C")]
	public void Set(ref ReceiveMessageFromPeerOptions other)
	{
	}

	[Token(Token = "0x6001F30")]
	[Address(RVA = "0x1BBF2D0", Offset = "0x1BBB2D0", Length = "0x58")]
	public void Dispose()
	{
	}
}
