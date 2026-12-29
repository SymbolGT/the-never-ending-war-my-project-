using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000105")]
internal struct AddNotifyLeaveSessionRequestedOptionsInternal : ISettable<AddNotifyLeaveSessionRequestedOptions>, IDisposable
{
	[Token(Token = "0x4000414")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600069D")]
	[Address(RVA = "0x1B54A80", Offset = "0x1B50A80", Length = "0xC")]
	public void Set(ref AddNotifyLeaveSessionRequestedOptions other)
	{
	}

	[Token(Token = "0x600069E")]
	[Address(RVA = "0x1B54A8C", Offset = "0x1B50A8C", Length = "0x4")]
	public void Dispose()
	{
	}
}
