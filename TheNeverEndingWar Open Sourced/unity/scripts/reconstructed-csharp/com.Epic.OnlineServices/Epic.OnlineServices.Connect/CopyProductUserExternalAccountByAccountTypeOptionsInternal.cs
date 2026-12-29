using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000688")]
internal struct CopyProductUserExternalAccountByAccountTypeOptionsInternal : ISettable<CopyProductUserExternalAccountByAccountTypeOptions>, IDisposable
{
	[Token(Token = "0x40011C8")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40011C9")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x40011CA")]
	[FieldOffset(Offset = "0x10")]
	private ExternalAccountType m_AccountIdType;

	[Token(Token = "0x6001B8A")]
	[Address(RVA = "0x1BB0EB4", Offset = "0x1BACEB4", Length = "0x88")]
	public void Set(ref CopyProductUserExternalAccountByAccountTypeOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.TargetUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyProductUserExternalAccountByAccountTypeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_AccountIdType = other.AccountIdType__BackingField;
	}

	[Token(Token = "0x6001B8B")]
	[Address(RVA = "0x1BB0F3C", Offset = "0x1BACF3C", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyProductUserExternalAccountByAccountTypeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
