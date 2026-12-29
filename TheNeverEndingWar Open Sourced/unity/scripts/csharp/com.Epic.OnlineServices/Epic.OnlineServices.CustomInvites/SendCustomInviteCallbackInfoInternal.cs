using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000671")]
internal struct SendCustomInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendCustomInviteCallbackInfo>
{
	[Token(Token = "0x4001170")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001171")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001172")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001173")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserIds;

	[Token(Token = "0x4001174")]
	[FieldOffset(Offset = "0x20")]
	private uint m_TargetUserIdsCount;

	[Token(Token = "0x17000686")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001B24")]
		[Address(RVA = "0x1BAE918", Offset = "0x1BAA918", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001B25")]
	[Address(RVA = "0x1BAE920", Offset = "0x1BAA920", Length = "0x10C")]
	public void Get(out SendCustomInviteCallbackInfo other)
	{
		other = default;
	}
}
