using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000183")]
internal struct SessionDetailsCopySessionAttributeByKeyOptionsInternal : ISettable<SessionDetailsCopySessionAttributeByKeyOptions>, IDisposable
{
	[Token(Token = "0x40004E3")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40004E4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AttrKey;

	[Token(Token = "0x6000839")]
	[Address(RVA = "0x1B5B888", Offset = "0x1B57888", Length = "0x7C")]
	public void Set(ref SessionDetailsCopySessionAttributeByKeyOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.AttrKey__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SessionDetailsCopySessionAttributeByKeyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x600083A")]
	[Address(RVA = "0x1B5BAE4", Offset = "0x1B57AE4", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SessionDetailsCopySessionAttributeByKeyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
