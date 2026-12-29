using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000686")]
internal struct CopyProductUserExternalAccountByAccountIdOptionsInternal : ISettable<CopyProductUserExternalAccountByAccountIdOptions>, IDisposable
{
	[Token(Token = "0x40011C3")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40011C4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x40011C5")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_AccountId;

	[Token(Token = "0x6001B84")]
	[Address(RVA = "0x1BB0DA4", Offset = "0x1BACDA4", Length = "0x8C")]
	public void Set(ref CopyProductUserExternalAccountByAccountIdOptions other)
	{
	}

	[Token(Token = "0x6001B85")]
	[Address(RVA = "0x1BB0E30", Offset = "0x1BACE30", Length = "0x64")]
	public void Dispose()
	{
	}
}
