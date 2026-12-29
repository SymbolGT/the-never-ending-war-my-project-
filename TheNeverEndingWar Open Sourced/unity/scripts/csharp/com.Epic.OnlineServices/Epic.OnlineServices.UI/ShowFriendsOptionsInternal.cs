using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000A7")]
internal struct ShowFriendsOptionsInternal : ISettable<ShowFriendsOptions>, IDisposable
{
	[Token(Token = "0x4000310")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000311")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x600051D")]
	[Address(RVA = "0x1B4DBFC", Offset = "0x1B49BFC", Length = "0x78")]
	public void Set(ref ShowFriendsOptions other)
	{
	}

	[Token(Token = "0x600051E")]
	[Address(RVA = "0x1B4DC74", Offset = "0x1B49C74", Length = "0x54")]
	public void Dispose()
	{
	}
}
