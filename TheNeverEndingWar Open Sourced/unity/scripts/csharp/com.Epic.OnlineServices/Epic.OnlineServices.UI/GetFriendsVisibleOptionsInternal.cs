using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000062")]
internal struct GetFriendsVisibleOptionsInternal : ISettable<GetFriendsVisibleOptions>, IDisposable
{
	[Token(Token = "0x4000209")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400020A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x600043B")]
	[Address(RVA = "0x1B4A9B0", Offset = "0x1B469B0", Length = "0x78")]
	public void Set(ref GetFriendsVisibleOptions other)
	{
	}

	[Token(Token = "0x600043C")]
	[Address(RVA = "0x1B4AA28", Offset = "0x1B46A28", Length = "0x54")]
	public void Dispose()
	{
	}
}
