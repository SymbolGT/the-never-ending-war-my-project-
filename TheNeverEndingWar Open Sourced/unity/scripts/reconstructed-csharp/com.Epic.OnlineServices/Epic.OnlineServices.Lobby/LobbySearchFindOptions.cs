using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200046C")]
public struct LobbySearchFindOptions
{
	[Token(Token = "0x1700048C")]
	[field: Token(Token = "0x4000CEC")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600139A")]
		[Address(RVA = "0x1B8E3C8", Offset = "0x1B8A3C8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600139B")]
		[Address(RVA = "0x1B8E3D0", Offset = "0x1B8A3D0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
