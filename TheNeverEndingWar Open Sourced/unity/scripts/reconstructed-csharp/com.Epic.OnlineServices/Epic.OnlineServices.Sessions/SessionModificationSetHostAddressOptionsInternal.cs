using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200019A")]
internal struct SessionModificationSetHostAddressOptionsInternal : ISettable<SessionModificationSetHostAddressOptions>, IDisposable
{
	[Token(Token = "0x400052F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000530")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_HostAddress;

	[Token(Token = "0x60008A1")]
	[Address(RVA = "0x1B5C90C", Offset = "0x1B5890C", Length = "0x7C")]
	public void Set(ref SessionModificationSetHostAddressOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.HostAddress__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SessionModificationSetHostAddressOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x60008A2")]
	[Address(RVA = "0x1B5CEF0", Offset = "0x1B58EF0", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SessionModificationSetHostAddressOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
