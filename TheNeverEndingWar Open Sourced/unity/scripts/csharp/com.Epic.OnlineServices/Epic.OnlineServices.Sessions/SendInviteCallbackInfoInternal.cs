using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000175")]
internal struct SendInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendInviteCallbackInfo>
{
	[Token(Token = "0x40004C1")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40004C2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000147")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600080B")]
		[Address(RVA = "0x1B5B230", Offset = "0x1B57230", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600080C")]
	[Address(RVA = "0x1B5B238", Offset = "0x1B57238", Length = "0x90")]
	public void Get(out SendInviteCallbackInfo other)
	{
		other = default;
	}
}
