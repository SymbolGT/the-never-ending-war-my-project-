using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000109")]
internal struct AddNotifySessionInviteAcceptedOptionsInternal : ISettable<AddNotifySessionInviteAcceptedOptions>, IDisposable
{
	[Token(Token = "0x4000416")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60006A1")]
	[Address(RVA = "0x1B54AA0", Offset = "0x1B50AA0", Length = "0xC")]
	public void Set(ref AddNotifySessionInviteAcceptedOptions other)
	{
	}

	[Token(Token = "0x60006A2")]
	[Address(RVA = "0x1B54AAC", Offset = "0x1B50AAC", Length = "0x4")]
	public void Dispose()
	{
	}
}
