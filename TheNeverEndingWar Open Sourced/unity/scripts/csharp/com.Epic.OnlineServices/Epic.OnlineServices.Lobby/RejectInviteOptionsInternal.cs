using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004D8")]
internal struct RejectInviteOptionsInternal : ISettable<RejectInviteOptions>, IDisposable
{
	[Token(Token = "0x4000D56")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000D57")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_InviteId;

	[Token(Token = "0x4000D58")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6001506")]
	[Address(RVA = "0x1B8B754", Offset = "0x1B87754", Length = "0x8C")]
	public void Set(ref RejectInviteOptions other)
	{
	}

	[Token(Token = "0x6001507")]
	[Address(RVA = "0x1B94E78", Offset = "0x1B90E78", Length = "0x64")]
	public void Dispose()
	{
	}
}
