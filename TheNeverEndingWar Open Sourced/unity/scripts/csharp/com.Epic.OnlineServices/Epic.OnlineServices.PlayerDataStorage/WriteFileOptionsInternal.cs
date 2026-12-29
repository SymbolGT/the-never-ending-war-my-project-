using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200039D")]
internal struct WriteFileOptionsInternal : ISettable<WriteFileOptions>, IDisposable
{
	[Token(Token = "0x4000A53")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000A54")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A55")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x4000A56")]
	[FieldOffset(Offset = "0x18")]
	private uint m_ChunkLengthBytes;

	[Token(Token = "0x4000A57")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_WriteFileDataCallback;

	[Token(Token = "0x4000A58")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_FileTransferProgressCallback;

	[Token(Token = "0x600107F")]
	[Address(RVA = "0x1B7F80C", Offset = "0x1B7B80C", Length = "0x14C")]
	public void Set(ref WriteFileOptions other)
	{
	}

	[Token(Token = "0x6001080")]
	[Address(RVA = "0x1B803A0", Offset = "0x1B7C3A0", Length = "0x64")]
	public void Dispose()
	{
	}
}
