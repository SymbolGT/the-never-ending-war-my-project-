using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004EB")]
public struct CopyLeaderboardRecordByUserIdOptions
{
	[Token(Token = "0x170004E6")]
	[field: Token(Token = "0x4000D89")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId UserId
	{
		[Token(Token = "0x600154A")]
		[Address(RVA = "0x1B95590", Offset = "0x1B91590", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600154B")]
		[Address(RVA = "0x1B95598", Offset = "0x1B91598", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
