using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200038F")]
public struct QueryFileOptions
{
	[Token(Token = "0x1700037D")]
	[field: Token(Token = "0x4000A15")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600102F")]
		[Address(RVA = "0x1B7FC40", Offset = "0x1B7BC40", Length = "0x8")]
		get;
		[Token(Token = "0x6001030")]
		[Address(RVA = "0x1B7FC48", Offset = "0x1B7BC48", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700037E")]
	[field: Token(Token = "0x4000A16")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String Filename
	{
		[Token(Token = "0x6001031")]
		[Address(RVA = "0x1B7FC50", Offset = "0x1B7BC50", Length = "0x8")]
		get;
		[Token(Token = "0x6001032")]
		[Address(RVA = "0x1B7FC58", Offset = "0x1B7BC58", Length = "0x8")]
		set;
	}
}
