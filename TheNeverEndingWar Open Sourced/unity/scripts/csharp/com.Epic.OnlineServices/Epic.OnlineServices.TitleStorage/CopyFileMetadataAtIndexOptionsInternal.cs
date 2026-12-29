using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000B0")]
internal struct CopyFileMetadataAtIndexOptionsInternal : ISettable<CopyFileMetadataAtIndexOptions>, IDisposable
{
	[Token(Token = "0x400033F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000340")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000341")]
	[FieldOffset(Offset = "0x10")]
	private uint m_Index;

	[Token(Token = "0x6000558")]
	[Address(RVA = "0x1B4F68C", Offset = "0x1B4B68C", Length = "0x84")]
	public void Set(ref CopyFileMetadataAtIndexOptions other)
	{
	}

	[Token(Token = "0x6000559")]
	[Address(RVA = "0x1B4F710", Offset = "0x1B4B710", Length = "0x54")]
	public void Dispose()
	{
	}
}
