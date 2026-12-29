using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000E7")]
internal struct IngestDataInternal : ISettable<IngestData>, IDisposable
{
	[Token(Token = "0x40003C8")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40003C9")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_StatName;

	[Token(Token = "0x40003CA")]
	[FieldOffset(Offset = "0x10")]
	private int m_IngestAmount;

	[Token(Token = "0x6000632")]
	[Address(RVA = "0x1B52FD4", Offset = "0x1B4EFD4", Length = "0x84")]
	public void Set(ref IngestData other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.StatName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<IngestDataInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_IngestAmount = other.IngestAmount__BackingField;
	}

	[Token(Token = "0x6000633")]
	[Address(RVA = "0x1B53058", Offset = "0x1B4F058", Length = "0x54")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<IngestDataInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
