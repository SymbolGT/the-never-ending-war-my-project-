using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002D1")]
internal struct JoinRoomCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinRoomCallbackInfo>
{
	[Token(Token = "0x400085B")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400085C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400085D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400085E")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_RoomName;

	[Token(Token = "0x400085F")]
	[FieldOffset(Offset = "0x20")]
	private uint m_RoomOptionsCount;

	[Token(Token = "0x4000860")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_RoomOptions;

	[Token(Token = "0x170002C9")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000D60")]
		[Address(RVA = "0x1B71D58", Offset = "0x1B6DD58", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000D61")]
	[Address(RVA = "0x1B71D60", Offset = "0x1B6DD60", Length = "0x134")]
	public void Get(out JoinRoomCallbackInfo other)
	{
		other = default;
	}
}
