using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003F5")]
internal struct CopyLobbyDetailsHandleOptionsInternal : ISettable<CopyLobbyDetailsHandleOptions>, IDisposable
{
	[Token(Token = "0x4000B38")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B39")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000B3A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x600118F")]
	[Address(RVA = "0x1B84A6C", Offset = "0x1B80A6C", Length = "0x8C")]
	public void Set(ref CopyLobbyDetailsHandleOptions other)
	{
	}

	[Token(Token = "0x6001190")]
	[Address(RVA = "0x1B84AF8", Offset = "0x1B80AF8", Length = "0x64")]
	public void Dispose()
	{
	}
}
