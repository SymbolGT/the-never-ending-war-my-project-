using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005AE")]
internal struct CopyEntitlementByIndexOptionsInternal : ISettable<CopyEntitlementByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000F98")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000F99")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000F9A")]
	[FieldOffset(Offset = "0x10")]
	private uint m_EntitlementIndex;

	[Token(Token = "0x6001847")]
	[Address(RVA = "0x1BA14EC", Offset = "0x1B9D4EC", Length = "0x88")]
	public void Set(ref CopyEntitlementByIndexOptions other)
	{
	}

	[Token(Token = "0x6001848")]
	[Address(RVA = "0x1BA1574", Offset = "0x1B9D574", Length = "0x58")]
	public void Dispose()
	{
	}
}
