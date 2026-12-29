using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000787")]
internal struct ProtectMessageOptionsInternal : ISettable<ProtectMessageOptions>, IDisposable
{
	[Token(Token = "0x4001496")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001497")]
	[FieldOffset(Offset = "0x4")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x4001498")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Data;

	[Token(Token = "0x4001499")]
	[FieldOffset(Offset = "0x10")]
	private uint m_OutBufferSizeBytes;

	[Token(Token = "0x6001F29")]
	[Address(RVA = "0x1BBCC90", Offset = "0x1BB8C90", Length = "0x90")]
	public void Set(ref ProtectMessageOptions other)
	{
	}

	[Token(Token = "0x6001F2A")]
	[Address(RVA = "0x1BBF250", Offset = "0x1BBB250", Length = "0x58")]
	public void Dispose()
	{
	}
}
