using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004E5")]
public struct CopyLeaderboardDefinitionByIndexOptions
{
	[Token(Token = "0x170004E3")]
	[field: Token(Token = "0x4000D80")]
	[field: FieldOffset(Offset = "0x0")]
	public uint LeaderboardIndex
	{
		[Token(Token = "0x600153E")]
		[Address(RVA = "0x1B9545C", Offset = "0x1B9145C", Length = "0x8")]
		get;
		[Token(Token = "0x600153F")]
		[Address(RVA = "0x1B95464", Offset = "0x1B91464", Length = "0x8")]
		set;
	}
}
