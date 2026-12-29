using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200029F")]
internal struct UpdateSendingCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateSendingCallbackInfo>
{
	[Token(Token = "0x40007C7")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40007C8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40007C9")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40007CA")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40007CB")]
	[FieldOffset(Offset = "0x20")]
	private RTCAudioStatus m_AudioStatus;

	[Token(Token = "0x17000281")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000C8A")]
		[Address(RVA = "0x1B6F240", Offset = "0x1B6B240", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000C8B")]
	[Address(RVA = "0x1B6F248", Offset = "0x1B6B248", Length = "0x100")]
	public void Get(out UpdateSendingCallbackInfo other)
	{
		other = default;
	}
}
