using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200084E")]
public struct UnlockAchievementsOptions
{
	[Token(Token = "0x170008A8")]
	[field: Token(Token = "0x400172F")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId UserId
	{
		[Token(Token = "0x6002292")]
		[Address(RVA = "0x1BCC814", Offset = "0x1BC8814", Length = "0x8")]
		get;
		[Token(Token = "0x6002293")]
		[Address(RVA = "0x1BCC81C", Offset = "0x1BC881C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008A9")]
	[field: Token(Token = "0x4001730")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String[] AchievementIds
	{
		[Token(Token = "0x6002294")]
		[Address(RVA = "0x1BCC824", Offset = "0x1BC8824", Length = "0x8")]
		get;
		[Token(Token = "0x6002295")]
		[Address(RVA = "0x1BCC82C", Offset = "0x1BC882C", Length = "0x8")]
		set;
	}
}
