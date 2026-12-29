using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000692")]
internal struct CreateUserCallbackInfoInternal : ICallbackInfoInternal, IGettable<CreateUserCallbackInfo>
{
	[Token(Token = "0x40011DD")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40011DE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40011DF")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x170006AB")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001BAA")]
		[Address(RVA = "0x1BB1394", Offset = "0x1BAD394", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001BAB")]
	[Address(RVA = "0x1BB139C", Offset = "0x1BAD39C", Length = "0xD4")]
	public void Get(out CreateUserCallbackInfo other)
	{
		other = default;
	}
}
