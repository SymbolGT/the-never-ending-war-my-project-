using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001A7")]
internal struct SessionSearchFindCallbackInfoInternal : ICallbackInfoInternal, IGettable<SessionSearchFindCallbackInfo>
{
	[Token(Token = "0x4000542")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000543")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000181")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60008C8")]
		[Address(RVA = "0x1B5D9AC", Offset = "0x1B599AC", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60008C9")]
	[Address(RVA = "0x1B5D9B4", Offset = "0x1B599B4", Length = "0x90")]
	public void Get(out SessionSearchFindCallbackInfo other)
	{
		other = default;
	}
}
