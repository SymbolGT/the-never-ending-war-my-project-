using System;
using System.Runtime.CompilerServices;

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
		Dispose();
		m_ApiVersion = 2;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryProductUserIdMappingsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		ref IntPtr to = ref System.Runtime.CompilerServices.Unsafe.As<QueryProductUserIdMappingsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
		ref uint arrayLength = ref System.Runtime.CompilerServices.Unsafe.As<QueryProductUserIdMappingsOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
		m_AccountIdType_DEPRECATED = other.AccountIdType_DEPRECATED__BackingField;
		Helper.Set((System.__Canon[])(object)other.ProductUserIds__BackingField, ref to, out arrayLength, false);
	}

	[Token(Token = "0x6001CC7")]
	[Address(RVA = "0x1BB65EC", Offset = "0x1BB25EC", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryProductUserIdMappingsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryProductUserIdMappingsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
