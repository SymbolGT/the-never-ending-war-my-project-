using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005DE")]
internal struct GetTransactionCountOptionsInternal : ISettable<GetTransactionCountOptions>, IDisposable
{
	[Token(Token = "0x4001056")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001057")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x60018FE")]
	[Address(RVA = "0x1BA3CB0", Offset = "0x1B9FCB0", Length = "0x7C")]
	public void Set(ref GetTransactionCountOptions other)
	{
	}

	[Token(Token = "0x60018FF")]
	[Address(RVA = "0x1BA56A8", Offset = "0x1BA16A8", Length = "0x58")]
	public void Dispose()
	{
	}
}
