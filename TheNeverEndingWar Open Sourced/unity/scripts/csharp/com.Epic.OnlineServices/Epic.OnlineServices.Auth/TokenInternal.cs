using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000803")]
internal struct TokenInternal : IGettable<Token>, ISettable<Token>, IDisposable
{
	[Token(Token = "0x4001638")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001639")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_App;

	[Token(Token = "0x400163A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ClientId;

	[Token(Token = "0x400163B")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_AccountId;

	[Token(Token = "0x400163C")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_AccessToken;

	[Token(Token = "0x400163D")]
	[FieldOffset(Offset = "0x28")]
	private double m_ExpiresIn;

	[Token(Token = "0x400163E")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_ExpiresAt;

	[Token(Token = "0x400163F")]
	[FieldOffset(Offset = "0x38")]
	private AuthTokenType m_AuthType;

	[Token(Token = "0x4001640")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_RefreshToken;

	[Token(Token = "0x4001641")]
	[FieldOffset(Offset = "0x48")]
	private double m_RefreshExpiresIn;

	[Token(Token = "0x4001642")]
	[FieldOffset(Offset = "0x50")]
	private IntPtr m_RefreshExpiresAt;

	[Token(Token = "0x6002155")]
	[Address(RVA = "0x1BC7C3C", Offset = "0x1BC3C3C", Length = "0x194")]
	public void Get(out Token other)
	{
		other = default;
	}

	[Token(Token = "0x6002156")]
	[Address(RVA = "0x1BC7DD0", Offset = "0x1BC3DD0", Length = "0xF4")]
	public void Set(ref Token other)
	{
	}

	[Token(Token = "0x6002157")]
	[Address(RVA = "0x1BC7EC4", Offset = "0x1BC3EC4", Length = "0xA0")]
	public void Dispose()
	{
	}
}
