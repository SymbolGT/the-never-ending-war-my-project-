using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000795")]
internal struct UnprotectMessageOptionsInternal : ISettable<UnprotectMessageOptions>, IDisposable
{
	[Token(Token = "0x40014CB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40014CC")]
	[FieldOffset(Offset = "0x4")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x40014CD")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Data;

	[Token(Token = "0x40014CE")]
	[FieldOffset(Offset = "0x10")]
	private uint m_OutBufferSizeBytes;

	[Token(Token = "0x6001F66")]
	[Address(RVA = "0x1BBD66C", Offset = "0x1BB966C", Length = "0x90")]
	public void Set(ref UnprotectMessageOptions other)
	{
	}

	[Token(Token = "0x6001F67")]
	[Address(RVA = "0x1BBF928", Offset = "0x1BBB928", Length = "0x58")]
	public void Dispose()
	{
	}
}
