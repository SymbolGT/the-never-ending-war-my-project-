using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200004D")]
internal struct QueryUserInfoByExternalAccountOptionsInternal : ISettable<QueryUserInfoByExternalAccountOptions>, IDisposable
{
	[Token(Token = "0x40001CB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40001CC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40001CD")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ExternalAccountId;

	[Token(Token = "0x40001CE")]
	[FieldOffset(Offset = "0x18")]
	private ExternalAccountType m_AccountType;

	[Token(Token = "0x60003F5")]
	[Address(RVA = "0x1B497C4", Offset = "0x1B457C4", Length = "0x90")]
	public void Set(ref QueryUserInfoByExternalAccountOptions other)
	{
	}

	[Token(Token = "0x60003F6")]
	[Address(RVA = "0x1B49854", Offset = "0x1B45854", Length = "0x5C")]
	public void Dispose()
	{
	}
}
