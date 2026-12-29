using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000468")]
public struct LobbySearchCopySearchResultByIndexOptions
{
	[Token(Token = "0x17000488")]
	[field: Token(Token = "0x4000CE5")]
	[field: FieldOffset(Offset = "0x0")]
	public uint LobbyIndex
	{
		[Token(Token = "0x600138E")]
		[Address(RVA = "0x1B8E2D4", Offset = "0x1B8A2D4", Length = "0x8")]
		get;
		[Token(Token = "0x600138F")]
		[Address(RVA = "0x1B8E2DC", Offset = "0x1B8A2DC", Length = "0x8")]
		set;
	}
}
