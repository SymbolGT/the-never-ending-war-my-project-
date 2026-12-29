using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003F1")]
internal struct CopyLobbyDetailsHandleByInviteIdOptionsInternal : ISettable<CopyLobbyDetailsHandleByInviteIdOptions>, IDisposable
{
	[Token(Token = "0x4000B31")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B32")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_InviteId;

	[Token(Token = "0x6001185")]
	[Address(RVA = "0x1B84950", Offset = "0x1B80950", Length = "0x7C")]
	public void Set(ref CopyLobbyDetailsHandleByInviteIdOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.InviteId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyLobbyDetailsHandleByInviteIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6001186")]
	[Address(RVA = "0x1B849CC", Offset = "0x1B809CC", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyLobbyDetailsHandleByInviteIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
