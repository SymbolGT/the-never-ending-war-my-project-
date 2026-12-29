using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200056F")]
internal struct AddNotifyFriendsUpdateOptionsInternal : ISettable<AddNotifyFriendsUpdateOptions>, IDisposable
{
	[Token(Token = "0x4000EC8")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001723")]
	[Address(RVA = "0x1B9D194", Offset = "0x1B99194", Length = "0xC")]
	public void Set(ref AddNotifyFriendsUpdateOptions other)
	{
	}

	[Token(Token = "0x6001724")]
	[Address(RVA = "0x1B9D1A0", Offset = "0x1B991A0", Length = "0x4")]
	public void Dispose()
	{
	}
}
