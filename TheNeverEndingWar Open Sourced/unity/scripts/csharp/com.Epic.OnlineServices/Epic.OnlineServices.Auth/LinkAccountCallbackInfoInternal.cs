using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007D1")]
internal struct LinkAccountCallbackInfoInternal : ICallbackInfoInternal, IGettable<LinkAccountCallbackInfo>
{
	[Token(Token = "0x40015CD")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40015CE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40015CF")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40015D0")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_PinGrantInfo;

	[Token(Token = "0x40015D1")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_SelectedAccountId_DEPRECATED;

	[Token(Token = "0x1700080C")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600208E")]
		[Address(RVA = "0x1BC48AC", Offset = "0x1BC08AC", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600208F")]
	[Address(RVA = "0x1BC48B4", Offset = "0x1BC08B4", Length = "0x14C")]
	public void Get(out LinkAccountCallbackInfo other)
	{
		other = default;
	}
}
