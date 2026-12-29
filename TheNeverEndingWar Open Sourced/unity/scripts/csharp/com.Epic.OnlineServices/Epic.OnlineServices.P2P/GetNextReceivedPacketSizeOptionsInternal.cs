using System;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[StructLayout((LayoutKind)0, Pack = 8, Size = 24)]
[Token(Token = "0x2000853")]
internal struct GetNextReceivedPacketSizeOptionsInternal : ISettable<GetNextReceivedPacketSizeOptions>, IDisposable
{
	[Token(Token = "0x400173C")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400173D")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400173E")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
	private IntPtr m_RequestedChannel;

	[Token(Token = "0x60022A1")]
	[Address(RVA = "0x1BCCAA8", Offset = "0x1BC8AA8", Length = "0x94")]
	public void Set(ref GetNextReceivedPacketSizeOptions other)
	{
	}

	[Token(Token = "0x60022A2")]
	[Address(RVA = "0x1BCCB3C", Offset = "0x1BC8B3C", Length = "0xCC")]
	public void Set(ref GetNextReceivedPacketSizeOptions? other)
	{
	}

	[Token(Token = "0x60022A3")]
	[Address(RVA = "0x1BCCC08", Offset = "0x1BC8C08", Length = "0x64")]
	public void Dispose()
	{
	}
}
