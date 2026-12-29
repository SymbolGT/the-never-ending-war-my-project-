using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000427")]
internal struct LeaveRTCRoomCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveRTCRoomCallbackInfo>
{
	[Token(Token = "0x4000BF1")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000BF2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000BF3")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x17000447")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001281")]
		[Address(RVA = "0x1B86998", Offset = "0x1B82998", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001282")]
	[Address(RVA = "0x1B869A0", Offset = "0x1B829A0", Length = "0xC0")]
	public void Get(out LeaveRTCRoomCallbackInfo other)
	{
		other = default;
	}
}
