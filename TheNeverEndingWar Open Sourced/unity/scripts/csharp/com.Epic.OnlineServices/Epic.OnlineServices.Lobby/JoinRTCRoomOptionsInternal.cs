using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200041B")]
internal struct JoinRTCRoomOptionsInternal : ISettable<JoinRTCRoomOptions>, IDisposable
{
	[Token(Token = "0x4000BCC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000BCD")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000BCE")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000BCF")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_LocalRTCOptions;

	[Token(Token = "0x600124B")]
	[Address(RVA = "0x1B86244", Offset = "0x1B82244", Length = "0xCC")]
	public void Set(ref JoinRTCRoomOptions other)
	{
	}

	[Token(Token = "0x600124C")]
	[Address(RVA = "0x1B86310", Offset = "0x1B82310", Length = "0x70")]
	public void Dispose()
	{
	}
}
