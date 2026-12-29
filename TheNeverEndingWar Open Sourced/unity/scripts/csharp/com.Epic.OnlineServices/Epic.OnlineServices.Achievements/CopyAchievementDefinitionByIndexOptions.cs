using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000813")]
public struct CopyAchievementDefinitionByIndexOptions
{
	[Token(Token = "0x17000857")]
	[field: Token(Token = "0x4001686")]
	[field: FieldOffset(Offset = "0x0")]
	public uint AchievementIndex
	{
		[Token(Token = "0x60021A1")]
		[Address(RVA = "0x1BCA10C", Offset = "0x1BC610C", Length = "0x8")]
		get;
		[Token(Token = "0x60021A2")]
		[Address(RVA = "0x1BCA114", Offset = "0x1BC6114", Length = "0x8")]
		set;
	}
}
