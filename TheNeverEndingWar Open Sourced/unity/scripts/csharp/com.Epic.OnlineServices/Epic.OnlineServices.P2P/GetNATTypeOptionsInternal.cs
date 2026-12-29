using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200086E")]
internal struct GetNATTypeOptionsInternal : ISettable<GetNATTypeOptions>, IDisposable
{
	[Token(Token = "0x40017B1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6002311")]
	[Address(RVA = "0x1BCE5B4", Offset = "0x1BCA5B4", Length = "0xC")]
	public void Set(ref GetNATTypeOptions other)
	{
	}

	[Token(Token = "0x6002312")]
	[Address(RVA = "0x1BCFFE4", Offset = "0x1BCBFE4", Length = "0x4")]
	public void Dispose()
	{
	}
}
