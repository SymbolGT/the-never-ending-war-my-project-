using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000293")]
internal struct UpdateParticipantVolumeCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateParticipantVolumeCallbackInfo>
{
	[Token(Token = "0x400078D")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400078E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400078F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000790")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000791")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x4000792")]
	[FieldOffset(Offset = "0x28")]
	private float m_Volume;

	[Token(Token = "0x17000263")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000C42")]
		[Address(RVA = "0x1B6E974", Offset = "0x1B6A974", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000C43")]
	[Address(RVA = "0x1B6E97C", Offset = "0x1B6A97C", Length = "0x124")]
	public void Get(out UpdateParticipantVolumeCallbackInfo other)
	{
		other = default;
	}
}
