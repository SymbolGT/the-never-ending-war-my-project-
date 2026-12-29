using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200018D")]
internal struct SessionInviteReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SessionInviteReceivedCallbackInfo>
{
	[Token(Token = "0x4000511")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000512")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000513")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000514")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_InviteId;

	[Token(Token = "0x1700016D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000871")]
		[Address(RVA = "0x1B5C0CC", Offset = "0x1B580CC", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000872")]
	[Address(RVA = "0x1B5C0D4", Offset = "0x1B580D4", Length = "0x110")]
	public void Get(out SessionInviteReceivedCallbackInfo other)
	{
		other = default;
	}
}
