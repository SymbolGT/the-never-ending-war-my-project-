using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000413")]
internal struct JoinLobbyByIdOptionsInternal : ISettable<JoinLobbyByIdOptions>, IDisposable
{
	[Token(Token = "0x4000BA9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000BAA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000BAB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000BAC")]
	[FieldOffset(Offset = "0x18")]
	private int m_PresenceEnabled;

	[Token(Token = "0x4000BAD")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_LocalRTCOptions;

	[Token(Token = "0x4000BAE")]
	[FieldOffset(Offset = "0x28")]
	private int m_CrossplayOptOut;

	[Token(Token = "0x4000BAF")]
	[FieldOffset(Offset = "0x2C")]
	private LobbyRTCRoomJoinActionType m_RTCRoomJoinActionType;

	[Token(Token = "0x6001221")]
	[Address(RVA = "0x1B85C7C", Offset = "0x1B81C7C", Length = "0xF4")]
	public void Set(ref JoinLobbyByIdOptions other)
	{
	}

	[Token(Token = "0x6001222")]
	[Address(RVA = "0x1B85D70", Offset = "0x1B81D70", Length = "0x70")]
	public void Dispose()
	{
	}
}
