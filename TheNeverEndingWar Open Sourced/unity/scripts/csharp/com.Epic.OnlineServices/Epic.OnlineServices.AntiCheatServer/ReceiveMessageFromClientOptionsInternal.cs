using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x2000709")]
internal struct ReceiveMessageFromClientOptionsInternal : ISettable<ReceiveMessageFromClientOptions>, IDisposable
{
	[Token(Token = "0x40012C2")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40012C3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientHandle;

	[Token(Token = "0x40012C4")]
	[FieldOffset(Offset = "0x10")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x40012C5")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Data;

	[Token(Token = "0x6001D6C")]
	[Address(RVA = "0x1BB87B8", Offset = "0x1BB47B8", Length = "0x8C")]
	public void Set(ref ReceiveMessageFromClientOptions other)
	{
	}

	[Token(Token = "0x6001D6D")]
	[Address(RVA = "0x1BB9E7C", Offset = "0x1BB5E7C", Length = "0x58")]
	public void Dispose()
	{
	}
}
