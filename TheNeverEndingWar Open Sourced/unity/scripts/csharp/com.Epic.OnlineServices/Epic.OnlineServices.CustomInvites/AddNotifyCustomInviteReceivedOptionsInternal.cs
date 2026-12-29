using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000627")]
internal struct AddNotifyCustomInviteReceivedOptionsInternal : ISettable<AddNotifyCustomInviteReceivedOptions>, IDisposable
{
	[Token(Token = "0x40010F7")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001A09")]
	[Address(RVA = "0x1BA8AE0", Offset = "0x1BA4AE0", Length = "0xC")]
	public void Set(ref AddNotifyCustomInviteReceivedOptions other)
	{
	}

	[Token(Token = "0x6001A0A")]
	[Address(RVA = "0x1BA8AEC", Offset = "0x1BA4AEC", Length = "0x4")]
	public void Dispose()
	{
	}
}
