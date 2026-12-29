using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000642")]
internal struct OnCustomInviteAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnCustomInviteAcceptedCallbackInfo>
{
	[Token(Token = "0x4001129")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400112A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x400112B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400112C")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_CustomInviteId;

	[Token(Token = "0x400112D")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Payload;

	[Token(Token = "0x17000659")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001A6A")]
		[Address(RVA = "0x1BAB8D8", Offset = "0x1BA78D8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001A6B")]
	[Address(RVA = "0x1BAB8E0", Offset = "0x1BA78E0", Length = "0x134")]
	public void Get(out OnCustomInviteAcceptedCallbackInfo other)
	{
		other = default;
	}
}
