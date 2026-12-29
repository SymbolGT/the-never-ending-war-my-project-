using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000115")]
internal struct CopySessionHandleByInviteIdOptionsInternal : ISettable<CopySessionHandleByInviteIdOptions>, IDisposable
{
	[Token(Token = "0x400042C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400042D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_InviteId;

	[Token(Token = "0x60006C5")]
	[Address(RVA = "0x1B553B0", Offset = "0x1B513B0", Length = "0x78")]
	public void Set(ref CopySessionHandleByInviteIdOptions other)
	{
	}

	[Token(Token = "0x60006C6")]
	[Address(RVA = "0x1B55428", Offset = "0x1B51428", Length = "0x54")]
	public void Dispose()
	{
	}
}
