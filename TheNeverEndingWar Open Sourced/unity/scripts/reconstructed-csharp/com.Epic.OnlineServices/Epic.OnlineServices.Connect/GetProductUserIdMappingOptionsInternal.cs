using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A2")]
internal struct GetProductUserIdMappingOptionsInternal : ISettable<GetProductUserIdMappingOptions>, IDisposable
{
	[Token(Token = "0x4001205")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001206")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001207")]
	[FieldOffset(Offset = "0x10")]
	private ExternalAccountType m_AccountIdType;

	[Token(Token = "0x4001208")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetProductUserId;

	[Token(Token = "0x6001BDD")]
	[Address(RVA = "0x1BB1B0C", Offset = "0x1BADB0C", Length = "0x94")]
	public void Set(ref GetProductUserIdMappingOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<GetProductUserIdMappingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		ref IntPtr to = ref System.Runtime.CompilerServices.Unsafe.As<GetProductUserIdMappingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
		m_AccountIdType = other.AccountIdType__BackingField;
		Helper.Set((Handle)other.TargetProductUserId__BackingField, ref to);
	}

	[Token(Token = "0x6001BDE")]
	[Address(RVA = "0x1BB1BA0", Offset = "0x1BADBA0", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<GetProductUserIdMappingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<GetProductUserIdMappingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
