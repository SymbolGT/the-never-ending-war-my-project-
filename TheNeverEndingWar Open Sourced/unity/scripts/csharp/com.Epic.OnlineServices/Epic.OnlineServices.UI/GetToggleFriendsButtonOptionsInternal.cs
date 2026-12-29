using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000064")]
internal struct GetToggleFriendsButtonOptionsInternal : ISettable<GetToggleFriendsButtonOptions>, IDisposable
{
	[Token(Token = "0x400020B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600043D")]
	[Address(RVA = "0x1B4AA7C", Offset = "0x1B46A7C", Length = "0xC")]
	public void Set(ref GetToggleFriendsButtonOptions other)
	{
	}

	[Token(Token = "0x600043E")]
	[Address(RVA = "0x1B4AA88", Offset = "0x1B46A88", Length = "0x4")]
	public void Dispose()
	{
	}
}
