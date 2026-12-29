using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007CF")]
internal struct IdTokenInternal : IGettable<IdToken>, ISettable<IdToken>, IDisposable
{
	[Token(Token = "0x40015C5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40015C6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AccountId;

	[Token(Token = "0x40015C7")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_JsonWebToken;

	[Token(Token = "0x600207F")]
	[Address(RVA = "0x1BC464C", Offset = "0x1BC064C", Length = "0xC8")]
	public void Get(out IdToken other)
	{
		other = default;
	}

	[Token(Token = "0x6002080")]
	[Address(RVA = "0x1BC4714", Offset = "0x1BC0714", Length = "0x8C")]
	public void Set(ref IdToken other)
	{
	}

	[Token(Token = "0x6002081")]
	[Address(RVA = "0x1BC47A0", Offset = "0x1BC07A0", Length = "0x64")]
	public void Dispose()
	{
	}
}
