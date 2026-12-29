using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001EA")]
internal struct AddNotifyParticipantUpdatedOptionsInternal : ISettable<AddNotifyParticipantUpdatedOptions>, IDisposable
{
	[Token(Token = "0x400061E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400061F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000620")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x60009C2")]
	[Address(RVA = "0x1B62C0C", Offset = "0x1B5EC0C", Length = "0x8C")]
	public void Set(ref AddNotifyParticipantUpdatedOptions other)
	{
	}

	[Token(Token = "0x60009C3")]
	[Address(RVA = "0x1B62C98", Offset = "0x1B5EC98", Length = "0x64")]
	public void Dispose()
	{
	}
}
