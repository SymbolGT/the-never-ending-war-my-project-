using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003DD")]
internal struct AddNotifyLobbyInviteReceivedOptionsInternal : ISettable<AddNotifyLobbyInviteReceivedOptions>, IDisposable
{
	[Token(Token = "0x4000B11")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001154")]
	[Address(RVA = "0x1B83EAC", Offset = "0x1B7FEAC", Length = "0xC")]
	public void Set(ref AddNotifyLobbyInviteReceivedOptions other)
	{
	}

	[Token(Token = "0x6001155")]
	[Address(RVA = "0x1B83EB8", Offset = "0x1B7FEB8", Length = "0x4")]
	public void Dispose()
	{
	}
}
