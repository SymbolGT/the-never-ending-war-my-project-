using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000647")]
internal struct OnCustomInviteReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnCustomInviteReceivedCallbackInfo>
{
	[Token(Token = "0x4001134")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001135")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4001136")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001137")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_CustomInviteId;

	[Token(Token = "0x4001138")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Payload;

	[Token(Token = "0x17000660")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001A82")]
		[Address(RVA = "0x1BABE44", Offset = "0x1BA7E44", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001A83")]
	[Address(RVA = "0x1BABE4C", Offset = "0x1BA7E4C", Length = "0x134")]
	public void Get(out OnCustomInviteReceivedCallbackInfo other)
	{
		other = default;
	}
}
