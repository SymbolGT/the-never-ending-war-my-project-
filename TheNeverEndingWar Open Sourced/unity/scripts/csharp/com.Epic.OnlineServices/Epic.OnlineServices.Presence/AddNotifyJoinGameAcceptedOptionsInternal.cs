using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000314")]
internal struct AddNotifyJoinGameAcceptedOptionsInternal : ISettable<AddNotifyJoinGameAcceptedOptions>, IDisposable
{
	[Token(Token = "0x40008FA")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6000E66")]
	[Address(RVA = "0x1B76E14", Offset = "0x1B72E14", Length = "0xC")]
	public void Set(ref AddNotifyJoinGameAcceptedOptions other)
	{
	}

	[Token(Token = "0x6000E67")]
	[Address(RVA = "0x1B76E20", Offset = "0x1B72E20", Length = "0x4")]
	public void Dispose()
	{
	}
}
