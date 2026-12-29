using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000364")]
internal struct FileMetadataInternal : IGettable<FileMetadata>
{
	[Token(Token = "0x40009D0")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40009D1")]
	[FieldOffset(Offset = "0x4")]
	private uint m_FileSizeBytes;

	[Token(Token = "0x40009D2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_MD5Hash;

	[Token(Token = "0x40009D3")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x40009D4")]
	[FieldOffset(Offset = "0x18")]
	private long m_LastModifiedTime;

	[Token(Token = "0x40009D5")]
	[FieldOffset(Offset = "0x20")]
	private uint m_UnencryptedDataSizeBytes;

	[Token(Token = "0x6000F8C")]
	[Address(RVA = "0x1B7B40C", Offset = "0x1B7740C", Length = "0xF4")]
	public void Get(out FileMetadata other)
	{
		other = default;
	}
}
