using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200043E")]
public struct LobbyDetailsGetMemberByIndexOptions
{
	[Token(Token = "0x17000452")]
	[field: Token(Token = "0x4000C15")]
	[field: FieldOffset(Offset = "0x0")]
	public uint MemberIndex
	{
		[Token(Token = "0x60012B9")]
		[Address(RVA = "0x1B87944", Offset = "0x1B83944", Length = "0x8")]
		get;
		[Token(Token = "0x60012BA")]
		[Address(RVA = "0x1B8794C", Offset = "0x1B8394C", Length = "0x8")]
		set;
	}
}
