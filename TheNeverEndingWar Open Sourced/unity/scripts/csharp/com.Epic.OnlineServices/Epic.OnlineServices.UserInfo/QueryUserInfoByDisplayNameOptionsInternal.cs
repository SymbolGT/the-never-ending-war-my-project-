using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000049")]
internal struct QueryUserInfoByDisplayNameOptionsInternal : ISettable<QueryUserInfoByDisplayNameOptions>, IDisposable
{
	[Token(Token = "0x40001B9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40001BA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40001BB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x60003DD")]
	[Address(RVA = "0x1B49508", Offset = "0x1B45508", Length = "0x84")]
	public void Set(ref QueryUserInfoByDisplayNameOptions other)
	{
	}

	[Token(Token = "0x60003DE")]
	[Address(RVA = "0x1B4958C", Offset = "0x1B4558C", Length = "0x5C")]
	public void Dispose()
	{
	}
}
