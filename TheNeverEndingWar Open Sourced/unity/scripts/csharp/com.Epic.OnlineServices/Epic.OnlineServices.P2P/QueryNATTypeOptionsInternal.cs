using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000899")]
internal struct QueryNATTypeOptionsInternal : ISettable<QueryNATTypeOptions>, IDisposable
{
	[Token(Token = "0x400180C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60023B2")]
	[Address(RVA = "0x1BCE9F0", Offset = "0x1BCA9F0", Length = "0xC")]
	public void Set(ref QueryNATTypeOptions other)
	{
	}

	[Token(Token = "0x60023B3")]
	[Address(RVA = "0x1BD2154", Offset = "0x1BCE154", Length = "0x4")]
	public void Dispose()
	{
	}
}
