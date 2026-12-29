using System;
using System.Runtime.CompilerServices;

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
	public unsafe void Get(out FileMetadata other)
	{
		other.FileSizeBytes__BackingField = 0u;
		other.Filename__BackingField = null;
		other.FileSizeBytes__BackingField = m_FileSizeBytes;
		Helper.Get(m_MD5Hash, out Utf8String to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_Filename, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to2;
		// not recovered: Method not found @1833880
		_ = m_UnencryptedDataSizeBytes;
	}
}
