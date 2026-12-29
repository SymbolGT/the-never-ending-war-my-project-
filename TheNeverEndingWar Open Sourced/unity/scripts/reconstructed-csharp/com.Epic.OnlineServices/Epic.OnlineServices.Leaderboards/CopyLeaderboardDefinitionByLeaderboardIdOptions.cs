using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004E7")]
public struct CopyLeaderboardDefinitionByLeaderboardIdOptions
{
	[Token(Token = "0x170004E4")]
	[field: Token(Token = "0x4000D83")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LeaderboardId
	{
		[Token(Token = "0x6001542")]
		[Address(RVA = "0x1B95484", Offset = "0x1B91484", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001543")]
		[Address(RVA = "0x1B9548C", Offset = "0x1B9148C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
