using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000297")]
internal struct UpdateReceivingCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateReceivingCallbackInfo>
{
	[Token(Token = "0x40007A2")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40007A3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40007A4")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40007A5")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40007A6")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x40007A7")]
	[FieldOffset(Offset = "0x28")]
	private int m_AudioEnabled;

	[Token(Token = "0x1700026E")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000C5C")]
		[Address(RVA = "0x1B6EC80", Offset = "0x1B6AC80", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000C5D")]
	[Address(RVA = "0x1B6EC88", Offset = "0x1B6AC88", Length = "0x138")]
	public void Get(out UpdateReceivingCallbackInfo other)
	{
		other = default;
	}
}
