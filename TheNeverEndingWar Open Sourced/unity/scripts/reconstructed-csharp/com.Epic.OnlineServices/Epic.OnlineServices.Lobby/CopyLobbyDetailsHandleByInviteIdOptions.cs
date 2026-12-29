using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003F0")]
public struct CopyLobbyDetailsHandleByInviteIdOptions
{
	[Token(Token = "0x170003E4")]
	[field: Token(Token = "0x4000B30")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String InviteId
	{
		[Token(Token = "0x6001183")]
		[Address(RVA = "0x1B84940", Offset = "0x1B80940", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001184")]
		[Address(RVA = "0x1B84948", Offset = "0x1B80948", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
