using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007FF")]
internal struct QueryIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryIdTokenCallbackInfo>
{
	[Token(Token = "0x4001625")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001626")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001627")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001628")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetAccountId;

	[Token(Token = "0x17000836")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002139")]
		[Address(RVA = "0x1BC7990", Offset = "0x1BC3990", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600213A")]
	[Address(RVA = "0x1BC7998", Offset = "0x1BC3998", Length = "0xF4")]
	public void Get(out QueryIdTokenCallbackInfo other)
	{
		other = default;
	}
}
