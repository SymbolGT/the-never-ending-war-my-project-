using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000453")]
public struct LobbyModificationAddAttributeOptions
{
	[Token(Token = "0x1700047D")]
	[field: Token(Token = "0x4000CBE")]
	[field: FieldOffset(Offset = "0x0")]
	public AttributeData? Attribute
	{
		[Token(Token = "0x600135B")]
		[Address(RVA = "0x1B8D610", Offset = "0x1B89610", Length = "0x10")]
		get;
		[Token(Token = "0x600135C")]
		[Address(RVA = "0x1B8D620", Offset = "0x1B89620", Length = "0x20")]
		set;
	}

	[Token(Token = "0x1700047E")]
	[field: Token(Token = "0x4000CBF")]
	[field: FieldOffset(Offset = "0x48")]
	public LobbyAttributeVisibility Visibility
	{
		[Token(Token = "0x600135D")]
		[Address(RVA = "0x1B8D640", Offset = "0x1B89640", Length = "0x8")]
		get;
		[Token(Token = "0x600135E")]
		[Address(RVA = "0x1B8D648", Offset = "0x1B89648", Length = "0x8")]
		set;
	}
}
