using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000811")]
public struct CopyAchievementDefinitionByAchievementIdOptions
{
	[Token(Token = "0x17000856")]
	[field: Token(Token = "0x4001683")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String AchievementId
	{
		[Token(Token = "0x600219D")]
		[Address(RVA = "0x1BCA0A4", Offset = "0x1BC60A4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600219E")]
		[Address(RVA = "0x1BCA0AC", Offset = "0x1BC60AC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
