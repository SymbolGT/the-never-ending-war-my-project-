using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003A4")]
internal struct EnumerateModsOptionsInternal : ISettable<EnumerateModsOptions>, IDisposable
{
	[Token(Token = "0x4000A6D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000A6E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A6F")]
	[FieldOffset(Offset = "0x10")]
	private ModEnumerationType m_Type;

	[Token(Token = "0x6001097")]
	[Address(RVA = "0x1B80670", Offset = "0x1B7C670", Length = "0x88")]
	public void Set(ref EnumerateModsOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<EnumerateModsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_Type = other.Type__BackingField;
	}

	[Token(Token = "0x6001098")]
	[Address(RVA = "0x1B806F8", Offset = "0x1B7C6F8", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<EnumerateModsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
