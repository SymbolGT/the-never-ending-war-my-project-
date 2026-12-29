using System;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[StructLayout((LayoutKind)0, Pack = 8, Size = 32)]
[Token(Token = "0x2000856")]
internal struct ReceivePacketOptionsInternal(ref ReceivePacketOptions other) : IDisposable
{
	[Token(Token = "0x400175B")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_ApiVersion = 0;

	[Token(Token = "0x400175C")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId = (IntPtr)0;

	[Token(Token = "0x400175D")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
	private uint m_MaxDataSizeBytes = 0u;

	[Token(Token = "0x400175E")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
	public IntPtr m_RequestedChannel = (IntPtr)0;

	[Token(Token = "0x60022C6")]
	[Address(RVA = "0x1BCF1F0", Offset = "0x1BCB1F0", Length = "0x64")]
	public void Dispose()
	{
	}
}
