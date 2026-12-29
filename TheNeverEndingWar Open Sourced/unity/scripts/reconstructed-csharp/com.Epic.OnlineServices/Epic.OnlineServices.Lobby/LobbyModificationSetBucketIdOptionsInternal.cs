using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200045E")]
internal struct LobbyModificationSetBucketIdOptionsInternal : ISettable<LobbyModificationSetBucketIdOptions>, IDisposable
{
	[Token(Token = "0x4000CD3")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CD4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_BucketId;

	[Token(Token = "0x6001375")]
	[Address(RVA = "0x1B8D320", Offset = "0x1B89320", Length = "0x7C")]
	public void Set(ref LobbyModificationSetBucketIdOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.BucketId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LobbyModificationSetBucketIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6001376")]
	[Address(RVA = "0x1B8D888", Offset = "0x1B89888", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LobbyModificationSetBucketIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
