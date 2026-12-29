using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002FD")]
internal struct SetSettingOptionsInternal : ISettable<SetSettingOptions>, IDisposable
{
	[Token(Token = "0x40008D0")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40008D1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SettingName;

	[Token(Token = "0x40008D2")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SettingValue;

	[Token(Token = "0x6000E1D")]
	[Address(RVA = "0x1B7564C", Offset = "0x1B7164C", Length = "0x8C")]
	public void Set(ref SetSettingOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.SettingName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SetSettingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.SettingValue__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SetSettingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6000E1E")]
	[Address(RVA = "0x1B75A50", Offset = "0x1B71A50", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SetSettingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SetSettingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
