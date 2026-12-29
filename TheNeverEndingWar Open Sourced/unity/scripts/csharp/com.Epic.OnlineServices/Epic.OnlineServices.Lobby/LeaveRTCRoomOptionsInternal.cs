using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000429")]
internal struct LeaveRTCRoomOptionsInternal : ISettable<LeaveRTCRoomOptions>, IDisposable
{
	[Token(Token = "0x4000BF6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000BF7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000BF8")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6001287")]
	[Address(RVA = "0x1B86A80", Offset = "0x1B82A80", Length = "0x8C")]
	public void Set(ref LeaveRTCRoomOptions other)
	{
	}

	[Token(Token = "0x6001288")]
	[Address(RVA = "0x1B86B0C", Offset = "0x1B82B0C", Length = "0x64")]
	public void Dispose()
	{
	}
}
