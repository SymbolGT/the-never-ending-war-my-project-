using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200062B")]
internal struct AddNotifyRequestToJoinAcceptedOptionsInternal : ISettable<AddNotifyRequestToJoinAcceptedOptions>, IDisposable
{
	[Token(Token = "0x40010F9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001A0D")]
	[Address(RVA = "0x1BA8B00", Offset = "0x1BA4B00", Length = "0xC")]
	public void Set(ref AddNotifyRequestToJoinAcceptedOptions other)
	{
	}

	[Token(Token = "0x6001A0E")]
	[Address(RVA = "0x1BA8B0C", Offset = "0x1BA4B0C", Length = "0x4")]
	public void Dispose()
	{
	}
}
