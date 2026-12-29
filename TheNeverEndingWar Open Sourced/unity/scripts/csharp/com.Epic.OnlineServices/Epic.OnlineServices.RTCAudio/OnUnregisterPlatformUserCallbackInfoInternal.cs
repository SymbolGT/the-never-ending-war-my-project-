using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000264")]
internal struct OnUnregisterPlatformUserCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnUnregisterPlatformUserCallbackInfo>
{
	[Token(Token = "0x4000708")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000709")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400070A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_PlatformUserId;

	[Token(Token = "0x1700023A")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000B87")]
		[Address(RVA = "0x1B69F44", Offset = "0x1B65F44", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000B88")]
	[Address(RVA = "0x1B69F4C", Offset = "0x1B65F4C", Length = "0xC0")]
	public void Get(out OnUnregisterPlatformUserCallbackInfo other)
	{
		other = default;
	}
}
