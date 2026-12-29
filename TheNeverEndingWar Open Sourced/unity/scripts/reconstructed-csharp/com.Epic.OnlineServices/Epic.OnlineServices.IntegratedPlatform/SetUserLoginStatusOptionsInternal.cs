using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000561")]
internal struct SetUserLoginStatusOptionsInternal : ISettable<SetUserLoginStatusOptions>, IDisposable
{
	[Token(Token = "0x4000E9D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000E9E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PlatformType;

	[Token(Token = "0x4000E9F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalPlatformUserId;

	[Token(Token = "0x4000EA0")]
	[FieldOffset(Offset = "0x18")]
	private LoginStatus m_CurrentLoginStatus;

	[Token(Token = "0x60016EB")]
	[Address(RVA = "0x1B9BD44", Offset = "0x1B97D44", Length = "0x98")]
	public void Set(ref SetUserLoginStatusOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.PlatformType__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SetUserLoginStatusOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.LocalPlatformUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SetUserLoginStatusOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		m_CurrentLoginStatus = other.CurrentLoginStatus__BackingField;
	}

	[Token(Token = "0x60016EC")]
	[Address(RVA = "0x1B9CB18", Offset = "0x1B98B18", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SetUserLoginStatusOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SetUserLoginStatusOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
