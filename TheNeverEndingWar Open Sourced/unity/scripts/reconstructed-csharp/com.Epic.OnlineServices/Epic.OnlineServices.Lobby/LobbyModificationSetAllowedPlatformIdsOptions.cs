using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200045B")]
public struct LobbyModificationSetAllowedPlatformIdsOptions
{
	[Token(Token = "0x17000483")]
	[field: Token(Token = "0x4000CCE")]
	[field: FieldOffset(Offset = "0x0")]
	public uint[] AllowedPlatformIds
	{
		[Token(Token = "0x600136F")]
		[Address(RVA = "0x1B8D810", Offset = "0x1B89810", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001370")]
		[Address(RVA = "0x1B8D818", Offset = "0x1B89818", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
