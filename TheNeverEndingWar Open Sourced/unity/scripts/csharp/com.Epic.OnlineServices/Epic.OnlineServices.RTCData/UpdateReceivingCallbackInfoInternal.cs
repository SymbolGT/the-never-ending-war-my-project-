using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x2000200")]
internal struct UpdateReceivingCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateReceivingCallbackInfo>
{
	[Token(Token = "0x4000652")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000653")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000654")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000655")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000656")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x4000657")]
	[FieldOffset(Offset = "0x28")]
	private int m_DataEnabled;

	[Token(Token = "0x170001D9")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000A27")]
		[Address(RVA = "0x1B64D38", Offset = "0x1B60D38", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000A28")]
	[Address(RVA = "0x1B64D40", Offset = "0x1B60D40", Length = "0x138")]
	public void Get(out UpdateReceivingCallbackInfo other)
	{
		other = default;
	}
}
