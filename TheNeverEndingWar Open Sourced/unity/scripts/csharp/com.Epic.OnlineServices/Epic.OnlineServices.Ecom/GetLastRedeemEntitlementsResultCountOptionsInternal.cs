using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005D4")]
internal struct GetLastRedeemEntitlementsResultCountOptionsInternal : ISettable<GetLastRedeemEntitlementsResultCountOptions>, IDisposable
{
	[Token(Token = "0x4001042")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001043")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001044")]
	[FieldOffset(Offset = "0x10")]
	private RedeemEntitlementsResultListType m_ResultType;

	[Token(Token = "0x60018E6")]
	[Address(RVA = "0x1BA3704", Offset = "0x1B9F704", Length = "0x88")]
	public void Set(ref GetLastRedeemEntitlementsResultCountOptions other)
	{
	}

	[Token(Token = "0x60018E7")]
	[Address(RVA = "0x1BA5468", Offset = "0x1BA1468", Length = "0x58")]
	public void Dispose()
	{
	}
}
