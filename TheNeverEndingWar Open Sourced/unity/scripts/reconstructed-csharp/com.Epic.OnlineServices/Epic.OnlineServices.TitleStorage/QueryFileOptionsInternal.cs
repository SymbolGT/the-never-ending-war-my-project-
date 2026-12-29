using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000D6")]
internal struct QueryFileOptionsInternal : ISettable<QueryFileOptions>, IDisposable
{
	[Token(Token = "0x4000382")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000383")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000384")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x60005E5")]
	[Address(RVA = "0x1B51C8C", Offset = "0x1B4DC8C", Length = "0x84")]
	public void Set(ref QueryFileOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.Filename__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x60005E6")]
	[Address(RVA = "0x1B51D10", Offset = "0x1B4DD10", Length = "0x5C")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
