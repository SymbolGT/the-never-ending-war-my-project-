using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000551")]
internal struct FinalizeDeferredUserLogoutOptionsInternal : ISettable<FinalizeDeferredUserLogoutOptions>, IDisposable
{
	[Token(Token = "0x4000E76")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000E77")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PlatformType;

	[Token(Token = "0x4000E78")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalPlatformUserId;

	[Token(Token = "0x4000E79")]
	[FieldOffset(Offset = "0x18")]
	private LoginStatus m_ExpectedLoginStatus;

	[Token(Token = "0x60016B6")]
	[Address(RVA = "0x1B9B71C", Offset = "0x1B9771C", Length = "0x98")]
	public void Set(ref FinalizeDeferredUserLogoutOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.PlatformType__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<FinalizeDeferredUserLogoutOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.LocalPlatformUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<FinalizeDeferredUserLogoutOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		m_ExpectedLoginStatus = other.ExpectedLoginStatus__BackingField;
	}

	[Token(Token = "0x60016B7")]
	[Address(RVA = "0x1B9B7B4", Offset = "0x1B977B4", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<FinalizeDeferredUserLogoutOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<FinalizeDeferredUserLogoutOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
