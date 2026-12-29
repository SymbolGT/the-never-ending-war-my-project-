using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200040D")]
internal struct IsRTCRoomConnectedOptionsInternal : ISettable<IsRTCRoomConnectedOptions>, IDisposable
{
	[Token(Token = "0x4000B94")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B95")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000B96")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x60011FF")]
	[Address(RVA = "0x1B858D8", Offset = "0x1B818D8", Length = "0x8C")]
	public void Set(ref IsRTCRoomConnectedOptions other)
	{
	}

	[Token(Token = "0x6001200")]
	[Address(RVA = "0x1B85964", Offset = "0x1B81964", Length = "0x64")]
	public void Dispose()
	{
	}
}
