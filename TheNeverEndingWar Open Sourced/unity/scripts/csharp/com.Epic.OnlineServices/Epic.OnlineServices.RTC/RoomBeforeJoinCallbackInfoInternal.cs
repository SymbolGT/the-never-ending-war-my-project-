using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002F7")]
internal struct RoomBeforeJoinCallbackInfoInternal : ICallbackInfoInternal, IGettable<RoomBeforeJoinCallbackInfo>
{
	[Token(Token = "0x40008BA")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40008BB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40008BC")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x170002EF")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000E01")]
		[Address(RVA = "0x1B75718", Offset = "0x1B71718", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000E02")]
	[Address(RVA = "0x1B75720", Offset = "0x1B71720", Length = "0xEC")]
	public void Get(out RoomBeforeJoinCallbackInfo other)
	{
		other = default;
	}
}
