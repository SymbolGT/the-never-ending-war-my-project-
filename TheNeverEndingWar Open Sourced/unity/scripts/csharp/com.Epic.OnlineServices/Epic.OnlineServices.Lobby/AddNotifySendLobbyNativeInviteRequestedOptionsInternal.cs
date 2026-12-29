using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003E9")]
internal struct AddNotifySendLobbyNativeInviteRequestedOptionsInternal : ISettable<AddNotifySendLobbyNativeInviteRequestedOptions>, IDisposable
{
	[Token(Token = "0x4000B1B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001164")]
	[Address(RVA = "0x1B8400C", Offset = "0x1B8000C", Length = "0xC")]
	public void Set(ref AddNotifySendLobbyNativeInviteRequestedOptions other)
	{
	}

	[Token(Token = "0x6001165")]
	[Address(RVA = "0x1B84018", Offset = "0x1B80018", Length = "0x4")]
	public void Dispose()
	{
	}
}
