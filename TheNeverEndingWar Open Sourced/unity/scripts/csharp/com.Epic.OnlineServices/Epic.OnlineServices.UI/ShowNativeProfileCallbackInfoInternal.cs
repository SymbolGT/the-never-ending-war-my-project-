using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000A9")]
internal struct ShowNativeProfileCallbackInfoInternal : ICallbackInfoInternal, IGettable<ShowNativeProfileCallbackInfo>
{
	[Token(Token = "0x4000316")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000317")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000318")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000319")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x17000092")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000529")]
		[Address(RVA = "0x1B4DD30", Offset = "0x1B49D30", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600052A")]
	[Address(RVA = "0x1B4DD38", Offset = "0x1B49D38", Length = "0xF0")]
	public void Get(out ShowNativeProfileCallbackInfo other)
	{
		other = default;
	}
}
