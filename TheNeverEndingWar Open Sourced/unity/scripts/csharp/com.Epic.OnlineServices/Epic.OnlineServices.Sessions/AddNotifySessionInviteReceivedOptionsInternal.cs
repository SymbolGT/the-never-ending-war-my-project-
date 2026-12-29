using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200010B")]
internal struct AddNotifySessionInviteReceivedOptionsInternal : ISettable<AddNotifySessionInviteReceivedOptions>, IDisposable
{
	[Token(Token = "0x4000417")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60006A3")]
	[Address(RVA = "0x1B54AB0", Offset = "0x1B50AB0", Length = "0xC")]
	public void Set(ref AddNotifySessionInviteReceivedOptions other)
	{
	}

	[Token(Token = "0x60006A4")]
	[Address(RVA = "0x1B54ABC", Offset = "0x1B50ABC", Length = "0x4")]
	public void Dispose()
	{
	}
}
