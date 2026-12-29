using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200046D")]
internal struct LobbySearchFindOptionsInternal : ISettable<LobbySearchFindOptions>, IDisposable
{
	[Token(Token = "0x4000CED")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CEE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x600139C")]
	[Address(RVA = "0x1B8DB90", Offset = "0x1B89B90", Length = "0x7C")]
	public void Set(ref LobbySearchFindOptions other)
	{
	}

	[Token(Token = "0x600139D")]
	[Address(RVA = "0x1B8E3D8", Offset = "0x1B8A3D8", Length = "0x58")]
	public void Dispose()
	{
	}
}
