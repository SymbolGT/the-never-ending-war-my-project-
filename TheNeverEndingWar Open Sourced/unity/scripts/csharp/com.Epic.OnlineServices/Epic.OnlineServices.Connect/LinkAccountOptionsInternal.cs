using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A8")]
internal struct LinkAccountOptionsInternal : ISettable<LinkAccountOptions>, IDisposable
{
	[Token(Token = "0x4001216")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001217")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001218")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ContinuanceToken;

	[Token(Token = "0x6001BF4")]
	[Address(RVA = "0x1BB1F30", Offset = "0x1BADF30", Length = "0x8C")]
	public void Set(ref LinkAccountOptions other)
	{
	}

	[Token(Token = "0x6001BF5")]
	[Address(RVA = "0x1BB1FBC", Offset = "0x1BADFBC", Length = "0x64")]
	public void Dispose()
	{
	}
}
