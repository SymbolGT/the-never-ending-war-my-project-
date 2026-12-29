using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000396")]
internal struct ReadFileOptionsInternal : ISettable<ReadFileOptions>, IDisposable
{
	[Token(Token = "0x4000A34")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000A35")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A36")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x4000A37")]
	[FieldOffset(Offset = "0x18")]
	private uint m_ReadChunkLengthBytes;

	[Token(Token = "0x4000A38")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ReadFileDataCallback;

	[Token(Token = "0x4000A39")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_FileTransferProgressCallback;

	[Token(Token = "0x600105B")]
	[Address(RVA = "0x1B7F44C", Offset = "0x1B7B44C", Length = "0x14C")]
	public void Set(ref ReadFileOptions other)
	{
	}

	[Token(Token = "0x600105C")]
	[Address(RVA = "0x1B8003C", Offset = "0x1B7C03C", Length = "0x64")]
	public void Dispose()
	{
	}
}
