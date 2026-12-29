using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000631")]
internal struct AddNotifyRequestToJoinResponseReceivedOptionsInternal : ISettable<AddNotifyRequestToJoinResponseReceivedOptions>, IDisposable
{
	[Token(Token = "0x40010FC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001A13")]
	[Address(RVA = "0x1BA8B30", Offset = "0x1BA4B30", Length = "0xC")]
	public void Set(ref AddNotifyRequestToJoinResponseReceivedOptions other)
	{
	}

	[Token(Token = "0x6001A14")]
	[Address(RVA = "0x1BA8B3C", Offset = "0x1BA4B3C", Length = "0x4")]
	public void Dispose()
	{
	}
}
