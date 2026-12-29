using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000635")]
internal struct CustomInviteRejectedCallbackInfoInternal : ICallbackInfoInternal, IGettable<CustomInviteRejectedCallbackInfo>
{
	[Token(Token = "0x4001103")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001104")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4001105")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001106")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_CustomInviteId;

	[Token(Token = "0x4001107")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Payload;

	[Token(Token = "0x1700064D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001A23")]
		[Address(RVA = "0x1BA8BB0", Offset = "0x1BA4BB0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001A24")]
	[Address(RVA = "0x1BA8BB8", Offset = "0x1BA4BB8", Length = "0x134")]
	public void Get(out CustomInviteRejectedCallbackInfo other)
	{
		other = default;
	}
}
