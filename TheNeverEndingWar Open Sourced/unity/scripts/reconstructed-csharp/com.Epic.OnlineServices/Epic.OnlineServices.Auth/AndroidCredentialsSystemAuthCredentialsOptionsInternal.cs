using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007B6")]
internal struct AndroidCredentialsSystemAuthCredentialsOptionsInternal : ISettable<AndroidCredentialsSystemAuthCredentialsOptions>, IDisposable
{
	[Token(Token = "0x400157F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001580")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AccountPortalRedirectURL;

	[Token(Token = "0x600202F")]
	[Address(RVA = "0x1BC26DC", Offset = "0x1BBE6DC", Length = "0x7C")]
	public void Set(ref AndroidCredentialsSystemAuthCredentialsOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.AccountPortalRedirectURL__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AndroidCredentialsSystemAuthCredentialsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6002030")]
	[Address(RVA = "0x1BC2758", Offset = "0x1BBE758", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AndroidCredentialsSystemAuthCredentialsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
