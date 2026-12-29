using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002C9")]
internal struct AddNotifyRoomStatisticsUpdatedOptionsInternal : ISettable<AddNotifyRoomStatisticsUpdatedOptions>, IDisposable
{
	[Token(Token = "0x4000836")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000837")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000838")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x6000D2C")]
	[Address(RVA = "0x1B71768", Offset = "0x1B6D768", Length = "0x8C")]
	public void Set(ref AddNotifyRoomStatisticsUpdatedOptions other)
	{
	}

	[Token(Token = "0x6000D2D")]
	[Address(RVA = "0x1B717F4", Offset = "0x1B6D7F4", Length = "0x64")]
	public void Dispose()
	{
	}
}
