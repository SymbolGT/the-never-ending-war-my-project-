using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200018B")]
internal struct SessionInviteAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SessionInviteAcceptedCallbackInfo>
{
	[Token(Token = "0x4000508")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000509")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionId;

	[Token(Token = "0x400050A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400050B")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x400050C")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_InviteId;

	[Token(Token = "0x17000168")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000865")]
		[Address(RVA = "0x1B5BF40", Offset = "0x1B57F40", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000866")]
	[Address(RVA = "0x1B5BF48", Offset = "0x1B57F48", Length = "0x134")]
	public void Get(out SessionInviteAcceptedCallbackInfo other)
	{
		other = default;
	}
}
