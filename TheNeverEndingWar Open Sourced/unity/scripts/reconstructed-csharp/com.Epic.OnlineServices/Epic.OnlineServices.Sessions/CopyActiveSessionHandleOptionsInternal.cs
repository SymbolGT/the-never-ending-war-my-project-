using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000113")]
internal struct CopyActiveSessionHandleOptionsInternal : ISettable<CopyActiveSessionHandleOptions>, IDisposable
{
	[Token(Token = "0x4000429")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400042A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x60006C1")]
	[Address(RVA = "0x1B552D4", Offset = "0x1B512D4", Length = "0x78")]
	public void Set(ref CopyActiveSessionHandleOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.SessionName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyActiveSessionHandleOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x60006C2")]
	[Address(RVA = "0x1B5534C", Offset = "0x1B5134C", Length = "0x54")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyActiveSessionHandleOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
