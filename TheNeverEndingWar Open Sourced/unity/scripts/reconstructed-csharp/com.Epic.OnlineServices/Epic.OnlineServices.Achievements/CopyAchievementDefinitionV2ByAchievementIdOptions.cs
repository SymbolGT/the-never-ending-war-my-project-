using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000815")]
public struct CopyAchievementDefinitionV2ByAchievementIdOptions
{
	[Token(Token = "0x17000858")]
	[field: Token(Token = "0x4001689")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String AchievementId
	{
		[Token(Token = "0x60021A5")]
		[Address(RVA = "0x1BCA120", Offset = "0x1BC6120", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021A6")]
		[Address(RVA = "0x1BCA128", Offset = "0x1BC6128", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
