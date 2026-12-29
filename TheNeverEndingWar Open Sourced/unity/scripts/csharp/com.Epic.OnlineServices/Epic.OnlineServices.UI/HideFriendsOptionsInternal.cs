using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200006A")]
internal struct HideFriendsOptionsInternal : ISettable<HideFriendsOptions>, IDisposable
{
	[Token(Token = "0x4000214")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000215")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x600044D")]
	[Address(RVA = "0x1B4ABDC", Offset = "0x1B46BDC", Length = "0x78")]
	public void Set(ref HideFriendsOptions other)
	{
	}

	[Token(Token = "0x600044E")]
	[Address(RVA = "0x1B4AC54", Offset = "0x1B46C54", Length = "0x54")]
	public void Dispose()
	{
	}
}
