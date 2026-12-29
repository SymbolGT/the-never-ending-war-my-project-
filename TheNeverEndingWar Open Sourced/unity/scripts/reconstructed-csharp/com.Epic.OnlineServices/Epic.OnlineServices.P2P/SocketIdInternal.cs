using System;
using System.Runtime.CompilerServices;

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
		other.m_CacheValid = false;
		other.m_AllBytes = null;
		Helper.Get(m_SocketName, out Utf8String to);
		string socketName = to;
		other.SocketName = socketName;
	}

	[Token(Token = "0x60023D5")]
	[Address(RVA = "0x1BD234C", Offset = "0x1BCE34C", Length = "0xE0")]
	public void Set(ref SocketId other)
	{
		m_ApiVersion = 1;
		string socketName = other.SocketName;
		Utf8String utf8String = socketName;
		Helper.Set(utf8String, ref System.Runtime.CompilerServices.Unsafe.As<SocketIdInternal, byte[]>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)), 33);
	}

	[Token(Token = "0x60023D6")]
	[Address(RVA = "0x1BD242C", Offset = "0x1BCE42C", Length = "0x4")]
	public void Dispose()
	{
	}
}
