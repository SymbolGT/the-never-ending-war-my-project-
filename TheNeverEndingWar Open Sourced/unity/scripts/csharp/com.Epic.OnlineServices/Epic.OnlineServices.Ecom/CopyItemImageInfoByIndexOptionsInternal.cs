using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005B4")]
internal struct CopyItemImageInfoByIndexOptionsInternal : ISettable<CopyItemImageInfoByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000FAA")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000FAB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000FAC")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ItemId;

	[Token(Token = "0x4000FAD")]
	[FieldOffset(Offset = "0x18")]
	private uint m_ImageInfoIndex;

	[Token(Token = "0x600185D")]
	[Address(RVA = "0x1BA1838", Offset = "0x1B9D838", Length = "0x98")]
	public void Set(ref CopyItemImageInfoByIndexOptions other)
	{
	}

	[Token(Token = "0x600185E")]
	[Address(RVA = "0x1BA18D0", Offset = "0x1B9D8D0", Length = "0x64")]
	public void Dispose()
	{
	}
}
