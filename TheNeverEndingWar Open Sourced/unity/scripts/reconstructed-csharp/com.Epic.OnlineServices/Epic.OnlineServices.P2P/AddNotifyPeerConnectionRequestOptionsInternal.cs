using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000864")]
internal struct AddNotifyPeerConnectionRequestOptionsInternal : ISettable<AddNotifyPeerConnectionRequestOptions>, IDisposable
{
	[Token(Token = "0x400178B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400178C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400178D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SocketId;

	[Token(Token = "0x60022F9")]
	[Address(RVA = "0x1BCDF70", Offset = "0x1BC9F70", Length = "0xC0")]
	public unsafe void Set(ref AddNotifyPeerConnectionRequestOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyPeerConnectionRequestOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		object obj = default;
		Helper.Set<SocketId, SocketIdInternal>((SocketId?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyPeerConnectionRequestOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x60022FA")]
	[Address(RVA = "0x1BCFD3C", Offset = "0x1BCBD3C", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyPeerConnectionRequestOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyPeerConnectionRequestOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
