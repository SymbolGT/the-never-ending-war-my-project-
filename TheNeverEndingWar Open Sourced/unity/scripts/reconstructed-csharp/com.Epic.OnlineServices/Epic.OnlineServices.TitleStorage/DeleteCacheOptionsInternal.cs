using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000B6")]
internal struct DeleteCacheOptionsInternal : ISettable<DeleteCacheOptions>, IDisposable
{
	[Token(Token = "0x400034E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400034F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x600056C")]
	[Address(RVA = "0x1B4F9A4", Offset = "0x1B4B9A4", Length = "0x78")]
	public void Set(ref DeleteCacheOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<DeleteCacheOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x600056D")]
	[Address(RVA = "0x1B4FA1C", Offset = "0x1B4BA1C", Length = "0x54")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<DeleteCacheOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
