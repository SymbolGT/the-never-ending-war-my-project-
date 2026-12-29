using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200085C")]
internal struct AddNotifyIncomingPacketQueueFullOptionsInternal : ISettable<AddNotifyIncomingPacketQueueFullOptions>, IDisposable
{
	[Token(Token = "0x4001779")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60022E1")]
	[Address(RVA = "0x1BCD3E4", Offset = "0x1BC93E4", Length = "0xC")]
	public void Set(ref AddNotifyIncomingPacketQueueFullOptions other)
	{
	}

	[Token(Token = "0x60022E2")]
	[Address(RVA = "0x1BCFACC", Offset = "0x1BCBACC", Length = "0x4")]
	public void Dispose()
	{
	}
}
