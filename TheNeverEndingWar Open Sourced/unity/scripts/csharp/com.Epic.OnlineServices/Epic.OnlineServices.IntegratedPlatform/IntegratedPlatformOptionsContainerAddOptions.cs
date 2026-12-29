using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000555")]
public struct IntegratedPlatformOptionsContainerAddOptions
{
	[Token(Token = "0x1700054A")]
	[field: Token(Token = "0x4000E8B")]
	[field: FieldOffset(Offset = "0x0")]
	public Options? Options
	{
		[Token(Token = "0x60016C5")]
		[Address(RVA = "0x1B9C180", Offset = "0x1B98180", Length = "0xC")]
		get;
		[Token(Token = "0x60016C6")]
		[Address(RVA = "0x1B9C18C", Offset = "0x1B9818C", Length = "0x1C")]
		set;
	}
}
