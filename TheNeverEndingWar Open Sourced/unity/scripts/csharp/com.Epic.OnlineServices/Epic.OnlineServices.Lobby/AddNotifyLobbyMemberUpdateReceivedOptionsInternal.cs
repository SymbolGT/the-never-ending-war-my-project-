using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003E3")]
internal struct AddNotifyLobbyMemberUpdateReceivedOptionsInternal : ISettable<AddNotifyLobbyMemberUpdateReceivedOptions>, IDisposable
{
	[Token(Token = "0x4000B14")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600115A")]
	[Address(RVA = "0x1B83EDC", Offset = "0x1B7FEDC", Length = "0xC")]
	public void Set(ref AddNotifyLobbyMemberUpdateReceivedOptions other)
	{
	}

	[Token(Token = "0x600115B")]
	[Address(RVA = "0x1B83EE8", Offset = "0x1B7FEE8", Length = "0x4")]
	public void Dispose()
	{
	}
}
