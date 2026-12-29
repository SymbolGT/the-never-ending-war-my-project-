using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x200055F")]
internal struct OptionsInternal : ISettable<Options>, IDisposable
{
	[Token(Token = "0x4000E96")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000E97")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Type;

	[Token(Token = "0x4000E98")]
	[FieldOffset(Offset = "0x10")]
	private IntegratedPlatformManagementFlags m_Flags;

	[Token(Token = "0x4000E99")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_InitOptions;

	[Token(Token = "0x60016E3")]
	[Address(RVA = "0x1B9C9F4", Offset = "0x1B989F4", Length = "0x90")]
	public void Set(ref Options other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.Type__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_Flags = other.Flags__BackingField;
		m_InitOptions = other.InitOptions__BackingField;
	}

	[Token(Token = "0x60016E4")]
	[Address(RVA = "0x1B9CA84", Offset = "0x1B98A84", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
