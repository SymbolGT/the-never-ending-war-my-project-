using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000D6")]
internal struct QueryFileOptionsInternal : ISettable<QueryFileOptions>, IDisposable
{
	[Token(Token = "0x4000382")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000383")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000384")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x60005E5")]
	[Address(RVA = "0x1B51C8C", Offset = "0x1B4DC8C", Length = "0x84")]
	public void Set(ref QueryFileOptions other)
	{
	}

	[Token(Token = "0x60005E6")]
	[Address(RVA = "0x1B51D10", Offset = "0x1B4DD10", Length = "0x5C")]
	public void Dispose()
	{
	}
}
