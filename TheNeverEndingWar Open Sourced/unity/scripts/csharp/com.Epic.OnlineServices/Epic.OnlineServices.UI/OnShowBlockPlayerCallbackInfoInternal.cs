using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000088")]
internal struct OnShowBlockPlayerCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnShowBlockPlayerCallbackInfo>
{
	[Token(Token = "0x40002C4")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40002C5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40002C6")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40002C7")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x17000069")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60004A7")]
		[Address(RVA = "0x1B4C638", Offset = "0x1B48638", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60004A8")]
	[Address(RVA = "0x1B4C640", Offset = "0x1B48640", Length = "0xF0")]
	public void Get(out OnShowBlockPlayerCallbackInfo other)
	{
		other = default;
	}
}
