using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000862")]
internal struct AddNotifyPeerConnectionInterruptedOptionsInternal : ISettable<AddNotifyPeerConnectionInterruptedOptions>, IDisposable
{
	[Token(Token = "0x4001786")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001787")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001788")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SocketId;

	[Token(Token = "0x60022F3")]
	[Address(RVA = "0x1BCDC60", Offset = "0x1BC9C60", Length = "0xC0")]
	public unsafe void Set(ref AddNotifyPeerConnectionInterruptedOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyPeerConnectionInterruptedOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		object obj = default;
		Helper.Set<SocketId, SocketIdInternal>((SocketId?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyPeerConnectionInterruptedOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x60022F4")]
	[Address(RVA = "0x1BCFC88", Offset = "0x1BCBC88", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyPeerConnectionInterruptedOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyPeerConnectionInterruptedOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
