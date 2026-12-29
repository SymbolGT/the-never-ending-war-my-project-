using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000191")]
public struct SessionModificationAddAttributeOptions
{
	[Token(Token = "0x17000174")]
	[field: Token(Token = "0x400051F")]
	[field: FieldOffset(Offset = "0x0")]
	public AttributeData? SessionAttribute
	{
		[Token(Token = "0x600088D")]
		[Address(RVA = "0x1B5CD10", Offset = "0x1B58D10", Length = "0x10")]
		get;
		[Token(Token = "0x600088E")]
		[Address(RVA = "0x1B5CD20", Offset = "0x1B58D20", Length = "0x20")]
		set;
	}

	[Token(Token = "0x17000175")]
	[field: Token(Token = "0x4000520")]
	[field: FieldOffset(Offset = "0x48")]
	public SessionAttributeAdvertisementType AdvertisementType
	{
		[Token(Token = "0x600088F")]
		[Address(RVA = "0x1B5CD40", Offset = "0x1B58D40", Length = "0x8")]
		get;
		[Token(Token = "0x6000890")]
		[Address(RVA = "0x1B5CD48", Offset = "0x1B58D48", Length = "0x8")]
		set;
	}
}
