using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000354")]
internal struct CopyFileMetadataAtIndexOptionsInternal : ISettable<CopyFileMetadataAtIndexOptions>, IDisposable
{
	[Token(Token = "0x40009A2")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40009A3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40009A4")]
	[FieldOffset(Offset = "0x10")]
	private uint m_Index;

	[Token(Token = "0x6000F4A")]
	[Address(RVA = "0x1B7AAE8", Offset = "0x1B76AE8", Length = "0x88")]
	public void Set(ref CopyFileMetadataAtIndexOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyFileMetadataAtIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_Index = other.Index__BackingField;
	}

	[Token(Token = "0x6000F4B")]
	[Address(RVA = "0x1B7AB70", Offset = "0x1B76B70", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyFileMetadataAtIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
