using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000093")]
internal struct OnShowReportPlayerCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnShowReportPlayerCallbackInfo>
{
	[Token(Token = "0x40002CF")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40002D0")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40002D1")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40002D2")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x17000071")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60004D1")]
		[Address(RVA = "0x1B4D528", Offset = "0x1B49528", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60004D2")]
	[Address(RVA = "0x1B4D530", Offset = "0x1B49530", Length = "0xF0")]
	public void Get(out OnShowReportPlayerCallbackInfo other)
	{
		other = default;
	}
}
