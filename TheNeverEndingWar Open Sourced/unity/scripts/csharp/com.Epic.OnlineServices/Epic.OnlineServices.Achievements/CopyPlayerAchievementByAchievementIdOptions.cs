using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000819")]
public struct CopyPlayerAchievementByAchievementIdOptions
{
	[Token(Token = "0x1700085A")]
	[field: Token(Token = "0x400168F")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x60021AD")]
		[Address(RVA = "0x1BCA19C", Offset = "0x1BC619C", Length = "0x8")]
		get;
		[Token(Token = "0x60021AE")]
		[Address(RVA = "0x1BCA1A4", Offset = "0x1BC61A4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700085B")]
	[field: Token(Token = "0x4001690")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String AchievementId
	{
		[Token(Token = "0x60021AF")]
		[Address(RVA = "0x1BCA1AC", Offset = "0x1BC61AC", Length = "0x8")]
		get;
		[Token(Token = "0x60021B0")]
		[Address(RVA = "0x1BCA1B4", Offset = "0x1BC61B4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700085C")]
	[field: Token(Token = "0x4001691")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60021B1")]
		[Address(RVA = "0x1BCA1BC", Offset = "0x1BC61BC", Length = "0x8")]
		get;
		[Token(Token = "0x60021B2")]
		[Address(RVA = "0x1BCA1C4", Offset = "0x1BC61C4", Length = "0x8")]
		set;
	}
}
