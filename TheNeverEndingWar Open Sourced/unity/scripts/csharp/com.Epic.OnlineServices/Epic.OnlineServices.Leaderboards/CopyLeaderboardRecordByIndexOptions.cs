using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004E9")]
public struct CopyLeaderboardRecordByIndexOptions
{
	[Token(Token = "0x170004E5")]
	[field: Token(Token = "0x4000D86")]
	[field: FieldOffset(Offset = "0x0")]
	public uint LeaderboardRecordIndex
	{
		[Token(Token = "0x6001546")]
		[Address(RVA = "0x1B95568", Offset = "0x1B91568", Length = "0x8")]
		get;
		[Token(Token = "0x6001547")]
		[Address(RVA = "0x1B95570", Offset = "0x1B91570", Length = "0x8")]
		set;
	}
}
