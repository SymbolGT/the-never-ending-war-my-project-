using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000461")]
public struct LobbyModificationSetMaxMembersOptions
{
	[Token(Token = "0x17000486")]
	[field: Token(Token = "0x4000CD8")]
	[field: FieldOffset(Offset = "0x0")]
	public uint MaxMembers
	{
		[Token(Token = "0x600137B")]
		[Address(RVA = "0x1B8D8F4", Offset = "0x1B898F4", Length = "0x8")]
		get;
		[Token(Token = "0x600137C")]
		[Address(RVA = "0x1B8D8FC", Offset = "0x1B898FC", Length = "0x8")]
		set;
	}
}
