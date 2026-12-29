using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200086A")]
internal struct CloseConnectionsOptionsInternal : ISettable<CloseConnectionsOptions>, IDisposable
{
	[Token(Token = "0x400179E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400179F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40017A0")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SocketId;

	[Token(Token = "0x600230F")]
	[Address(RVA = "0x1BCE45C", Offset = "0x1BCA45C", Length = "0xC0")]
	public void Set(ref CloseConnectionsOptions other)
	{
	}

	[Token(Token = "0x6002310")]
	[Address(RVA = "0x1BCFF80", Offset = "0x1BCBF80", Length = "0x64")]
	public void Dispose()
	{
	}
}
