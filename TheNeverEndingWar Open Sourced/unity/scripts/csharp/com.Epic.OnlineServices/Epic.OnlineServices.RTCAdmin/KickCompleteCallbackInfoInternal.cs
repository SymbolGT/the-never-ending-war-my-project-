using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002AB")]
internal struct KickCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<KickCompleteCallbackInfo>
{
	[Token(Token = "0x40007F0")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40007F1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000294")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000CBC")]
		[Address(RVA = "0x1B6F8A8", Offset = "0x1B6B8A8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000CBD")]
	[Address(RVA = "0x1B6F8B0", Offset = "0x1B6B8B0", Length = "0x90")]
	public void Get(out KickCompleteCallbackInfo other)
	{
		other = default;
	}
}
