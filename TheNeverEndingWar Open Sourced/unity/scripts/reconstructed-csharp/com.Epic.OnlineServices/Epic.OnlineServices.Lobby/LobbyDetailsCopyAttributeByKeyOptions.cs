using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200042E")]
public struct LobbyDetailsCopyAttributeByKeyOptions
{
	[Token(Token = "0x1700044B")]
	[field: Token(Token = "0x4000BFF")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String AttrKey
	{
		[Token(Token = "0x600129B")]
		[Address(RVA = "0x1B87704", Offset = "0x1B83704", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600129C")]
		[Address(RVA = "0x1B8770C", Offset = "0x1B8370C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
