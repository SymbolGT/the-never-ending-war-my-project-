using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000417")]
internal struct JoinLobbyOptionsInternal : ISettable<JoinLobbyOptions>, IDisposable
{
	[Token(Token = "0x4000BBC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000BBD")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyDetailsHandle;

	[Token(Token = "0x4000BBE")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000BBF")]
	[FieldOffset(Offset = "0x18")]
	private int m_PresenceEnabled;

	[Token(Token = "0x4000BC0")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_LocalRTCOptions;

	[Token(Token = "0x4000BC1")]
	[FieldOffset(Offset = "0x28")]
	private int m_CrossplayOptOut;

	[Token(Token = "0x4000BC2")]
	[FieldOffset(Offset = "0x2C")]
	private LobbyRTCRoomJoinActionType m_RTCRoomJoinActionType;

	[Token(Token = "0x6001239")]
	[Address(RVA = "0x1B85F78", Offset = "0x1B81F78", Length = "0xF4")]
	public void Set(ref JoinLobbyOptions other)
	{
	}

	[Token(Token = "0x600123A")]
	[Address(RVA = "0x1B8606C", Offset = "0x1B8206C", Length = "0x70")]
	public void Dispose()
	{
	}
}
