using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P;

[StructLayout((LayoutKind)0, Pack = 8, Size = 32)]
[Token(Token = "0x2000856")]
internal struct ReceivePacketOptionsInternal : IDisposable
{
	[Token(Token = "0x400175B")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_ApiVersion = 2;

	[Token(Token = "0x400175C")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400175D")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
	private uint m_MaxDataSizeBytes;

	[Token(Token = "0x400175E")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
	public IntPtr m_RequestedChannel = (IntPtr)0;

	[Token(Token = "0x60022C5")]
	[Address(RVA = "0x1BCCFC0", Offset = "0x1BC8FC0", Length = "0xA0")]
	public ReceivePacketOptionsInternal(ref ReceivePacketOptions other)
	{
		byte? requestedChannel = other.RequestedChannel;
		object obj = (Nullable)requestedChannel & 0xFF;
		if (obj != null)
		{
			IntPtr requestedChannel2 = Helper.AddPinnedBuffer(other.m_RequestedChannel);
			m_RequestedChannel = requestedChannel2;
		}
		ProductUserId productUserId = other.LocalUserId__BackingField;
		m_LocalUserId = ((Handle)productUserId).InnerHandle__BackingField;
		m_MaxDataSizeBytes = other.MaxDataSizeBytes__BackingField;
	}

	[Token(Token = "0x60022C6")]
	[Address(RVA = "0x1BCF1F0", Offset = "0x1BCB1F0", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ReceivePacketOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ReceivePacketOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
