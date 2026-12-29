using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002FB")]
internal struct SetRoomSettingOptionsInternal : ISettable<SetRoomSettingOptions>, IDisposable
{
	[Token(Token = "0x40008C9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40008CA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40008CB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40008CC")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SettingName;

	[Token(Token = "0x40008CD")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_SettingValue;

	[Token(Token = "0x6000E17")]
	[Address(RVA = "0x1B75500", Offset = "0x1B71500", Length = "0xAC")]
	public void Set(ref SetRoomSettingOptions other)
	{
	}

	[Token(Token = "0x6000E18")]
	[Address(RVA = "0x1B759B4", Offset = "0x1B719B4", Length = "0x7C")]
	public void Dispose()
	{
	}
}
