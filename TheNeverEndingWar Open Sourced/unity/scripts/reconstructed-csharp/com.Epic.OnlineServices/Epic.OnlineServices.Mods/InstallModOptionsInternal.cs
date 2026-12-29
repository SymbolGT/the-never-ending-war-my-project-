using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003A8")]
internal struct InstallModOptionsInternal : ISettable<InstallModOptions>, IDisposable
{
	[Token(Token = "0x4000A7B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000A7C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A7D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Mod;

	[Token(Token = "0x4000A7E")]
	[FieldOffset(Offset = "0x18")]
	private int m_RemoveAfterExit;

	[Token(Token = "0x60010AB")]
	[Address(RVA = "0x1B80978", Offset = "0x1B7C978", Length = "0xD0")]
	public unsafe void Set(ref InstallModOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<InstallModOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		object obj = default;
		Helper.Set<ModIdentifier, ModIdentifierInternal>((ModIdentifier?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<InstallModOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set(other.RemoveAfterExit__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<InstallModOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}

	[Token(Token = "0x60010AC")]
	[Address(RVA = "0x1B80A48", Offset = "0x1B7CA48", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<InstallModOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<InstallModOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
