using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000403")]
internal struct GetInviteCountOptionsInternal : ISettable<GetInviteCountOptions>, IDisposable
{
	[Token(Token = "0x4000B75")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B76")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x60011D7")]
	[Address(RVA = "0x1B85314", Offset = "0x1B81314", Length = "0x7C")]
	public void Set(ref GetInviteCountOptions other)
	{
	}

	[Token(Token = "0x60011D8")]
	[Address(RVA = "0x1B85390", Offset = "0x1B81390", Length = "0x58")]
	public void Dispose()
	{
	}
}
