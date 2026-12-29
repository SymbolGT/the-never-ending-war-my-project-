using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000171")]
internal struct RejectInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<RejectInviteCallbackInfo>
{
	[Token(Token = "0x40004B8")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40004B9")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000142")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60007FD")]
		[Address(RVA = "0x1B5B040", Offset = "0x1B57040", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60007FE")]
	[Address(RVA = "0x1B5B048", Offset = "0x1B57048", Length = "0x90")]
	public void Get(out RejectInviteCallbackInfo other)
	{
		other = default;
	}
}
