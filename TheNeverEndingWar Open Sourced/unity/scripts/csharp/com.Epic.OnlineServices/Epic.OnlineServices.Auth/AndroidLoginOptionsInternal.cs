using System;
using Cpp2ILInjected;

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
	public void Set(ref AndroidLoginOptions other)
	{
	}

	[Token(Token = "0x6002038")]
	[Address(RVA = "0x1BC28F0", Offset = "0x1BBE8F0", Length = "0x58")]
	public void Dispose()
	{
	}
}
