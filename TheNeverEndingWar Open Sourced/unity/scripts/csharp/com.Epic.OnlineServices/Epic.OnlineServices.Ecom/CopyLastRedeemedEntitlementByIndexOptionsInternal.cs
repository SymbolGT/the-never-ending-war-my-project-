using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005BA")]
internal struct CopyLastRedeemedEntitlementByIndexOptionsInternal : ISettable<CopyLastRedeemedEntitlementByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000FBE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000FBF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000FC0")]
	[FieldOffset(Offset = "0x10")]
	private uint m_RedeemedEntitlementIndex;

	[Token(Token = "0x6001873")]
	[Address(RVA = "0x1BA1B98", Offset = "0x1B9DB98", Length = "0x88")]
	public void Set(ref CopyLastRedeemedEntitlementByIndexOptions other)
	{
	}

	[Token(Token = "0x6001874")]
	[Address(RVA = "0x1BA1C20", Offset = "0x1B9DC20", Length = "0x58")]
	public void Dispose()
	{
	}
}
