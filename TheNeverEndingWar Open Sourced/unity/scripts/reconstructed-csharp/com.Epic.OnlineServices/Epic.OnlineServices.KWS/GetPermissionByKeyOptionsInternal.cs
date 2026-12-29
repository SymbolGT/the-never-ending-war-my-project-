using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200051F")]
internal struct GetPermissionByKeyOptionsInternal : ISettable<GetPermissionByKeyOptions>, IDisposable
{
	[Token(Token = "0x4000E12")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000E13")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000E14")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Key;

	[Token(Token = "0x6001603")]
	[Address(RVA = "0x1B982AC", Offset = "0x1B942AC", Length = "0x8C")]
	public void Set(ref GetPermissionByKeyOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<GetPermissionByKeyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.Key__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<GetPermissionByKeyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6001604")]
	[Address(RVA = "0x1B98338", Offset = "0x1B94338", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<GetPermissionByKeyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<GetPermissionByKeyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
