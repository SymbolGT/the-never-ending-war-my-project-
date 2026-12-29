using System;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x200061D")]
internal struct TransactionCopyEntitlementByIndexOptionsInternal : ISettable<TransactionCopyEntitlementByIndexOptions>, IDisposable
{
	[Token(Token = "0x40010E6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40010E7")]
	[FieldOffset(Offset = "0x4")]
	private uint m_EntitlementIndex;

	[Token(Token = "0x60019F1")]
	[Address(RVA = "0x1BA86C4", Offset = "0x1BA46C4", Length = "0x14")]
	public void Set(ref TransactionCopyEntitlementByIndexOptions other)
	{
		m_ApiVersion = 1;
		m_EntitlementIndex = other.EntitlementIndex__BackingField;
	}

	[Token(Token = "0x60019F2")]
	[Address(RVA = "0x1BA8854", Offset = "0x1BA4854", Length = "0x4")]
	public void Dispose()
	{
	}
}
