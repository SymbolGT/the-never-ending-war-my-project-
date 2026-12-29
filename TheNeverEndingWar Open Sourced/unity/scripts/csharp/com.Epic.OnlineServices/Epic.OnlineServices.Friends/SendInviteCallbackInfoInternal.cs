using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200059B")]
internal struct SendInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendInviteCallbackInfo>
{
	[Token(Token = "0x4000F20")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000F21")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000F22")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000F23")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x17000591")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60017CE")]
		[Address(RVA = "0x1BA074C", Offset = "0x1B9C74C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60017CF")]
	[Address(RVA = "0x1BA0754", Offset = "0x1B9C754", Length = "0xF4")]
	public void Get(out SendInviteCallbackInfo other)
	{
		other = default;
	}
}
