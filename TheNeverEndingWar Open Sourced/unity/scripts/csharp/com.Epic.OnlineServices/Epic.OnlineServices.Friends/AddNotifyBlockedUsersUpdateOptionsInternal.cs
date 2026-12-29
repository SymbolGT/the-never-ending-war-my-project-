using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200056D")]
internal struct AddNotifyBlockedUsersUpdateOptionsInternal : ISettable<AddNotifyBlockedUsersUpdateOptions>, IDisposable
{
	[Token(Token = "0x4000EC7")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001721")]
	[Address(RVA = "0x1B9D184", Offset = "0x1B99184", Length = "0xC")]
	public void Set(ref AddNotifyBlockedUsersUpdateOptions other)
	{
	}

	[Token(Token = "0x6001722")]
	[Address(RVA = "0x1B9D190", Offset = "0x1B99190", Length = "0x4")]
	public void Dispose()
	{
	}
}
