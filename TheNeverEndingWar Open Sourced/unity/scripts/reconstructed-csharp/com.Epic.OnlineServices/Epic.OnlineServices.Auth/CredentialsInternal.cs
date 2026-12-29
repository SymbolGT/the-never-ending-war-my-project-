using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007C9")]
internal struct CredentialsInternal : ISettable<Credentials>, IDisposable
{
	[Token(Token = "0x40015B6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40015B7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Id;

	[Token(Token = "0x40015B8")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Token;

	[Token(Token = "0x40015B9")]
	[FieldOffset(Offset = "0x18")]
	private LoginCredentialType m_Type;

	[Token(Token = "0x40015BA")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_SystemAuthCredentialsOptions;

	[Token(Token = "0x40015BB")]
	[FieldOffset(Offset = "0x28")]
	private ExternalCredentialType m_ExternalType;

	[Token(Token = "0x600206D")]
	[Address(RVA = "0x1BC43CC", Offset = "0x1BC03CC", Length = "0xA8")]
	public void Set(ref Credentials other)
	{
		Dispose();
		m_ApiVersion = 4;
		Helper.Set(other.Id__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.Token__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		m_Type = other.Type__BackingField;
		m_SystemAuthCredentialsOptions = other.SystemAuthCredentialsOptions__BackingField;
		m_ExternalType = other.ExternalType__BackingField;
	}

	[Token(Token = "0x600206E")]
	[Address(RVA = "0x1BC4474", Offset = "0x1BC0474", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}
}
