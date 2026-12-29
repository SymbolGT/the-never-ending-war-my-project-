using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000459")]
public struct LobbyModificationRemoveMemberAttributeOptions
{
	[Token(Token = "0x17000482")]
	[field: Token(Token = "0x4000CCB")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x600136B")]
		[Address(RVA = "0x1B8D7A8", Offset = "0x1B897A8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600136C")]
		[Address(RVA = "0x1B8D7B0", Offset = "0x1B897B0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
