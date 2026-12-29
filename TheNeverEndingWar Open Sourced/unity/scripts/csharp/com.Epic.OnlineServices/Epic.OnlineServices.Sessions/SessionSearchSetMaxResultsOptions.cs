using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001B1")]
public struct SessionSearchSetMaxResultsOptions
{
	[Token(Token = "0x17000186")]
	[field: Token(Token = "0x400054E")]
	[field: FieldOffset(Offset = "0x0")]
	public uint MaxSearchResults
	{
		[Token(Token = "0x60008E0")]
		[Address(RVA = "0x1B5DEF4", Offset = "0x1B59EF4", Length = "0x8")]
		get;
		[Token(Token = "0x60008E1")]
		[Address(RVA = "0x1B5DEFC", Offset = "0x1B59EFC", Length = "0x8")]
		set;
	}
}
