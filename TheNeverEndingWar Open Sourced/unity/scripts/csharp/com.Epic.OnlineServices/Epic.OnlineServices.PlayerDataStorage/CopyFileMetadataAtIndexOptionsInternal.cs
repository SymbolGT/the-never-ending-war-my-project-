using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000354")]
internal struct CopyFileMetadataAtIndexOptionsInternal : ISettable<CopyFileMetadataAtIndexOptions>, IDisposable
{
	[Token(Token = "0x40009A2")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40009A3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40009A4")]
	[FieldOffset(Offset = "0x10")]
	private uint m_Index;

	[Token(Token = "0x6000F4A")]
	[Address(RVA = "0x1B7AAE8", Offset = "0x1B76AE8", Length = "0x88")]
	public void Set(ref CopyFileMetadataAtIndexOptions other)
	{
	}

	[Token(Token = "0x6000F4B")]
	[Address(RVA = "0x1B7AB70", Offset = "0x1B76B70", Length = "0x58")]
	public void Dispose()
	{
	}
}
