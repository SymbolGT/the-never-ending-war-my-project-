using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005FF")]
internal struct QueryEntitlementTokenOptionsInternal : ISettable<QueryEntitlementTokenOptions>, IDisposable
{
	[Token(Token = "0x400107B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400107C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400107D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_EntitlementNames;

	[Token(Token = "0x400107E")]
	[FieldOffset(Offset = "0x18")]
	private uint m_EntitlementNameCount;

	[Token(Token = "0x600196E")]
	[Address(RVA = "0x1BA3EAC", Offset = "0x1B9FEAC", Length = "0x94")]
	public void Set(ref QueryEntitlementTokenOptions other)
	{
	}

	[Token(Token = "0x600196F")]
	[Address(RVA = "0x1BA78C8", Offset = "0x1BA38C8", Length = "0x64")]
	public void Dispose()
	{
	}
}
