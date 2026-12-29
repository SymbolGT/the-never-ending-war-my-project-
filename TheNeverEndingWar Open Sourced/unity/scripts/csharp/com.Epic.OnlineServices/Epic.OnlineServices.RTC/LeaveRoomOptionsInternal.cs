using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002D8")]
internal struct LeaveRoomOptionsInternal : ISettable<LeaveRoomOptions>, IDisposable
{
	[Token(Token = "0x4000882")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000883")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000884")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x6000D84")]
	[Address(RVA = "0x1B72204", Offset = "0x1B6E204", Length = "0x8C")]
	public void Set(ref LeaveRoomOptions other)
	{
	}

	[Token(Token = "0x6000D85")]
	[Address(RVA = "0x1B72290", Offset = "0x1B6E290", Length = "0x64")]
	public void Dispose()
	{
	}
}
