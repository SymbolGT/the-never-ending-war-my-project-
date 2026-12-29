using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004E2")]
internal struct UpdateLobbyModificationOptionsInternal : ISettable<UpdateLobbyModificationOptions>, IDisposable
{
	[Token(Token = "0x4000D7A")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000D7B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000D7C")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x6001538")]
	[Address(RVA = "0x1B8C370", Offset = "0x1B88370", Length = "0x8C")]
	public void Set(ref UpdateLobbyModificationOptions other)
	{
	}

	[Token(Token = "0x6001539")]
	[Address(RVA = "0x1B95390", Offset = "0x1B91390", Length = "0x64")]
	public void Dispose()
	{
	}
}
