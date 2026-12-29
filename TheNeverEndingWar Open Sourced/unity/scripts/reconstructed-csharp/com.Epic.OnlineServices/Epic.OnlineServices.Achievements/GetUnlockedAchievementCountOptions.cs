using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000829")]
public struct GetUnlockedAchievementCountOptions
{
	[Token(Token = "0x1700087A")]
	[field: Token(Token = "0x40016D9")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId UserId
	{
		[Token(Token = "0x60021FB")]
		[Address(RVA = "0x1BCA97C", Offset = "0x1BC697C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021FC")]
		[Address(RVA = "0x1BCA984", Offset = "0x1BC6984", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
