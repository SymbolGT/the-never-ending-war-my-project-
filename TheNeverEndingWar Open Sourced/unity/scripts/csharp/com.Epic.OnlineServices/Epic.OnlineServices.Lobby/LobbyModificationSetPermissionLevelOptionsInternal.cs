using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000464")]
internal struct LobbyModificationSetPermissionLevelOptionsInternal : ISettable<LobbyModificationSetPermissionLevelOptions>, IDisposable
{
	[Token(Token = "0x4000CDC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CDD")]
	[FieldOffset(Offset = "0x4")]
	private LobbyPermissionLevel m_PermissionLevel;

	[Token(Token = "0x6001381")]
	[Address(RVA = "0x1B8D5FC", Offset = "0x1B895FC", Length = "0x14")]
	public void Set(ref LobbyModificationSetPermissionLevelOptions other)
	{
	}

	[Token(Token = "0x6001382")]
	[Address(RVA = "0x1B8D918", Offset = "0x1B89918", Length = "0x4")]
	public void Dispose()
	{
	}
}
