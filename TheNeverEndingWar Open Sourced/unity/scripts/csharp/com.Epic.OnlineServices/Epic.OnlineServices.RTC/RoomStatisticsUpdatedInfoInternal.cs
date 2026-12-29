using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002F9")]
internal struct RoomStatisticsUpdatedInfoInternal : ICallbackInfoInternal, IGettable<RoomStatisticsUpdatedInfo>
{
	[Token(Token = "0x40008C1")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40008C2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40008C3")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40008C4")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Statistic;

	[Token(Token = "0x170002F4")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000E0D")]
		[Address(RVA = "0x1B7585C", Offset = "0x1B7185C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000E0E")]
	[Address(RVA = "0x1B75864", Offset = "0x1B71864", Length = "0x110")]
	public void Get(out RoomStatisticsUpdatedInfo other)
	{
		other = default;
	}
}
