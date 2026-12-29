using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000047")]
internal struct QueryUserInfoByDisplayNameCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryUserInfoByDisplayNameCallbackInfo>
{
	[Token(Token = "0x40001B2")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40001B3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40001B4")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40001B5")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x40001B6")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x17000031")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60003D7")]
		[Address(RVA = "0x1B493CC", Offset = "0x1B453CC", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60003D8")]
	[Address(RVA = "0x1B493D4", Offset = "0x1B453D4", Length = "0x114")]
	public void Get(out QueryUserInfoByDisplayNameCallbackInfo other)
	{
		other = default;
	}
}
