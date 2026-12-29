using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004D4")]
internal struct RTCRoomConnectionChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RTCRoomConnectionChangedCallbackInfo>
{
	[Token(Token = "0x4000D49")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000D4A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000D4B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000D4C")]
	[FieldOffset(Offset = "0x18")]
	private int m_IsConnected;

	[Token(Token = "0x4000D4D")]
	[FieldOffset(Offset = "0x1C")]
	private Result m_DisconnectReason;

	[Token(Token = "0x170004C7")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60014F6")]
		[Address(RVA = "0x1B94C20", Offset = "0x1B90C20", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60014F7")]
	[Address(RVA = "0x1B94C28", Offset = "0x1B90C28", Length = "0x110")]
	public void Get(out RTCRoomConnectionChangedCallbackInfo other)
	{
		other = default;
	}
}
