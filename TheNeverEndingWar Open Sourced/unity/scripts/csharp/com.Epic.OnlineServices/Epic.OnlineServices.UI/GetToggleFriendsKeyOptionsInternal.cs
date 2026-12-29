using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000066")]
internal struct GetToggleFriendsKeyOptionsInternal : ISettable<GetToggleFriendsKeyOptions>, IDisposable
{
	[Token(Token = "0x400020C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600043F")]
	[Address(RVA = "0x1B4AA8C", Offset = "0x1B46A8C", Length = "0xC")]
	public void Set(ref GetToggleFriendsKeyOptions other)
	{
	}

	[Token(Token = "0x6000440")]
	[Address(RVA = "0x1B4AA98", Offset = "0x1B46A98", Length = "0x4")]
	public void Dispose()
	{
	}
}
