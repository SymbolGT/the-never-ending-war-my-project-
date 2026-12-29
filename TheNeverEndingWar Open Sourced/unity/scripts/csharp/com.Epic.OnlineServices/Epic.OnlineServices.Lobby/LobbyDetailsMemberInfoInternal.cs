using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000445")]
internal struct LobbyDetailsMemberInfoInternal : IGettable<LobbyDetailsMemberInfo>
{
	[Token(Token = "0x4000C38")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000C39")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x4000C3A")]
	[FieldOffset(Offset = "0x10")]
	private uint m_Platform;

	[Token(Token = "0x4000C3B")]
	[FieldOffset(Offset = "0x14")]
	private int m_AllowsCrossplay;

	[Token(Token = "0x60012E0")]
	[Address(RVA = "0x1B87C50", Offset = "0x1B83C50", Length = "0xC8")]
	public void Get(out LobbyDetailsMemberInfo other)
	{
		other = default;
	}
}
