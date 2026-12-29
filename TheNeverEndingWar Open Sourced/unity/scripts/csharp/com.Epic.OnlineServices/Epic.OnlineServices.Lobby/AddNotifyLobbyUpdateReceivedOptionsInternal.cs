using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003E5")]
internal struct AddNotifyLobbyUpdateReceivedOptionsInternal : ISettable<AddNotifyLobbyUpdateReceivedOptions>, IDisposable
{
	[Token(Token = "0x4000B15")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600115C")]
	[Address(RVA = "0x1B83EEC", Offset = "0x1B7FEEC", Length = "0xC")]
	public void Set(ref AddNotifyLobbyUpdateReceivedOptions other)
	{
	}

	[Token(Token = "0x600115D")]
	[Address(RVA = "0x1B83EF8", Offset = "0x1B7FEF8", Length = "0x4")]
	public void Dispose()
	{
	}
}
