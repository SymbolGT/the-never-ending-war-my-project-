using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004F9")]
public enum LeaderboardAggregation
{
	[Token(Token = "0x4000DA7")]
	Min,
	[Token(Token = "0x4000DA8")]
	Max,
	[Token(Token = "0x4000DA9")]
	Sum,
	[Token(Token = "0x4000DAA")]
	Latest
}
