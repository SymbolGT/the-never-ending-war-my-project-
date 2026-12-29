using System;
using Cpp2ILInjected;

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
	}

	[Token(Token = "0x6002030")]
	[Address(RVA = "0x1BC2758", Offset = "0x1BBE758", Length = "0x58")]
	public void Dispose()
	{
	}
}
