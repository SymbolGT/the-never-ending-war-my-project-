using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004F7")]
public struct GetLeaderboardUserScoreCountOptions
{
	[Token(Token = "0x170004F0")]
	[field: Token(Token = "0x4000DA3")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String StatName
	{
		[Token(Token = "0x6001569")]
		[Address(RVA = "0x1B95A34", Offset = "0x1B91A34", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600156A")]
		[Address(RVA = "0x1B95A3C", Offset = "0x1B91A3C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
