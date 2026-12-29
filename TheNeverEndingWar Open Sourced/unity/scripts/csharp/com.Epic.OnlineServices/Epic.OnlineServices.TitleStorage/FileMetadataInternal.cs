using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000B8")]
internal struct FileMetadataInternal : IGettable<FileMetadata>
{
	[Token(Token = "0x4000354")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000355")]
	[FieldOffset(Offset = "0x4")]
	private uint m_FileSizeBytes;

	[Token(Token = "0x4000356")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_MD5Hash;

	[Token(Token = "0x4000357")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x4000358")]
	[FieldOffset(Offset = "0x18")]
	private uint m_UnencryptedDataSizeBytes;

	[Token(Token = "0x6000576")]
	[Address(RVA = "0x1B4FAB0", Offset = "0x1B4BAB0", Length = "0xC0")]
	public void Get(out FileMetadata other)
	{
		other = default;
	}
}
