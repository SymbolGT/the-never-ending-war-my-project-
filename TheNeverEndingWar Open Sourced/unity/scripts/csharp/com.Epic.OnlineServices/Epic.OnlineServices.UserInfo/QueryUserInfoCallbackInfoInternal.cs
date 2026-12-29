using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200004F")]
internal struct QueryUserInfoCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryUserInfoCallbackInfo>
{
	[Token(Token = "0x40001D3")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40001D4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40001D5")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40001D6")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x17000042")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000401")]
		[Address(RVA = "0x1B49918", Offset = "0x1B45918", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000402")]
	[Address(RVA = "0x1B49920", Offset = "0x1B45920", Length = "0xF0")]
	public void Get(out QueryUserInfoCallbackInfo other)
	{
		other = default;
	}
}
