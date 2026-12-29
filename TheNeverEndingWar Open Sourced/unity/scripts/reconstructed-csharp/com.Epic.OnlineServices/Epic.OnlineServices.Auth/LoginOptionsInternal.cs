using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007DA")]
internal struct LoginOptionsInternal : ISettable<LoginOptions>, IDisposable
{
	[Token(Token = "0x40015FA")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40015FB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Credentials;

	[Token(Token = "0x40015FC")]
	[FieldOffset(Offset = "0x10")]
	private AuthScopeFlags m_ScopeFlags;

	[Token(Token = "0x40015FD")]
	[FieldOffset(Offset = "0x18")]
	private LoginFlags m_LoginFlags;

	[Token(Token = "0x60020B0")]
	[Address(RVA = "0x1BC39C4", Offset = "0x1BBF9C4", Length = "0xC8")]
	public unsafe void Set(ref LoginOptions other)
	{
		Dispose();
		m_ApiVersion = 4;
		object obj = default;
		Helper.Set<Credentials, CredentialsInternal>((Credentials?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<LoginOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_ScopeFlags = other.ScopeFlags__BackingField;
		m_LoginFlags = other.LoginFlags__BackingField;
	}

	[Token(Token = "0x60020B1")]
	[Address(RVA = "0x1BC4D90", Offset = "0x1BC0D90", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LoginOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
