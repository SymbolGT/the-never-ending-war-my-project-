using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000827")]
public struct GetPlayerAchievementCountOptions
{
	[Token(Token = "0x17000879")]
	[field: Token(Token = "0x40016D6")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId UserId
	{
		[Token(Token = "0x60021F7")]
		[Address(RVA = "0x1BCA914", Offset = "0x1BC6914", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021F8")]
		[Address(RVA = "0x1BCA91C", Offset = "0x1BC691C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
