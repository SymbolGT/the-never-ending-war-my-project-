using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001A4")]
public struct SessionSearchCopySearchResultByIndexOptions
{
	[Token(Token = "0x1700017E")]
	[field: Token(Token = "0x400053D")]
	[field: FieldOffset(Offset = "0x0")]
	public uint SessionIndex
	{
		[Token(Token = "0x60008BE")]
		[Address(RVA = "0x1B5D950", Offset = "0x1B59950", Length = "0x8")]
		get;
		[Token(Token = "0x60008BF")]
		[Address(RVA = "0x1B5D958", Offset = "0x1B59958", Length = "0x8")]
		set;
	}
}
