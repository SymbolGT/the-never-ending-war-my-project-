using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006B0")]
internal struct LogoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<LogoutCallbackInfo>
{
	[Token(Token = "0x4001231")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001232")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001233")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x170006D5")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001C1C")]
		[Address(RVA = "0x1BB24E4", Offset = "0x1BAE4E4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001C1D")]
	[Address(RVA = "0x1BB24EC", Offset = "0x1BAE4EC", Length = "0xD4")]
	public void Get(out LogoutCallbackInfo other)
	{
		other = default;
	}
}
