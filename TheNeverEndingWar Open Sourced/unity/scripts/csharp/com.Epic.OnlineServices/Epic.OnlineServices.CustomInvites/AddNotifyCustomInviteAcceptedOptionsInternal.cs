using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000625")]
internal struct AddNotifyCustomInviteAcceptedOptionsInternal : ISettable<AddNotifyCustomInviteAcceptedOptions>, IDisposable
{
	[Token(Token = "0x40010F6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001A07")]
	[Address(RVA = "0x1BA8AD0", Offset = "0x1BA4AD0", Length = "0xC")]
	public void Set(ref AddNotifyCustomInviteAcceptedOptions other)
	{
	}

	[Token(Token = "0x6001A08")]
	[Address(RVA = "0x1BA8ADC", Offset = "0x1BA4ADC", Length = "0x4")]
	public void Dispose()
	{
	}
}
