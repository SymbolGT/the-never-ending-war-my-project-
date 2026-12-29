using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000629")]
internal struct AddNotifyCustomInviteRejectedOptionsInternal : ISettable<AddNotifyCustomInviteRejectedOptions>, IDisposable
{
	[Token(Token = "0x40010F8")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001A0B")]
	[Address(RVA = "0x1BA8AF0", Offset = "0x1BA4AF0", Length = "0xC")]
	public void Set(ref AddNotifyCustomInviteRejectedOptions other)
	{
	}

	[Token(Token = "0x6001A0C")]
	[Address(RVA = "0x1BA8AFC", Offset = "0x1BA4AFC", Length = "0x4")]
	public void Dispose()
	{
	}
}
