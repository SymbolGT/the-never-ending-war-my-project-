using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000107")]
internal struct AddNotifySendSessionNativeInviteRequestedOptionsInternal : ISettable<AddNotifySendSessionNativeInviteRequestedOptions>, IDisposable
{
	[Token(Token = "0x4000415")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600069F")]
	[Address(RVA = "0x1B54A90", Offset = "0x1B50A90", Length = "0xC")]
	public void Set(ref AddNotifySendSessionNativeInviteRequestedOptions other)
	{
	}

	[Token(Token = "0x60006A0")]
	[Address(RVA = "0x1B54A9C", Offset = "0x1B50A9C", Length = "0x4")]
	public void Dispose()
	{
	}
}
