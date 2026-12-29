using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005B8")]
internal struct CopyLastRedeemEntitlementsResultByIndexOptionsInternal : ISettable<CopyLastRedeemEntitlementsResultByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000FB8")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000FB9")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000FBA")]
	[FieldOffset(Offset = "0x10")]
	private uint m_EntitlementIndex;

	[Token(Token = "0x4000FBB")]
	[FieldOffset(Offset = "0x14")]
	private RedeemEntitlementsResultListType m_ResultType;

	[Token(Token = "0x600186D")]
	[Address(RVA = "0x1BA1A90", Offset = "0x1B9DA90", Length = "0x90")]
	public void Set(ref CopyLastRedeemEntitlementsResultByIndexOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyLastRedeemEntitlementsResultByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_EntitlementIndex = other.EntitlementIndex__BackingField;
		m_ResultType = other.ResultType__BackingField;
	}

	[Token(Token = "0x600186E")]
	[Address(RVA = "0x1BA1B20", Offset = "0x1B9DB20", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyLastRedeemEntitlementsResultByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
