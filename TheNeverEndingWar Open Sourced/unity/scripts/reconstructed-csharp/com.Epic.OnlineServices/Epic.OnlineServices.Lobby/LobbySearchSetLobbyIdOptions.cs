using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000475")]
public struct LobbySearchSetLobbyIdOptions
{
	[Token(Token = "0x17000490")]
	[field: Token(Token = "0x4000CF6")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x60013B0")]
		[Address(RVA = "0x1B8E878", Offset = "0x1B8A878", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60013B1")]
		[Address(RVA = "0x1B8E880", Offset = "0x1B8A880", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
