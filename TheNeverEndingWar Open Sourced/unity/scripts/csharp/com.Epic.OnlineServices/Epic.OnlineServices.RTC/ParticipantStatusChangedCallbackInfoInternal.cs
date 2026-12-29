using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002F3")]
internal struct ParticipantStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<ParticipantStatusChangedCallbackInfo>
{
	[Token(Token = "0x400089D")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400089E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400089F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40008A0")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x40008A1")]
	[FieldOffset(Offset = "0x20")]
	private RTCParticipantStatus m_ParticipantStatus;

	[Token(Token = "0x40008A2")]
	[FieldOffset(Offset = "0x24")]
	private uint m_ParticipantMetadataCount;

	[Token(Token = "0x40008A3")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_ParticipantMetadata;

	[Token(Token = "0x40008A4")]
	[FieldOffset(Offset = "0x30")]
	private int m_ParticipantInBlocklist;

	[Token(Token = "0x170002EB")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000DE6")]
		[Address(RVA = "0x1B744C4", Offset = "0x1B704C4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000DE7")]
	[Address(RVA = "0x1B744CC", Offset = "0x1B704CC", Length = "0x17C")]
	public void Get(out ParticipantStatusChangedCallbackInfo other)
	{
		other = default;
	}
}
