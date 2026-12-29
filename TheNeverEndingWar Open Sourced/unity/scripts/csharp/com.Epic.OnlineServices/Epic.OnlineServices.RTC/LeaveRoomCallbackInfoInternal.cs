using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002D6")]
internal struct LeaveRoomCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveRoomCallbackInfo>
{
	[Token(Token = "0x400087C")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400087D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400087E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400087F")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_RoomName;

	[Token(Token = "0x170002D6")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000D7E")]
		[Address(RVA = "0x1B720E8", Offset = "0x1B6E0E8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000D7F")]
	[Address(RVA = "0x1B720F0", Offset = "0x1B6E0F0", Length = "0xF4")]
	public void Get(out LeaveRoomCallbackInfo other)
	{
		other = default;
	}
}
