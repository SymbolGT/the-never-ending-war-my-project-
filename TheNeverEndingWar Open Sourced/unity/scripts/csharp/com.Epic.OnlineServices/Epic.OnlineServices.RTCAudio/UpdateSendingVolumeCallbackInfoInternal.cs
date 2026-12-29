using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x20002A3")]
internal struct UpdateSendingVolumeCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateSendingVolumeCallbackInfo>
{
	[Token(Token = "0x40007D8")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40007D9")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40007DA")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40007DB")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40007DC")]
	[FieldOffset(Offset = "0x20")]
	private float m_Volume;

	[Token(Token = "0x1700028A")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000CA0")]
		[Address(RVA = "0x1B6F4EC", Offset = "0x1B6B4EC", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000CA1")]
	[Address(RVA = "0x1B6F4F4", Offset = "0x1B6B4F4", Length = "0x100")]
	public void Get(out UpdateSendingVolumeCallbackInfo other)
	{
		other = default;
	}
}
