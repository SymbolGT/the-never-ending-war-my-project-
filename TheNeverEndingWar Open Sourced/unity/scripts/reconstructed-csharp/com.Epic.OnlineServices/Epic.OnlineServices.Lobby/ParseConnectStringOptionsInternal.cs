using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004CA")]
internal struct ParseConnectStringOptionsInternal : ISettable<ParseConnectStringOptions>, IDisposable
{
	[Token(Token = "0x4000D2C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000D2D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ConnectString;

	[Token(Token = "0x60014C8")]
	[Address(RVA = "0x1B8AFD8", Offset = "0x1B86FD8", Length = "0x7C")]
	public void Set(ref ParseConnectStringOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.ConnectString__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<ParseConnectStringOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x60014C9")]
	[Address(RVA = "0x1B9480C", Offset = "0x1B9080C", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ParseConnectStringOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
