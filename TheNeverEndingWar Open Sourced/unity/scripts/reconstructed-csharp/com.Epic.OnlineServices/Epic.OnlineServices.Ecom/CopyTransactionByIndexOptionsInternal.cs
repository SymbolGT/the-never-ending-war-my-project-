using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005C6")]
internal struct CopyTransactionByIndexOptionsInternal : ISettable<CopyTransactionByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000FE0")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000FE1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000FE2")]
	[FieldOffset(Offset = "0x10")]
	private uint m_TransactionIndex;

	[Token(Token = "0x600189B")]
	[Address(RVA = "0x1BA2210", Offset = "0x1B9E210", Length = "0x88")]
	public void Set(ref CopyTransactionByIndexOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyTransactionByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_TransactionIndex = other.TransactionIndex__BackingField;
	}

	[Token(Token = "0x600189C")]
	[Address(RVA = "0x1BA2298", Offset = "0x1B9E298", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyTransactionByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
