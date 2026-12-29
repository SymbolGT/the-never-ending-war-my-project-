using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200010D")]
internal struct AddNotifySessionInviteRejectedOptionsInternal : ISettable<AddNotifySessionInviteRejectedOptions>, IDisposable
{
	[Token(Token = "0x4000418")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60006A5")]
	[Address(RVA = "0x1B54AC0", Offset = "0x1B50AC0", Length = "0xC")]
	public void Set(ref AddNotifySessionInviteRejectedOptions other)
	{
	}

	[Token(Token = "0x60006A6")]
	[Address(RVA = "0x1B54ACC", Offset = "0x1B50ACC", Length = "0x4")]
	public void Dispose()
	{
	}
}
