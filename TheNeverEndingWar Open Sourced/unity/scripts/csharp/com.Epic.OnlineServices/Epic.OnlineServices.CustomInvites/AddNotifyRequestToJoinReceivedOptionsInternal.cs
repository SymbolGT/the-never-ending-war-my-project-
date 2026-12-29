using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200062D")]
internal struct AddNotifyRequestToJoinReceivedOptionsInternal : ISettable<AddNotifyRequestToJoinReceivedOptions>, IDisposable
{
	[Token(Token = "0x40010FA")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001A0F")]
	[Address(RVA = "0x1BA8B10", Offset = "0x1BA4B10", Length = "0xC")]
	public void Set(ref AddNotifyRequestToJoinReceivedOptions other)
	{
	}

	[Token(Token = "0x6001A10")]
	[Address(RVA = "0x1BA8B1C", Offset = "0x1BA4B1C", Length = "0x4")]
	public void Dispose()
	{
	}
}
