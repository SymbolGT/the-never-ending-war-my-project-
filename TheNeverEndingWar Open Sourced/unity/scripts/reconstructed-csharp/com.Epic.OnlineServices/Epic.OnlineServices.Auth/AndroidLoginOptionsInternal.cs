using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007B8")]
internal struct AndroidLoginOptionsInternal : ISettable<AndroidLoginOptions>, IDisposable
{
	[Token(Token = "0x4001584")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001585")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Credentials;

	[Token(Token = "0x4001586")]
	[FieldOffset(Offset = "0x10")]
	private AuthScopeFlags m_ScopeFlags;

	[Token(Token = "0x4001587")]
	[FieldOffset(Offset = "0x18")]
	private LoginFlags m_LoginFlags;

	[Token(Token = "0x6002037")]
	[Address(RVA = "0x1BC2818", Offset = "0x1BBE818", Length = "0xD8")]
	public unsafe void Set(ref AndroidLoginOptions other)
	{
		// not recovered: Unmanaged memory load: [3CE0548]
		object obj = 0;
		Dispose();
		m_ApiVersion = 4;
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
		// not recovered: Method not found @1EB2330
		m_ScopeFlags = other.ScopeFlags__BackingField;
		m_LoginFlags = other.LoginFlags__BackingField;
	}

	[Token(Token = "0x6002038")]
	[Address(RVA = "0x1BC28F0", Offset = "0x1BBE8F0", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AndroidLoginOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
