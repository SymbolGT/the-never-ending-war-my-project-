using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000407")]
internal struct GetRTCRoomNameOptionsInternal : ISettable<GetRTCRoomNameOptions>, IDisposable
{
	[Token(Token = "0x4000B7E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B7F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000B80")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x60011E3")]
	[Address(RVA = "0x1B85508", Offset = "0x1B81508", Length = "0x8C")]
	public void Set(ref GetRTCRoomNameOptions other)
	{
	}

	[Token(Token = "0x60011E4")]
	[Address(RVA = "0x1B85594", Offset = "0x1B81594", Length = "0x64")]
	public void Dispose()
	{
	}
}
