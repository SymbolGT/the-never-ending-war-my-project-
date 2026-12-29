using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002CD")]
internal struct BlockParticipantOptionsInternal : ISettable<BlockParticipantOptions>, IDisposable
{
	[Token(Token = "0x4000849")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400084A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400084B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x400084C")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x400084D")]
	[FieldOffset(Offset = "0x20")]
	private int m_Blocked;

	[Token(Token = "0x6000D46")]
	[Address(RVA = "0x1B71A60", Offset = "0x1B6DA60", Length = "0xAC")]
	public void Set(ref BlockParticipantOptions other)
	{
	}

	[Token(Token = "0x6000D47")]
	[Address(RVA = "0x1B71B0C", Offset = "0x1B6DB0C", Length = "0x70")]
	public void Dispose()
	{
	}
}
