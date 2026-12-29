using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x200079B")]
internal struct AndroidInitializeOptionsSystemInitializeOptionsInternal : ISettable<AndroidInitializeOptionsSystemInitializeOptions>, IDisposable
{
	[Token(Token = "0x40014E6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40014E7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Reserved;

	[Token(Token = "0x40014E8")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_OptionalInternalDirectory;

	[Token(Token = "0x40014E9")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_OptionalExternalDirectory;

	[Token(Token = "0x6001F84")]
	[Address(RVA = "0x1BBFC7C", Offset = "0x1BBBC7C", Length = "0x94")]
	public void Set(ref AndroidInitializeOptionsSystemInitializeOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		m_Reserved = other.Reserved__BackingField;
		Helper.Set(other.OptionalInternalDirectory__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsSystemInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set(other.OptionalExternalDirectory__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsSystemInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}

	[Token(Token = "0x6001F85")]
	[Address(RVA = "0x1BBFD10", Offset = "0x1BBBD10", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsSystemInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsSystemInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsSystemInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
