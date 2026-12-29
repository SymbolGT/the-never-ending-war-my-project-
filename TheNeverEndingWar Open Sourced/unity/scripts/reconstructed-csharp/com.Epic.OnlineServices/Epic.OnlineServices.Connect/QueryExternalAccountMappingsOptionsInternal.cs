using System;
using System.Runtime.CompilerServices;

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
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryExternalAccountMappingsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		ref IntPtr to = ref System.Runtime.CompilerServices.Unsafe.As<QueryExternalAccountMappingsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
		ref uint arrayLength = ref System.Runtime.CompilerServices.Unsafe.As<QueryExternalAccountMappingsOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
		m_AccountIdType = other.AccountIdType__BackingField;
		Helper.Set(other.ExternalAccountIds__BackingField, ref to, out arrayLength, true);
	}

	[Token(Token = "0x6001CB5")]
	[Address(RVA = "0x1BB6374", Offset = "0x1BB2374", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryExternalAccountMappingsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryExternalAccountMappingsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
