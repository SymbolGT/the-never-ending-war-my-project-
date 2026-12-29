using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x2000204")]
internal struct UpdateSendingCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateSendingCallbackInfo>
{
	[Token(Token = "0x4000666")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000667")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000668")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000669")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_RoomName;

	[Token(Token = "0x400066A")]
	[FieldOffset(Offset = "0x20")]
	private int m_DataEnabled;

	[Token(Token = "0x170001E3")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000A3F")]
		[Address(RVA = "0x1B64FA0", Offset = "0x1B60FA0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000A40")]
	[Address(RVA = "0x1B64FA8", Offset = "0x1B60FA8", Length = "0x114")]
	public void Get(out UpdateSendingCallbackInfo other)
	{
		other = default;
	}
}
