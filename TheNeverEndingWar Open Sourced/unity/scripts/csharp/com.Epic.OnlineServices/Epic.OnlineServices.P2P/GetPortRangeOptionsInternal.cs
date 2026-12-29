using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000872")]
internal struct GetPortRangeOptionsInternal : ISettable<GetPortRangeOptions>, IDisposable
{
	[Token(Token = "0x40017B3")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6002315")]
	[Address(RVA = "0x1BCE7D0", Offset = "0x1BCA7D0", Length = "0xC")]
	public void Set(ref GetPortRangeOptions other)
	{
	}

	[Token(Token = "0x6002316")]
	[Address(RVA = "0x1BCFFEC", Offset = "0x1BCBFEC", Length = "0x4")]
	public void Dispose()
	{
	}
}
