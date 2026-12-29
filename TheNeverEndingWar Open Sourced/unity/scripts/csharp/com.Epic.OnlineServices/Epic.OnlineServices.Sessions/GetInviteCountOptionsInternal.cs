using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000129")]
internal struct GetInviteCountOptionsInternal : ISettable<GetInviteCountOptions>, IDisposable
{
	[Token(Token = "0x400045B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400045C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6000703")]
	[Address(RVA = "0x1B55BE0", Offset = "0x1B51BE0", Length = "0x78")]
	public void Set(ref GetInviteCountOptions other)
	{
	}

	[Token(Token = "0x6000704")]
	[Address(RVA = "0x1B55C58", Offset = "0x1B51C58", Length = "0x54")]
	public void Dispose()
	{
	}
}
