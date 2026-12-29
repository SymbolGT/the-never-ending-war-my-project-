using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200047B")]
public struct LobbySearchSetTargetUserIdOptions
{
	[Token(Token = "0x17000494")]
	[field: Token(Token = "0x4000D01")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x60013BE")]
		[Address(RVA = "0x1B8E98C", Offset = "0x1B8A98C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60013BF")]
		[Address(RVA = "0x1B8E994", Offset = "0x1B8A994", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
