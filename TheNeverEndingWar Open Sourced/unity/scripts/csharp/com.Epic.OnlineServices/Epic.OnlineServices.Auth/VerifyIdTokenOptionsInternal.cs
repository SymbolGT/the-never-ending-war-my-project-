using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000807")]
internal struct VerifyIdTokenOptionsInternal : ISettable<VerifyIdTokenOptions>, IDisposable
{
	[Token(Token = "0x400165E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400165F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_IdToken;

	[Token(Token = "0x6002178")]
	[Address(RVA = "0x1BC8298", Offset = "0x1BC4298", Length = "0xB8")]
	public void Set(ref VerifyIdTokenOptions other)
	{
	}

	[Token(Token = "0x6002179")]
	[Address(RVA = "0x1BC8350", Offset = "0x1BC4350", Length = "0x58")]
	public void Dispose()
	{
	}
}
