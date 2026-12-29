using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007DE")]
internal struct LogoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<LogoutCallbackInfo>
{
	[Token(Token = "0x4001609")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400160A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400160B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x17000823")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60020C6")]
		[Address(RVA = "0x1BC4F74", Offset = "0x1BC0F74", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60020C7")]
	[Address(RVA = "0x1BC4F7C", Offset = "0x1BC0F7C", Length = "0xD4")]
	public void Get(out LogoutCallbackInfo other)
	{
		other = default;
	}
}
