using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003BE")]
internal struct UninstallModOptionsInternal : ISettable<UninstallModOptions>, IDisposable
{
	[Token(Token = "0x4000AA8")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000AA9")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000AAA")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Mod;

	[Token(Token = "0x60010FE")]
	[Address(RVA = "0x1B81520", Offset = "0x1B7D520", Length = "0xC0")]
	public unsafe void Set(ref UninstallModOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UninstallModOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		object obj = default;
		Helper.Set<ModIdentifier, ModIdentifierInternal>((ModIdentifier?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<UninstallModOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x60010FF")]
	[Address(RVA = "0x1B82AF0", Offset = "0x1B7EAF0", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UninstallModOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UninstallModOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
