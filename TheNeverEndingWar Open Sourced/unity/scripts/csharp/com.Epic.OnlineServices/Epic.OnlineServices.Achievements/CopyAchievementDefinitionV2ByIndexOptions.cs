using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000817")]
public struct CopyAchievementDefinitionV2ByIndexOptions
{
	[Token(Token = "0x17000859")]
	[field: Token(Token = "0x400168C")]
	[field: FieldOffset(Offset = "0x0")]
	public uint AchievementIndex
	{
		[Token(Token = "0x60021A9")]
		[Address(RVA = "0x1BCA188", Offset = "0x1BC6188", Length = "0x8")]
		get;
		[Token(Token = "0x60021AA")]
		[Address(RVA = "0x1BCA190", Offset = "0x1BC6190", Length = "0x8")]
		set;
	}
}
