using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005B6")]
internal struct CopyItemReleaseByIndexOptionsInternal : ISettable<CopyItemReleaseByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000FB1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000FB2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000FB3")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ItemId;

	[Token(Token = "0x4000FB4")]
	[FieldOffset(Offset = "0x18")]
	private uint m_ReleaseIndex;

	[Token(Token = "0x6001865")]
	[Address(RVA = "0x1BA1964", Offset = "0x1B9D964", Length = "0x98")]
	public void Set(ref CopyItemReleaseByIndexOptions other)
	{
	}

	[Token(Token = "0x6001866")]
	[Address(RVA = "0x1BA19FC", Offset = "0x1B9D9FC", Length = "0x64")]
	public void Dispose()
	{
	}
}
