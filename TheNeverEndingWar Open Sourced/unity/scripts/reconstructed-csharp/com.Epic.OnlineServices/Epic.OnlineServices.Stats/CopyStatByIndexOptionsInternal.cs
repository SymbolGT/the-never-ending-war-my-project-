using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000E1")]
internal struct CopyStatByIndexOptionsInternal : ISettable<CopyStatByIndexOptions>, IDisposable
{
	[Token(Token = "0x40003BB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40003BC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x40003BD")]
	[FieldOffset(Offset = "0x10")]
	private uint m_StatIndex;

	[Token(Token = "0x6000622")]
	[Address(RVA = "0x1B52D00", Offset = "0x1B4ED00", Length = "0x84")]
	public void Set(ref CopyStatByIndexOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.TargetUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyStatByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_StatIndex = other.StatIndex__BackingField;
	}

	[Token(Token = "0x6000623")]
	[Address(RVA = "0x1B52D84", Offset = "0x1B4ED84", Length = "0x54")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyStatByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
