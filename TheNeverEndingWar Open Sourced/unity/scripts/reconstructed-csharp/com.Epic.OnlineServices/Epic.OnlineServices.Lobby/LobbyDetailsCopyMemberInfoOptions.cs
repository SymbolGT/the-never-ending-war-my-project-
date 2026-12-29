using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000436")]
public struct LobbyDetailsCopyMemberInfoOptions
{
	[Token(Token = "0x17000450")]
	[field: Token(Token = "0x4000C0D")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x60012AD")]
		[Address(RVA = "0x1B8786C", Offset = "0x1B8386C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60012AE")]
		[Address(RVA = "0x1B87874", Offset = "0x1B83874", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
