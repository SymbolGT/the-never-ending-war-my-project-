using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000095")]
internal struct PauseSocialOverlayOptionsInternal : ISettable<PauseSocialOverlayOptions>, IDisposable
{
	[Token(Token = "0x40002D4")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40002D5")]
	[FieldOffset(Offset = "0x4")]
	private int m_IsPaused;

	[Token(Token = "0x60004D5")]
	[Address(RVA = "0x1B4D630", Offset = "0x1B49630", Length = "0x74")]
	public void Set(ref PauseSocialOverlayOptions other)
	{
		m_ApiVersion = 1;
		bool flag = !other.IsPaused__BackingField;
		ref int to = ref System.Runtime.CompilerServices.Unsafe.As<PauseSocialOverlayOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 4));
		bool flag2 = !flag;
		Helper.Set(flag2, ref to);
	}

	[Token(Token = "0x60004D6")]
	[Address(RVA = "0x1B4D6A4", Offset = "0x1B496A4", Length = "0x4")]
	public void Dispose()
	{
	}
}
