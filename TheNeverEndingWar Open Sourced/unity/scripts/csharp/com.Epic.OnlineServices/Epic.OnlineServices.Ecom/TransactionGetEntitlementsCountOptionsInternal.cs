using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x200061F")]
internal struct TransactionGetEntitlementsCountOptionsInternal : ISettable<TransactionGetEntitlementsCountOptions>, IDisposable
{
	[Token(Token = "0x40010E8")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60019F3")]
	[Address(RVA = "0x1BA8760", Offset = "0x1BA4760", Length = "0xC")]
	public void Set(ref TransactionGetEntitlementsCountOptions other)
	{
	}

	[Token(Token = "0x60019F4")]
	[Address(RVA = "0x1BA8858", Offset = "0x1BA4858", Length = "0x4")]
	public void Dispose()
	{
	}
}
