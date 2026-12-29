using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000595")]
internal struct QueryFriendsOptionsInternal : ISettable<QueryFriendsOptions>, IDisposable
{
	[Token(Token = "0x4000F0D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000F0E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x60017B0")]
	[Address(RVA = "0x1B9DFD4", Offset = "0x1B99FD4", Length = "0x7C")]
	public void Set(ref QueryFriendsOptions other)
	{
	}

	[Token(Token = "0x60017B1")]
	[Address(RVA = "0x1BA04A4", Offset = "0x1B9C4A4", Length = "0x58")]
	public void Dispose()
	{
	}
}
