using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003FF")]
internal struct DestroyLobbyOptionsInternal : ISettable<DestroyLobbyOptions>, IDisposable
{
	[Token(Token = "0x4000B6C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B6D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000B6E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x60011CD")]
	[Address(RVA = "0x1B85104", Offset = "0x1B81104", Length = "0x8C")]
	public void Set(ref DestroyLobbyOptions other)
	{
	}

	[Token(Token = "0x60011CE")]
	[Address(RVA = "0x1B85190", Offset = "0x1B81190", Length = "0x64")]
	public void Dispose()
	{
	}
}
