using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000103")]
internal struct AddNotifyJoinSessionAcceptedOptionsInternal : ISettable<AddNotifyJoinSessionAcceptedOptions>, IDisposable
{
	[Token(Token = "0x4000413")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600069B")]
	[Address(RVA = "0x1B54A70", Offset = "0x1B50A70", Length = "0xC")]
	public void Set(ref AddNotifyJoinSessionAcceptedOptions other)
	{
	}

	[Token(Token = "0x600069C")]
	[Address(RVA = "0x1B54A7C", Offset = "0x1B50A7C", Length = "0x4")]
	public void Dispose()
	{
	}
}
