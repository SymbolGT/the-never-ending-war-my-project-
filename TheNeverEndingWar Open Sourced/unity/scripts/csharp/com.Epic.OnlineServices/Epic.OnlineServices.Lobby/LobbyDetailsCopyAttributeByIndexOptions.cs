using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200042C")]
public struct LobbyDetailsCopyAttributeByIndexOptions
{
	[Token(Token = "0x1700044A")]
	[field: Token(Token = "0x4000BFC")]
	[field: FieldOffset(Offset = "0x0")]
	public uint AttrIndex
	{
		[Token(Token = "0x6001297")]
		[Address(RVA = "0x1B876F0", Offset = "0x1B836F0", Length = "0x8")]
		get;
		[Token(Token = "0x6001298")]
		[Address(RVA = "0x1B876F8", Offset = "0x1B836F8", Length = "0x8")]
		set;
	}
}
