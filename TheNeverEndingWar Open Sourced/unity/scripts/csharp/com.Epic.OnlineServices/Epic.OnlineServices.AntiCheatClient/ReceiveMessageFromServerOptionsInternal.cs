using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200078B")]
internal struct ReceiveMessageFromServerOptionsInternal : ISettable<ReceiveMessageFromServerOptions>, IDisposable
{
	[Token(Token = "0x40014A1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40014A2")]
	[FieldOffset(Offset = "0x4")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x40014A3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Data;

	[Token(Token = "0x6001F33")]
	[Address(RVA = "0x1BBCEE8", Offset = "0x1BB8EE8", Length = "0x84")]
	public void Set(ref ReceiveMessageFromServerOptions other)
	{
	}

	[Token(Token = "0x6001F34")]
	[Address(RVA = "0x1BBF344", Offset = "0x1BBB344", Length = "0x58")]
	public void Dispose()
	{
	}
}
