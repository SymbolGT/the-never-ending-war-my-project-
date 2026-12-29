using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000463")]
public struct LobbyModificationSetPermissionLevelOptions
{
	[Token(Token = "0x17000487")]
	[field: Token(Token = "0x4000CDB")]
	[field: FieldOffset(Offset = "0x0")]
	public LobbyPermissionLevel PermissionLevel
	{
		[Token(Token = "0x600137F")]
		[Address(RVA = "0x1B8D908", Offset = "0x1B89908", Length = "0x8")]
		get;
		[Token(Token = "0x6001380")]
		[Address(RVA = "0x1B8D910", Offset = "0x1B89910", Length = "0x8")]
		set;
	}
}
