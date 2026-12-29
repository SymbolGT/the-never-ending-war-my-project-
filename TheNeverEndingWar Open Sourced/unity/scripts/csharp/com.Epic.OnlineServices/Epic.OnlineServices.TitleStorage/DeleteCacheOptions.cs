using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000B5")]
public struct DeleteCacheOptions
{
	[Token(Token = "0x1700009F")]
	[field: Token(Token = "0x400034D")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600056A")]
		[Address(RVA = "0x1B4F994", Offset = "0x1B4B994", Length = "0x8")]
		get;
		[Token(Token = "0x600056B")]
		[Address(RVA = "0x1B4F99C", Offset = "0x1B4B99C", Length = "0x8")]
		set;
	}
}
