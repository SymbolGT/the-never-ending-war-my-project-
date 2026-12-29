using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000119")]
internal struct CopySessionHandleForPresenceOptionsInternal : ISettable<CopySessionHandleForPresenceOptions>, IDisposable
{
	[Token(Token = "0x4000432")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000433")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x60006CD")]
	[Address(RVA = "0x1B554B4", Offset = "0x1B514B4", Length = "0x78")]
	public void Set(ref CopySessionHandleForPresenceOptions other)
	{
	}

	[Token(Token = "0x60006CE")]
	[Address(RVA = "0x1B5552C", Offset = "0x1B5152C", Length = "0x54")]
	public void Dispose()
	{
	}
}
