using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200019F")]
public struct SessionModificationSetMaxPlayersOptions
{
	[Token(Token = "0x1700017C")]
	[field: Token(Token = "0x4000537")]
	[field: FieldOffset(Offset = "0x0")]
	public uint MaxPlayers
	{
		[Token(Token = "0x60008AB")]
		[Address(RVA = "0x1B5CF70", Offset = "0x1B58F70", Length = "0x8")]
		get;
		[Token(Token = "0x60008AC")]
		[Address(RVA = "0x1B5CF78", Offset = "0x1B58F78", Length = "0x8")]
		set;
	}
}
