using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003DF")]
internal struct AddNotifyLobbyInviteRejectedOptionsInternal : ISettable<AddNotifyLobbyInviteRejectedOptions>, IDisposable
{
	[Token(Token = "0x4000B12")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001156")]
	[Address(RVA = "0x1B83EBC", Offset = "0x1B7FEBC", Length = "0xC")]
	public void Set(ref AddNotifyLobbyInviteRejectedOptions other)
	{
	}

	[Token(Token = "0x6001157")]
	[Address(RVA = "0x1B83EC8", Offset = "0x1B7FEC8", Length = "0x4")]
	public void Dispose()
	{
	}
}
