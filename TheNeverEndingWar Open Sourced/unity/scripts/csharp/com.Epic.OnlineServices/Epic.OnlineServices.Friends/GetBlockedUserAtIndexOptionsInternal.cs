using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000573")]
internal struct GetBlockedUserAtIndexOptionsInternal : ISettable<GetBlockedUserAtIndexOptions>, IDisposable
{
	[Token(Token = "0x4000EDB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000EDC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000EDD")]
	[FieldOffset(Offset = "0x10")]
	private int m_Index;

	[Token(Token = "0x6001738")]
	[Address(RVA = "0x1B9D928", Offset = "0x1B99928", Length = "0x88")]
	public void Set(ref GetBlockedUserAtIndexOptions other)
	{
	}

	[Token(Token = "0x6001739")]
	[Address(RVA = "0x1B9E794", Offset = "0x1B9A794", Length = "0x58")]
	public void Dispose()
	{
	}
}
