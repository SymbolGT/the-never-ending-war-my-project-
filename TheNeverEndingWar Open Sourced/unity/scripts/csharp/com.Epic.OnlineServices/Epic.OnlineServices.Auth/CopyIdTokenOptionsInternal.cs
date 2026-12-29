using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007C5")]
internal struct CopyIdTokenOptionsInternal : ISettable<CopyIdTokenOptions>, IDisposable
{
	[Token(Token = "0x40015AE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40015AF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AccountId;

	[Token(Token = "0x600205F")]
	[Address(RVA = "0x1BC2F88", Offset = "0x1BBEF88", Length = "0x7C")]
	public void Set(ref CopyIdTokenOptions other)
	{
	}

	[Token(Token = "0x6002060")]
	[Address(RVA = "0x1BC4320", Offset = "0x1BC0320", Length = "0x58")]
	public void Dispose()
	{
	}
}
