using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000455")]
public struct LobbyModificationAddMemberAttributeOptions
{
	[Token(Token = "0x1700047F")]
	[field: Token(Token = "0x4000CC3")]
	[field: FieldOffset(Offset = "0x0")]
	public AttributeData? Attribute
	{
		[Token(Token = "0x6001361")]
		[Address(RVA = "0x1B8D6A8", Offset = "0x1B896A8", Length = "0x10")]
		get;
		[Token(Token = "0x6001362")]
		[Address(RVA = "0x1B8D6B8", Offset = "0x1B896B8", Length = "0x20")]
		set;
	}

	[Token(Token = "0x17000480")]
	[field: Token(Token = "0x4000CC4")]
	[field: FieldOffset(Offset = "0x48")]
	public LobbyAttributeVisibility Visibility
	{
		[Token(Token = "0x6001363")]
		[Address(RVA = "0x1B8D6D8", Offset = "0x1B896D8", Length = "0x8")]
		get;
		[Token(Token = "0x6001364")]
		[Address(RVA = "0x1B8D6E0", Offset = "0x1B896E0", Length = "0x8")]
		set;
	}
}
