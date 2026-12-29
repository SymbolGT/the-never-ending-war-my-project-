using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x200080B")]
internal struct VerifyUserAuthOptionsInternal : ISettable<VerifyUserAuthOptions>, IDisposable
{
	[Token(Token = "0x4001665")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001666")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AuthToken;

	[Token(Token = "0x6002184")]
	[Address(RVA = "0x1BC84B8", Offset = "0x1BC44B8", Length = "0xB8")]
	public void Set(ref VerifyUserAuthOptions other)
	{
	}

	[Token(Token = "0x6002185")]
	[Address(RVA = "0x1BC8570", Offset = "0x1BC4570", Length = "0x58")]
	public void Dispose()
	{
	}
}
