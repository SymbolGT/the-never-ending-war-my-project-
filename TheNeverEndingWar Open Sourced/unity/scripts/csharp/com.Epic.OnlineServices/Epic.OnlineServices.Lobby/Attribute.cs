using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003EA")]
public struct Attribute
{
	[Token(Token = "0x170003DB")]
	[field: Token(Token = "0x4000B1C")]
	[field: FieldOffset(Offset = "0x0")]
	public AttributeData? Data
	{
		[Token(Token = "0x6001166")]
		[Address(RVA = "0x1B8401C", Offset = "0x1B8001C", Length = "0x10")]
		get;
		[Token(Token = "0x6001167")]
		[Address(RVA = "0x1B8402C", Offset = "0x1B8002C", Length = "0x20")]
		set;
	}

	[Token(Token = "0x170003DC")]
	[field: Token(Token = "0x4000B1D")]
	[field: FieldOffset(Offset = "0x48")]
	public LobbyAttributeVisibility Visibility
	{
		[Token(Token = "0x6001168")]
		[Address(RVA = "0x1B8404C", Offset = "0x1B8004C", Length = "0x8")]
		get;
		[Token(Token = "0x6001169")]
		[Address(RVA = "0x1B84054", Offset = "0x1B80054", Length = "0x8")]
		set;
	}
}
