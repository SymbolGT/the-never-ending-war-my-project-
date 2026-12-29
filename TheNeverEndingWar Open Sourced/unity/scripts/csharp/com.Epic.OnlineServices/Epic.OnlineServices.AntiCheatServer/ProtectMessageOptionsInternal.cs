using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x2000707")]
internal struct ProtectMessageOptionsInternal : ISettable<ProtectMessageOptions>, IDisposable
{
	[Token(Token = "0x40012BB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40012BC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientHandle;

	[Token(Token = "0x40012BD")]
	[FieldOffset(Offset = "0x10")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x40012BE")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Data;

	[Token(Token = "0x40012BF")]
	[FieldOffset(Offset = "0x20")]
	private uint m_OutBufferSizeBytes;

	[Token(Token = "0x6001D66")]
	[Address(RVA = "0x1BB8680", Offset = "0x1BB4680", Length = "0x98")]
	public void Set(ref ProtectMessageOptions other)
	{
	}

	[Token(Token = "0x6001D67")]
	[Address(RVA = "0x1BB9DFC", Offset = "0x1BB5DFC", Length = "0x58")]
	public void Dispose()
	{
	}
}
