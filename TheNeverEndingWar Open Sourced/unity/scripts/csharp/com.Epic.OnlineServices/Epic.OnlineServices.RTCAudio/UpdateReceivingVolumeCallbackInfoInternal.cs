using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200029B")]
internal struct UpdateReceivingVolumeCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateReceivingVolumeCallbackInfo>
{
	[Token(Token = "0x40007B6")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40007B7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40007B8")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40007B9")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40007BA")]
	[FieldOffset(Offset = "0x20")]
	private float m_Volume;

	[Token(Token = "0x17000278")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000C74")]
		[Address(RVA = "0x1B6EF94", Offset = "0x1B6AF94", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000C75")]
	[Address(RVA = "0x1B6EF9C", Offset = "0x1B6AF9C", Length = "0x100")]
	public void Get(out UpdateReceivingVolumeCallbackInfo other)
	{
		other = default;
	}
}
