using System;
using Cpp2ILInjected;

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
	}

	[Token(Token = "0x6000588")]
	[Address(RVA = "0x1B4FD54", Offset = "0x1B4BD54", Length = "0x54")]
	public void Dispose()
	{
	}
}
