using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000597")]
internal struct RejectInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<RejectInviteCallbackInfo>
{
	[Token(Token = "0x4000F13")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000F14")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000F15")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000F16")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x1700058A")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60017BC")]
		[Address(RVA = "0x1BA0564", Offset = "0x1B9C564", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60017BD")]
	[Address(RVA = "0x1BA056C", Offset = "0x1B9C56C", Length = "0xF4")]
	public void Get(out RejectInviteCallbackInfo other)
	{
		other = default;
	}
}
