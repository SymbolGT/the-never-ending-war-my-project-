using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200081F")]
public struct CopyUnlockedAchievementByIndexOptions
{
	[Token(Token = "0x17000862")]
	[field: Token(Token = "0x40016A2")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId UserId
	{
		[Token(Token = "0x60021C3")]
		[Address(RVA = "0x1BCA354", Offset = "0x1BC6354", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021C4")]
		[Address(RVA = "0x1BCA35C", Offset = "0x1BC635C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000863")]
	[field: Token(Token = "0x40016A3")]
	[field: FieldOffset(Offset = "0x8")]
	public uint AchievementIndex
	{
		[Token(Token = "0x60021C5")]
		[Address(RVA = "0x1BCA364", Offset = "0x1BC6364", Length = "0x8")]
		get;
		[Token(Token = "0x60021C6")]
		[Address(RVA = "0x1BCA36C", Offset = "0x1BC636C", Length = "0x8")]
		set;
	}
}
