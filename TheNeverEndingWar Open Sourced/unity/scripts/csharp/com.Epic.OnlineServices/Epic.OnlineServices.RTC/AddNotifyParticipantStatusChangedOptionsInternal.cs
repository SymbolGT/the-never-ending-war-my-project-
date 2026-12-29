using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002C5")]
internal struct AddNotifyParticipantStatusChangedOptionsInternal : ISettable<AddNotifyParticipantStatusChangedOptions>, IDisposable
{
	[Token(Token = "0x400082E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400082F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000830")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x6000D22")]
	[Address(RVA = "0x1B71574", Offset = "0x1B6D574", Length = "0x8C")]
	public void Set(ref AddNotifyParticipantStatusChangedOptions other)
	{
	}

	[Token(Token = "0x6000D23")]
	[Address(RVA = "0x1B71600", Offset = "0x1B6D600", Length = "0x64")]
	public void Dispose()
	{
	}
}
