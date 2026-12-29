using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000866")]
internal struct ClearPacketQueueOptionsInternal : ISettable<ClearPacketQueueOptions>, IDisposable
{
	[Token(Token = "0x4001791")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001792")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001793")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RemoteUserId;

	[Token(Token = "0x4001794")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SocketId;

	[Token(Token = "0x6002301")]
	[Address(RVA = "0x1BCE184", Offset = "0x1BCA184", Length = "0xCC")]
	public unsafe void Set(ref ClearPacketQueueOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<ClearPacketQueueOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.RemoteUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<ClearPacketQueueOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		object obj = default;
		Helper.Set<SocketId, SocketIdInternal>((SocketId?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<ClearPacketQueueOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}

	[Token(Token = "0x6002302")]
	[Address(RVA = "0x1BCFDF8", Offset = "0x1BCBDF8", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ClearPacketQueueOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ClearPacketQueueOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ClearPacketQueueOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
