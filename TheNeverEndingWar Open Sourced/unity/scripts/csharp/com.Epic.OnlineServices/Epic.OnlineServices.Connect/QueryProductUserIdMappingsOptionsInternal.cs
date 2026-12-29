using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006E1")]
internal struct QueryProductUserIdMappingsOptionsInternal : ISettable<QueryProductUserIdMappingsOptions>, IDisposable
{
	[Token(Token = "0x400125B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400125C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400125D")]
	[FieldOffset(Offset = "0x10")]
	private ExternalAccountType m_AccountIdType_DEPRECATED;

	[Token(Token = "0x400125E")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ProductUserIds;

	[Token(Token = "0x400125F")]
	[FieldOffset(Offset = "0x20")]
	private uint m_ProductUserIdCount;

	[Token(Token = "0x6001CC6")]
	[Address(RVA = "0x1BB653C", Offset = "0x1BB253C", Length = "0xB0")]
	public void Set(ref QueryProductUserIdMappingsOptions other)
	{
	}

	[Token(Token = "0x6001CC7")]
	[Address(RVA = "0x1BB65EC", Offset = "0x1BB25EC", Length = "0x64")]
	public void Dispose()
	{
	}
}
