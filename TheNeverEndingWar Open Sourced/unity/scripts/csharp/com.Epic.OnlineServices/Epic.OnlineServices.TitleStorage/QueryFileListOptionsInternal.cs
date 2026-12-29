using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000D4")]
internal struct QueryFileListOptionsInternal : ISettable<QueryFileListOptions>, IDisposable
{
	[Token(Token = "0x400037C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400037D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400037E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ListOfTags;

	[Token(Token = "0x400037F")]
	[FieldOffset(Offset = "0x18")]
	private uint m_ListOfTagsCount;

	[Token(Token = "0x60005DF")]
	[Address(RVA = "0x1B51B84", Offset = "0x1B4DB84", Length = "0x8C")]
	public void Set(ref QueryFileListOptions other)
	{
	}

	[Token(Token = "0x60005E0")]
	[Address(RVA = "0x1B51C10", Offset = "0x1B4DC10", Length = "0x5C")]
	public void Dispose()
	{
	}
}
