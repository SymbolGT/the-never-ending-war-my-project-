using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Metrics;

[Token(Token = "0x20003C8")]
internal struct EndPlayerSessionOptionsInternal : ISettable<EndPlayerSessionOptions>, IDisposable
{
	[Token(Token = "0x4000ACA")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000ACB")]
	[FieldOffset(Offset = "0x4")]
	private MetricsAccountIdType m_AccountIdType;

	[Token(Token = "0x4000ACC")]
	[FieldOffset(Offset = "0x8")]
	private EndPlayerSessionOptionsAccountIdInternal m_AccountId;

	[Token(Token = "0x600112A")]
	[Address(RVA = "0x1B832B0", Offset = "0x1B7F2B0", Length = "0xBC")]
	public void Set(ref EndPlayerSessionOptions other)
	{
	}

	[Token(Token = "0x600112B")]
	[Address(RVA = "0x1B8336C", Offset = "0x1B7F36C", Length = "0x58")]
	public void Dispose()
	{
	}
}
