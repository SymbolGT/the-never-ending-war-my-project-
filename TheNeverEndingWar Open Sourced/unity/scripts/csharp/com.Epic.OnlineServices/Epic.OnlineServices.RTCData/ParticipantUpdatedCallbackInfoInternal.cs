using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001FA")]
internal struct ParticipantUpdatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<ParticipantUpdatedCallbackInfo>
{
	[Token(Token = "0x4000635")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000636")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000637")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000638")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x4000639")]
	[FieldOffset(Offset = "0x20")]
	private RTCDataStatus m_DataStatus;

	[Token(Token = "0x170001CF")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000A06")]
		[Address(RVA = "0x1B64124", Offset = "0x1B60124", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000A07")]
	[Address(RVA = "0x1B6412C", Offset = "0x1B6012C", Length = "0x11C")]
	public void Get(out ParticipantUpdatedCallbackInfo other)
	{
		other = default;
	}
}
