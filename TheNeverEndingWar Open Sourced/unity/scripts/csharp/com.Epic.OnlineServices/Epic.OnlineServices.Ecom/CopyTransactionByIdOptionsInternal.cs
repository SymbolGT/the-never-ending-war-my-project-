using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005C4")]
internal struct CopyTransactionByIdOptionsInternal : ISettable<CopyTransactionByIdOptions>, IDisposable
{
	[Token(Token = "0x4000FDB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000FDC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000FDD")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TransactionId;

	[Token(Token = "0x6001895")]
	[Address(RVA = "0x1BA2100", Offset = "0x1B9E100", Length = "0x8C")]
	public void Set(ref CopyTransactionByIdOptions other)
	{
	}

	[Token(Token = "0x6001896")]
	[Address(RVA = "0x1BA218C", Offset = "0x1B9E18C", Length = "0x64")]
	public void Dispose()
	{
	}
}
