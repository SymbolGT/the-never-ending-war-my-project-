using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200051E")]
public struct GetPermissionByKeyOptions
{
	[Token(Token = "0x1700051B")]
	[field: Token(Token = "0x4000E10")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60015FF")]
		[Address(RVA = "0x1B9828C", Offset = "0x1B9428C", Length = "0x8")]
		get;
		[Token(Token = "0x6001600")]
		[Address(RVA = "0x1B98294", Offset = "0x1B94294", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700051C")]
	[field: Token(Token = "0x4000E11")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String Key
	{
		[Token(Token = "0x6001601")]
		[Address(RVA = "0x1B9829C", Offset = "0x1B9429C", Length = "0x8")]
		get;
		[Token(Token = "0x6001602")]
		[Address(RVA = "0x1B982A4", Offset = "0x1B942A4", Length = "0x8")]
		set;
	}
}
