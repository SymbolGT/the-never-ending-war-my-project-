using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200017C")]
public struct SessionDetailsAttribute
{
	[Token(Token = "0x17000152")]
	[field: Token(Token = "0x40004D9")]
	[field: FieldOffset(Offset = "0x0")]
	public AttributeData? Data
	{
		[Token(Token = "0x600082C")]
		[Address(RVA = "0x1B5B9B0", Offset = "0x1B579B0", Length = "0x10")]
		get;
		[Token(Token = "0x600082D")]
		[Address(RVA = "0x1B5B9C0", Offset = "0x1B579C0", Length = "0x20")]
		set;
	}

	[Token(Token = "0x17000153")]
	[field: Token(Token = "0x40004DA")]
	[field: FieldOffset(Offset = "0x48")]
	public SessionAttributeAdvertisementType AdvertisementType
	{
		[Token(Token = "0x600082E")]
		[Address(RVA = "0x1B5B9E0", Offset = "0x1B579E0", Length = "0x8")]
		get;
		[Token(Token = "0x600082F")]
		[Address(RVA = "0x1B5B9E8", Offset = "0x1B579E8", Length = "0x8")]
		set;
	}
}
