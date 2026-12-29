using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000212")]
internal struct AddNotifyParticipantUpdatedOptionsInternal : ISettable<AddNotifyParticipantUpdatedOptions>, IDisposable
{
	[Token(Token = "0x400068B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400068C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400068D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x6000A69")]
	[Address(RVA = "0x1B655E0", Offset = "0x1B615E0", Length = "0x8C")]
	public void Set(ref AddNotifyParticipantUpdatedOptions other)
	{
	}

	[Token(Token = "0x6000A6A")]
	[Address(RVA = "0x1B6566C", Offset = "0x1B6166C", Length = "0x64")]
	public void Dispose()
	{
	}
}
