using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006DD")]
internal struct QueryExternalAccountMappingsOptionsInternal : ISettable<QueryExternalAccountMappingsOptions>, IDisposable
{
	[Token(Token = "0x400124D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400124E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400124F")]
	[FieldOffset(Offset = "0x10")]
	private ExternalAccountType m_AccountIdType;

	[Token(Token = "0x4001250")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ExternalAccountIds;

	[Token(Token = "0x4001251")]
	[FieldOffset(Offset = "0x20")]
	private uint m_ExternalAccountIdCount;

	[Token(Token = "0x6001CB4")]
	[Address(RVA = "0x1BB62D8", Offset = "0x1BB22D8", Length = "0x9C")]
	public void Set(ref QueryExternalAccountMappingsOptions other)
	{
	}

	[Token(Token = "0x6001CB5")]
	[Address(RVA = "0x1BB6374", Offset = "0x1BB2374", Length = "0x64")]
	public void Dispose()
	{
	}
}
