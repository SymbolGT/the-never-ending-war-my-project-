using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000514")]
public struct UserScoresQueryStatInfo
{
	[Token(Token = "0x1700050E")]
	[field: Token(Token = "0x4000DF4")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String StatName
	{
		[Token(Token = "0x60015DB")]
		[Address(RVA = "0x1B97DAC", Offset = "0x1B93DAC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60015DC")]
		[Address(RVA = "0x1B97DB4", Offset = "0x1B93DB4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700050F")]
	[field: Token(Token = "0x4000DF5")]
	[field: FieldOffset(Offset = "0x8")]
	public LeaderboardAggregation Aggregation
	{
		[Token(Token = "0x60015DD")]
		[Address(RVA = "0x1B97DBC", Offset = "0x1B93DBC", Length = "0x8")]
		get;
		[Token(Token = "0x60015DE")]
		[Address(RVA = "0x1B97DC4", Offset = "0x1B93DC4", Length = "0x8")]
		set;
	}
}
