using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x20008A2")]
internal struct SocketIdInternal : IGettable<SocketId>, ISettable<SocketId>, IDisposable
{
	[Token(Token = "0x4001826")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001827")]
	[FieldOffset(Offset = "0x8")]
	private byte[] m_SocketName;

	[Token(Token = "0x60023D4")]
	[Address(RVA = "0x1BD2264", Offset = "0x1BCE264", Length = "0xE8")]
	public void Get(out SocketId other)
	{
		other = default;
	}

	[Token(Token = "0x60023D5")]
	[Address(RVA = "0x1BD234C", Offset = "0x1BCE34C", Length = "0xE0")]
	public void Set(ref SocketId other)
	{
	}

	[Token(Token = "0x60023D6")]
	[Address(RVA = "0x1BD242C", Offset = "0x1BCE42C", Length = "0x4")]
	public void Dispose()
	{
	}
}
