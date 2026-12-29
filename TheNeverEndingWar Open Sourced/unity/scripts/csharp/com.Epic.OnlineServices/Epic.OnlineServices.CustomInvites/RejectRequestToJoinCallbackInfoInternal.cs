using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000668")]
internal struct RejectRequestToJoinCallbackInfoInternal : ICallbackInfoInternal, IGettable<RejectRequestToJoinCallbackInfo>
{
	[Token(Token = "0x4001152")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001153")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001154")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001155")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x17000676")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001AFC")]
		[Address(RVA = "0x1BAE4B0", Offset = "0x1BAA4B0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001AFD")]
	[Address(RVA = "0x1BAE4B8", Offset = "0x1BAA4B8", Length = "0xF4")]
	public void Get(out RejectRequestToJoinCallbackInfo other)
	{
		other = default;
	}
}
