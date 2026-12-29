using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000419")]
internal struct JoinRTCRoomCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinRTCRoomCallbackInfo>
{
	[Token(Token = "0x4000BC6")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000BC7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000BC8")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x1700042F")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001243")]
		[Address(RVA = "0x1B86134", Offset = "0x1B82134", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001244")]
	[Address(RVA = "0x1B8613C", Offset = "0x1B8213C", Length = "0xC0")]
	public void Get(out JoinRTCRoomCallbackInfo other)
	{
		other = default;
	}
}
