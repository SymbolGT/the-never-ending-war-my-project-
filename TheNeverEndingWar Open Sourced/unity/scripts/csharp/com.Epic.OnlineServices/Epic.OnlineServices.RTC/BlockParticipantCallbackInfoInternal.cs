using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002CB")]
internal struct BlockParticipantCallbackInfoInternal : ICallbackInfoInternal, IGettable<BlockParticipantCallbackInfo>
{
	[Token(Token = "0x400083F")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000840")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000841")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000842")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000843")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x4000844")]
	[FieldOffset(Offset = "0x28")]
	private int m_Blocked;

	[Token(Token = "0x170002BA")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000D3C")]
		[Address(RVA = "0x1B718E0", Offset = "0x1B6D8E0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000D3D")]
	[Address(RVA = "0x1B718E8", Offset = "0x1B6D8E8", Length = "0x138")]
	public void Get(out BlockParticipantCallbackInfo other)
	{
		other = default;
	}
}
