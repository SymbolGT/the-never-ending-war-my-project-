using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200019B")]
public struct SessionModificationSetInvitesAllowedOptions
{
	[Token(Token = "0x1700017A")]
	[field: Token(Token = "0x4000531")]
	[field: FieldOffset(Offset = "0x0")]
	public bool InvitesAllowed
	{
		[Token(Token = "0x60008A3")]
		[Address(RVA = "0x1B5CF48", Offset = "0x1B58F48", Length = "0x8")]
		get;
		[Token(Token = "0x60008A4")]
		[Address(RVA = "0x1B5CF50", Offset = "0x1B58F50", Length = "0x8")]
		set;
	}
}
