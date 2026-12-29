using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200045C")]
internal struct LobbyModificationSetAllowedPlatformIdsOptionsInternal : ISettable<LobbyModificationSetAllowedPlatformIdsOptions>, IDisposable
{
	[Token(Token = "0x4000CCF")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CD0")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AllowedPlatformIds;

	[Token(Token = "0x4000CD1")]
	[FieldOffset(Offset = "0x10")]
	private uint m_AllowedPlatformIdsCount;

	[Token(Token = "0x6001371")]
	[Address(RVA = "0x1B8D1EC", Offset = "0x1B891EC", Length = "0x98")]
	public void Set(ref LobbyModificationSetAllowedPlatformIdsOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.AllowedPlatformIds__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LobbyModificationSetAllowedPlatformIdsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)), out System.Runtime.CompilerServices.Unsafe.As<LobbyModificationSetAllowedPlatformIdsOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)), false);
	}

	[Token(Token = "0x6001372")]
	[Address(RVA = "0x1B8D820", Offset = "0x1B89820", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LobbyModificationSetAllowedPlatformIdsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
