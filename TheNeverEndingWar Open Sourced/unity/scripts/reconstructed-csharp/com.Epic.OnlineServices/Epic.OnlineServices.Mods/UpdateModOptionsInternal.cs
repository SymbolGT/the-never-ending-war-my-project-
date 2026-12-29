using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003C2")]
internal struct UpdateModOptionsInternal : ISettable<UpdateModOptions>, IDisposable
{
	[Token(Token = "0x4000AB5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000AB6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000AB7")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Mod;

	[Token(Token = "0x6001110")]
	[Address(RVA = "0x1B81818", Offset = "0x1B7D818", Length = "0xC0")]
	public unsafe void Set(ref UpdateModOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UpdateModOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		object obj = default;
		Helper.Set<ModIdentifier, ModIdentifierInternal>((ModIdentifier?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<UpdateModOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6001111")]
	[Address(RVA = "0x1B82D6C", Offset = "0x1B7ED6C", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UpdateModOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UpdateModOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
