using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000477")]
public struct LobbySearchSetMaxResultsOptions
{
	[Token(Token = "0x17000491")]
	[field: Token(Token = "0x4000CF9")]
	[field: FieldOffset(Offset = "0x0")]
	public uint MaxResults
	{
		[Token(Token = "0x60013B4")]
		[Address(RVA = "0x1B8E8E0", Offset = "0x1B8A8E0", Length = "0x8")]
		get;
		[Token(Token = "0x60013B5")]
		[Address(RVA = "0x1B8E8E8", Offset = "0x1B8A8E8", Length = "0x8")]
		set;
	}
}
