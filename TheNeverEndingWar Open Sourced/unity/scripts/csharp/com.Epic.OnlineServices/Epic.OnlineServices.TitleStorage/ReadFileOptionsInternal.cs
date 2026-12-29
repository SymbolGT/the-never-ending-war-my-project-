using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000DC")]
internal struct ReadFileOptionsInternal : ISettable<ReadFileOptions>, IDisposable
{
	[Token(Token = "0x400039F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40003A0")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40003A1")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x40003A2")]
	[FieldOffset(Offset = "0x18")]
	private uint m_ReadChunkLengthBytes;

	[Token(Token = "0x40003A3")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ReadFileDataCallback;

	[Token(Token = "0x40003A4")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_FileTransferProgressCallback;

	[Token(Token = "0x600060D")]
	[Address(RVA = "0x1B520CC", Offset = "0x1B4E0CC", Length = "0x144")]
	public void Set(ref ReadFileOptions other)
	{
	}

	[Token(Token = "0x600060E")]
	[Address(RVA = "0x1B52210", Offset = "0x1B4E210", Length = "0x5C")]
	public void Dispose()
	{
	}
}
