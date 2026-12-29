using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000179")]
internal struct SendSessionNativeInviteRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendSessionNativeInviteRequestedCallbackInfo>
{
	[Token(Token = "0x40004D0")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40004D1")]
	[FieldOffset(Offset = "0x8")]
	private ulong m_UiEventId;

	[Token(Token = "0x40004D2")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40004D3")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetNativeAccountType;

	[Token(Token = "0x40004D4")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_TargetUserNativeAccountId;

	[Token(Token = "0x40004D5")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_SessionId;

	[Token(Token = "0x17000151")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000823")]
		[Address(RVA = "0x1B5B474", Offset = "0x1B57474", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000824")]
	[Address(RVA = "0x1B5B47C", Offset = "0x1B5747C", Length = "0x13C")]
	public void Get(out SendSessionNativeInviteRequestedCallbackInfo other)
	{
		other = default;
	}
}
