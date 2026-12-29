using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000677")]
internal struct SendRequestToJoinCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendRequestToJoinCallbackInfo>
{
	[Token(Token = "0x400118B")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400118C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400118D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400118E")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x17000694")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001B46")]
		[Address(RVA = "0x1BAECCC", Offset = "0x1BAACCC", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001B47")]
	[Address(RVA = "0x1BAECD4", Offset = "0x1BAACD4", Length = "0xF4")]
	public void Get(out SendRequestToJoinCallbackInfo other)
	{
		other = default;
	}
}
