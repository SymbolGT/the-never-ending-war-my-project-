using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003DB")]
internal struct AddNotifyLobbyInviteAcceptedOptionsInternal : ISettable<AddNotifyLobbyInviteAcceptedOptions>, IDisposable
{
	[Token(Token = "0x4000B10")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001152")]
	[Address(RVA = "0x1B83E9C", Offset = "0x1B7FE9C", Length = "0xC")]
	public void Set(ref AddNotifyLobbyInviteAcceptedOptions other)
	{
	}

	[Token(Token = "0x6001153")]
	[Address(RVA = "0x1B83EA8", Offset = "0x1B7FEA8", Length = "0x4")]
	public void Dispose()
	{
	}
}
