using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000457")]
public struct LobbyModificationRemoveAttributeOptions
{
	[Token(Token = "0x17000481")]
	[field: Token(Token = "0x4000CC8")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x6001367")]
		[Address(RVA = "0x1B8D740", Offset = "0x1B89740", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001368")]
		[Address(RVA = "0x1B8D748", Offset = "0x1B89748", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
