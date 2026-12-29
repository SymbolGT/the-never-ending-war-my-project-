using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000684")]
internal struct CopyIdTokenOptionsInternal : ISettable<CopyIdTokenOptions>, IDisposable
{
	[Token(Token = "0x40011BF")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40011C0")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6001B7E")]
	[Address(RVA = "0x1BB0CB0", Offset = "0x1BACCB0", Length = "0x7C")]
	public void Set(ref CopyIdTokenOptions other)
	{
	}

	[Token(Token = "0x6001B7F")]
	[Address(RVA = "0x1BB0D2C", Offset = "0x1BACD2C", Length = "0x58")]
	public void Dispose()
	{
	}
}
