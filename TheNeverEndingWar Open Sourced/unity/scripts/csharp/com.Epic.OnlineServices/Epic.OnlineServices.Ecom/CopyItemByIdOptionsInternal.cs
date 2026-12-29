using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005B2")]
internal struct CopyItemByIdOptionsInternal : ISettable<CopyItemByIdOptions>, IDisposable
{
	[Token(Token = "0x4000FA4")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000FA5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000FA6")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ItemId;

	[Token(Token = "0x6001855")]
	[Address(RVA = "0x1BA1718", Offset = "0x1B9D718", Length = "0x8C")]
	public void Set(ref CopyItemByIdOptions other)
	{
	}

	[Token(Token = "0x6001856")]
	[Address(RVA = "0x1BA17A4", Offset = "0x1B9D7A4", Length = "0x64")]
	public void Dispose()
	{
	}
}
