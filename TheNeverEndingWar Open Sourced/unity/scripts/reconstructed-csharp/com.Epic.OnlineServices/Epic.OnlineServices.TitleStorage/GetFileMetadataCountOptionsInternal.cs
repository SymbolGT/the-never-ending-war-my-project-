using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000BC")]
internal struct GetFileMetadataCountOptionsInternal : ISettable<GetFileMetadataCountOptions>, IDisposable
{
	[Token(Token = "0x4000364")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000365")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6000587")]
	[Address(RVA = "0x1B4FCDC", Offset = "0x1B4BCDC", Length = "0x78")]
	public void Set(ref GetFileMetadataCountOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<GetFileMetadataCountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6000588")]
	[Address(RVA = "0x1B4FD54", Offset = "0x1B4BD54", Length = "0x54")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<GetFileMetadataCountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
