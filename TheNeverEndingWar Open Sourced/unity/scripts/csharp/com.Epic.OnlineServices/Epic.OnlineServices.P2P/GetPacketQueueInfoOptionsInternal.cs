using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000870")]
internal struct GetPacketQueueInfoOptionsInternal : ISettable<GetPacketQueueInfoOptions>, IDisposable
{
	[Token(Token = "0x40017B2")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6002313")]
	[Address(RVA = "0x1BCE724", Offset = "0x1BCA724", Length = "0xC")]
	public void Set(ref GetPacketQueueInfoOptions other)
	{
	}

	[Token(Token = "0x6002314")]
	[Address(RVA = "0x1BCFFE8", Offset = "0x1BCBFE8", Length = "0x4")]
	public void Dispose()
	{
	}
}
