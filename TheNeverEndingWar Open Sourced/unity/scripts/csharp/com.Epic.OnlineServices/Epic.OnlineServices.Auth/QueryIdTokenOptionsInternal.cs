using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000801")]
internal struct QueryIdTokenOptionsInternal : ISettable<QueryIdTokenOptions>, IDisposable
{
	[Token(Token = "0x400162B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400162C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400162D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetAccountId;

	[Token(Token = "0x600213F")]
	[Address(RVA = "0x1BC7AAC", Offset = "0x1BC3AAC", Length = "0x8C")]
	public void Set(ref QueryIdTokenOptions other)
	{
	}

	[Token(Token = "0x6002140")]
	[Address(RVA = "0x1BC7B38", Offset = "0x1BC3B38", Length = "0x64")]
	public void Dispose()
	{
	}
}
