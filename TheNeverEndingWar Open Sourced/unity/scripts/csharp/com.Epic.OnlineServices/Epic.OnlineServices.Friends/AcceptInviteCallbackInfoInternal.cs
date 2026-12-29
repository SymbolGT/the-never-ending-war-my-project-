using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000569")]
internal struct AcceptInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<AcceptInviteCallbackInfo>
{
	[Token(Token = "0x4000EBE")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000EBF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000EC0")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000EC1")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x17000565")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001719")]
		[Address(RVA = "0x1B9CF78", Offset = "0x1B98F78", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600171A")]
	[Address(RVA = "0x1B9CF80", Offset = "0x1B98F80", Length = "0xF4")]
	public void Get(out AcceptInviteCallbackInfo other)
	{
		other = default;
	}
}
