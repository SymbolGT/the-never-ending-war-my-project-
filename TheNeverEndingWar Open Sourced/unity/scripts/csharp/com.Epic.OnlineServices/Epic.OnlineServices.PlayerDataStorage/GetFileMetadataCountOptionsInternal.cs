using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000368")]
internal struct GetFileMetadataCountOptionsInternal : ISettable<GetFileMetadataCountOptions>, IDisposable
{
	[Token(Token = "0x40009E1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40009E2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6000F9D")]
	[Address(RVA = "0x1B7B674", Offset = "0x1B77674", Length = "0x7C")]
	public void Set(ref GetFileMetadataCountOptions other)
	{
	}

	[Token(Token = "0x6000F9E")]
	[Address(RVA = "0x1B7B6F0", Offset = "0x1B776F0", Length = "0x58")]
	public void Dispose()
	{
	}
}
