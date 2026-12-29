using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200002E")]
internal struct CopyBestDisplayNameWithPlatformOptionsInternal : ISettable<CopyBestDisplayNameWithPlatformOptions>, IDisposable
{
	[Token(Token = "0x400017D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400017E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400017F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000180")]
	[FieldOffset(Offset = "0x18")]
	private uint m_TargetPlatformType;

	[Token(Token = "0x600037C")]
	[Address(RVA = "0x1B47E58", Offset = "0x1B43E58", Length = "0x90")]
	public void Set(ref CopyBestDisplayNameWithPlatformOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyBestDisplayNameWithPlatformOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.TargetUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyBestDisplayNameWithPlatformOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		m_TargetPlatformType = other.TargetPlatformType__BackingField;
	}

	[Token(Token = "0x600037D")]
	[Address(RVA = "0x1B47EE8", Offset = "0x1B43EE8", Length = "0x5C")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyBestDisplayNameWithPlatformOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyBestDisplayNameWithPlatformOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
