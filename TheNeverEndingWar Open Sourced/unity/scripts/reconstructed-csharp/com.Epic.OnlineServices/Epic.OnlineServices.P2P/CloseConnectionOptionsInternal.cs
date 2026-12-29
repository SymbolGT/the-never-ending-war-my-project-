using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000868")]
internal struct CloseConnectionOptionsInternal : ISettable<CloseConnectionOptions>, IDisposable
{
	[Token(Token = "0x4001798")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001799")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400179A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RemoteUserId;

	[Token(Token = "0x400179B")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SocketId;

	[Token(Token = "0x6002309")]
	[Address(RVA = "0x1BCE2F0", Offset = "0x1BCA2F0", Length = "0xCC")]
	public unsafe void Set(ref CloseConnectionOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CloseConnectionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.RemoteUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CloseConnectionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		object obj = default;
		Helper.Set<SocketId, SocketIdInternal>((SocketId?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<CloseConnectionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}

	[Token(Token = "0x600230A")]
	[Address(RVA = "0x1BCFEC0", Offset = "0x1BCBEC0", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CloseConnectionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CloseConnectionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CloseConnectionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
