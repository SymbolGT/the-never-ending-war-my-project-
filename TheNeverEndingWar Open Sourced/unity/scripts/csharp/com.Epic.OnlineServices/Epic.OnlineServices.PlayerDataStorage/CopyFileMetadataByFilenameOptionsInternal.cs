using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000356")]
internal struct CopyFileMetadataByFilenameOptionsInternal : ISettable<CopyFileMetadataByFilenameOptions>, IDisposable
{
	[Token(Token = "0x40009A7")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40009A8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40009A9")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x6000F50")]
	[Address(RVA = "0x1B7ABE8", Offset = "0x1B76BE8", Length = "0x8C")]
	public void Set(ref CopyFileMetadataByFilenameOptions other)
	{
	}

	[Token(Token = "0x6000F51")]
	[Address(RVA = "0x1B7AC74", Offset = "0x1B76C74", Length = "0x64")]
	public void Dispose()
	{
	}
}
