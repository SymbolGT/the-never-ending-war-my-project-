using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001BB")]
internal struct StartSessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<StartSessionCallbackInfo>
{
	[Token(Token = "0x40005A3")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40005A4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x1700018D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600091C")]
		[Address(RVA = "0x1B60840", Offset = "0x1B5C840", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600091D")]
	[Address(RVA = "0x1B60848", Offset = "0x1B5C848", Length = "0x90")]
	public void Get(out StartSessionCallbackInfo other)
	{
		other = default;
	}
}
