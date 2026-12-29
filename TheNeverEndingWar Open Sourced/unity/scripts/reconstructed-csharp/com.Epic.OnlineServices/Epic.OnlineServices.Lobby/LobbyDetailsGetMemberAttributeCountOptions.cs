using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200043C")]
public struct LobbyDetailsGetMemberAttributeCountOptions
{
	[Token(Token = "0x17000451")]
	[field: Token(Token = "0x4000C12")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x60012B5")]
		[Address(RVA = "0x1B878DC", Offset = "0x1B838DC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60012B6")]
		[Address(RVA = "0x1B878E4", Offset = "0x1B838E4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
