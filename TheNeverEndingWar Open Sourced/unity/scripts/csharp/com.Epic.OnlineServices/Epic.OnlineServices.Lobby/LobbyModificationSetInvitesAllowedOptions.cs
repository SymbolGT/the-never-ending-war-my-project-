using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200045F")]
public struct LobbyModificationSetInvitesAllowedOptions
{
	[Token(Token = "0x17000485")]
	[field: Token(Token = "0x4000CD5")]
	[field: FieldOffset(Offset = "0x0")]
	public bool InvitesAllowed
	{
		[Token(Token = "0x6001377")]
		[Address(RVA = "0x1B8D8E0", Offset = "0x1B898E0", Length = "0x8")]
		get;
		[Token(Token = "0x6001378")]
		[Address(RVA = "0x1B8D8E8", Offset = "0x1B898E8", Length = "0x8")]
		set;
	}
}
