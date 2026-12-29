using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000633")]
internal struct AddNotifySendCustomNativeInviteRequestedOptionsInternal : ISettable<AddNotifySendCustomNativeInviteRequestedOptions>, IDisposable
{
	[Token(Token = "0x40010FD")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001A15")]
	[Address(RVA = "0x1BA8B40", Offset = "0x1BA4B40", Length = "0xC")]
	public void Set(ref AddNotifySendCustomNativeInviteRequestedOptions other)
	{
	}

	[Token(Token = "0x6001A16")]
	[Address(RVA = "0x1BA8B4C", Offset = "0x1BA4B4C", Length = "0x4")]
	public void Dispose()
	{
	}
}
