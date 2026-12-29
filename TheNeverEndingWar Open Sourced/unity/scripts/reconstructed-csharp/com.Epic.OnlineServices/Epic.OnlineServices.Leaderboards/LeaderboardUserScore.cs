using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004FC")]
public struct LeaderboardUserScore
{
	[Token(Token = "0x170004F5")]
	[field: Token(Token = "0x4000DB4")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId UserId
	{
		[Token(Token = "0x6001576")]
		[Address(RVA = "0x1B95C34", Offset = "0x1B91C34", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001577")]
		[Address(RVA = "0x1B95C3C", Offset = "0x1B91C3C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004F6")]
	[field: Token(Token = "0x4000DB5")]
	[field: FieldOffset(Offset = "0x8")]
	public int Score
	{
		[Token(Token = "0x6001578")]
		[Address(RVA = "0x1B95C44", Offset = "0x1B91C44", Length = "0x8")]
		get;
		[Token(Token = "0x6001579")]
		[Address(RVA = "0x1B95C4C", Offset = "0x1B91C4C", Length = "0x8")]
		set;
	}
}
