using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000479")]
public struct LobbySearchSetParameterOptions
{
	[Token(Token = "0x17000492")]
	[field: Token(Token = "0x4000CFC")]
	[field: FieldOffset(Offset = "0x0")]
	public AttributeData? Parameter
	{
		[Token(Token = "0x60013B8")]
		[Address(RVA = "0x1B8E8F4", Offset = "0x1B8A8F4", Length = "0x10")]
		get;
		[Token(Token = "0x60013B9")]
		[Address(RVA = "0x1B8E904", Offset = "0x1B8A904", Length = "0x20")]
		set;
	}

	[Token(Token = "0x17000493")]
	[field: Token(Token = "0x4000CFD")]
	[field: FieldOffset(Offset = "0x48")]
	public ComparisonOp ComparisonOp
	{
		[Token(Token = "0x60013BA")]
		[Address(RVA = "0x1B8E924", Offset = "0x1B8A924", Length = "0x8")]
		get;
		[Token(Token = "0x60013BB")]
		[Address(RVA = "0x1B8E92C", Offset = "0x1B8A92C", Length = "0x8")]
		set;
	}
}
