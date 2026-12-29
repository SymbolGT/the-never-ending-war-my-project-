using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000675")]
internal struct SendCustomNativeInviteRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendCustomNativeInviteRequestedCallbackInfo>
{
	[Token(Token = "0x4001181")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001182")]
	[FieldOffset(Offset = "0x8")]
	private ulong m_UiEventId;

	[Token(Token = "0x4001183")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001184")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetNativeAccountType;

	[Token(Token = "0x4001185")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_TargetUserNativeAccountId;

	[Token(Token = "0x4001186")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_InviteId;

	[Token(Token = "0x1700068F")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001B3A")]
		[Address(RVA = "0x1BAEB20", Offset = "0x1BAAB20", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001B3B")]
	[Address(RVA = "0x1BAEB28", Offset = "0x1BAAB28", Length = "0x13C")]
	public void Get(out SendCustomNativeInviteRequestedCallbackInfo other)
	{
		other = default;
	}
}
