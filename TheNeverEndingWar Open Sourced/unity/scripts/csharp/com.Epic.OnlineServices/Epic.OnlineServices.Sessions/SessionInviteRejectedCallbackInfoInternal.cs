using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200018F")]
internal struct SessionInviteRejectedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SessionInviteRejectedCallbackInfo>
{
	[Token(Token = "0x400051A")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400051B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_InviteId;

	[Token(Token = "0x400051C")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400051D")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x400051E")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_SessionId;

	[Token(Token = "0x17000173")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600087F")]
		[Address(RVA = "0x1B5C244", Offset = "0x1B58244", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000880")]
	[Address(RVA = "0x1B5C24C", Offset = "0x1B5824C", Length = "0x134")]
	public void Get(out SessionInviteRejectedCallbackInfo other)
	{
		other = default;
	}
}
