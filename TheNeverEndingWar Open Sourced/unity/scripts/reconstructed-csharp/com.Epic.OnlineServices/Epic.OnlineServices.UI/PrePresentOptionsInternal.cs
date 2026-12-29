using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000097")]
internal struct PrePresentOptionsInternal : ISettable<PrePresentOptions>, IDisposable
{
	[Token(Token = "0x40002D7")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40002D8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PlatformSpecificData;

	[Token(Token = "0x60004D9")]
	[Address(RVA = "0x1B4D6B8", Offset = "0x1B496B8", Length = "0x30")]
	public void Set(ref PrePresentOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		m_PlatformSpecificData = other.PlatformSpecificData__BackingField;
	}

	[Token(Token = "0x60004DA")]
	[Address(RVA = "0x1B4D6E8", Offset = "0x1B496E8", Length = "0x54")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<PrePresentOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
