using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200053D")]
internal struct QueryAgeGateOptionsInternal : ISettable<QueryAgeGateOptions>, IDisposable
{
	[Token(Token = "0x4000E47")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001672")]
	[Address(RVA = "0x1B9AF38", Offset = "0x1B96F38", Length = "0xC")]
	public void Set(ref QueryAgeGateOptions other)
	{
	}

	[Token(Token = "0x6001673")]
	[Address(RVA = "0x1B9AF44", Offset = "0x1B96F44", Length = "0x4")]
	public void Dispose()
	{
	}
}
