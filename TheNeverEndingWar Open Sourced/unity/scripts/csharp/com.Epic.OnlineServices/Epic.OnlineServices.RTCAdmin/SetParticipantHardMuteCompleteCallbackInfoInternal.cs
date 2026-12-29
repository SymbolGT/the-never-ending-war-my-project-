using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002BD")]
internal struct SetParticipantHardMuteCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<SetParticipantHardMuteCompleteCallbackInfo>
{
	[Token(Token = "0x4000819")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400081A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x170002A7")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000D09")]
		[Address(RVA = "0x1B71230", Offset = "0x1B6D230", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000D0A")]
	[Address(RVA = "0x1B71238", Offset = "0x1B6D238", Length = "0x90")]
	public void Get(out SetParticipantHardMuteCompleteCallbackInfo other)
	{
		other = default;
	}
}
