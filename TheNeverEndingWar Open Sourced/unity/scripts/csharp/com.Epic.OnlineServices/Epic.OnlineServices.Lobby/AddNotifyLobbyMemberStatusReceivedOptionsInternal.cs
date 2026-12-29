using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003E1")]
internal struct AddNotifyLobbyMemberStatusReceivedOptionsInternal : ISettable<AddNotifyLobbyMemberStatusReceivedOptions>, IDisposable
{
	[Token(Token = "0x4000B13")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001158")]
	[Address(RVA = "0x1B83ECC", Offset = "0x1B7FECC", Length = "0xC")]
	public void Set(ref AddNotifyLobbyMemberStatusReceivedOptions other)
	{
	}

	[Token(Token = "0x6001159")]
	[Address(RVA = "0x1B83ED8", Offset = "0x1B7FED8", Length = "0x4")]
	public void Dispose()
	{
	}
}
