using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000809")]
internal struct VerifyUserAuthCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyUserAuthCallbackInfo>
{
	[Token(Token = "0x4001662")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001663")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000854")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002180")]
		[Address(RVA = "0x1BC83F0", Offset = "0x1BC43F0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6002181")]
	[Address(RVA = "0x1BC83F8", Offset = "0x1BC43F8", Length = "0x90")]
	public void Get(out VerifyUserAuthCallbackInfo other)
	{
		other = default;
	}
}
