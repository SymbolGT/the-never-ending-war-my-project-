using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200011C")]
public struct CreateSessionSearchOptions
{
	[Token(Token = "0x17000106")]
	[field: Token(Token = "0x4000446")]
	[field: FieldOffset(Offset = "0x0")]
	public uint MaxSearchResults
	{
		[Token(Token = "0x60006E1")]
		[Address(RVA = "0x1B5575C", Offset = "0x1B5175C", Length = "0x8")]
		get;
		[Token(Token = "0x60006E2")]
		[Address(RVA = "0x1B55764", Offset = "0x1B51764", Length = "0x8")]
		set;
	}
}
