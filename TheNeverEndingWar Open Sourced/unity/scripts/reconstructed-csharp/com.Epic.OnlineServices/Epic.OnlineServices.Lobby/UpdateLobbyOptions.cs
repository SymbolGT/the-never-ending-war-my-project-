using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004E3")]
public struct UpdateLobbyOptions
{
	[Token(Token = "0x170004E2")]
	[field: Token(Token = "0x4000D7D")]
	[field: FieldOffset(Offset = "0x0")]
	public LobbyModification LobbyModificationHandle
	{
		[Token(Token = "0x600153A")]
		[Address(RVA = "0x1B953F4", Offset = "0x1B913F4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600153B")]
		[Address(RVA = "0x1B953FC", Offset = "0x1B913FC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
