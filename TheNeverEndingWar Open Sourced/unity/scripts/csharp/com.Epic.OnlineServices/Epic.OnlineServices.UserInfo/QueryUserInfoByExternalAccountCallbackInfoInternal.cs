using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200004B")]
internal struct QueryUserInfoByExternalAccountCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryUserInfoByExternalAccountCallbackInfo>
{
	[Token(Token = "0x40001C2")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40001C3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40001C4")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40001C5")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ExternalAccountId;

	[Token(Token = "0x40001C6")]
	[FieldOffset(Offset = "0x20")]
	private ExternalAccountType m_AccountType;

	[Token(Token = "0x40001C7")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x1700003A")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60003ED")]
		[Address(RVA = "0x1B49670", Offset = "0x1B45670", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60003EE")]
	[Address(RVA = "0x1B49678", Offset = "0x1B45678", Length = "0x11C")]
	public void Get(out QueryUserInfoByExternalAccountCallbackInfo other)
	{
		other = default;
	}
}
