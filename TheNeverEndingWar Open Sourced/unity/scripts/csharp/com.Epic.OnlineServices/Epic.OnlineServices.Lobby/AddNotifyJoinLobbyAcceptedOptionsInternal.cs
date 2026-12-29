using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003D7")]
internal struct AddNotifyJoinLobbyAcceptedOptionsInternal : ISettable<AddNotifyJoinLobbyAcceptedOptions>, IDisposable
{
	[Token(Token = "0x4000B0E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600114E")]
	[Address(RVA = "0x1B83E7C", Offset = "0x1B7FE7C", Length = "0xC")]
	public void Set(ref AddNotifyJoinLobbyAcceptedOptions other)
	{
	}

	[Token(Token = "0x600114F")]
	[Address(RVA = "0x1B83E88", Offset = "0x1B7FE88", Length = "0x4")]
	public void Dispose()
	{
	}
}
