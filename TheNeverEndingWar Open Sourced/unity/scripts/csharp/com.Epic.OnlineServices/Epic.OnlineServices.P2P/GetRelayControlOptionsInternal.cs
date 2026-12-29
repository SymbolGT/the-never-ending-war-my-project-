using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000874")]
internal struct GetRelayControlOptionsInternal : ISettable<GetRelayControlOptions>, IDisposable
{
	[Token(Token = "0x40017B4")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6002317")]
	[Address(RVA = "0x1BCE874", Offset = "0x1BCA874", Length = "0xC")]
	public void Set(ref GetRelayControlOptions other)
	{
	}

	[Token(Token = "0x6002318")]
	[Address(RVA = "0x1BCFFF0", Offset = "0x1BCBFF0", Length = "0x4")]
	public void Dispose()
	{
	}
}
