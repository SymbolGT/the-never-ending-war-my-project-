using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200085A")]
internal struct AcceptConnectionOptionsInternal : ISettable<AcceptConnectionOptions>, IDisposable
{
	[Token(Token = "0x4001775")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001776")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001777")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RemoteUserId;

	[Token(Token = "0x4001778")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SocketId;

	[Token(Token = "0x60022DF")]
	[Address(RVA = "0x1BCD190", Offset = "0x1BC9190", Length = "0xCC")]
	public void Set(ref AcceptConnectionOptions other)
	{
	}

	[Token(Token = "0x60022E0")]
	[Address(RVA = "0x1BCFA5C", Offset = "0x1BCBA5C", Length = "0x70")]
	public void Dispose()
	{
	}
}
