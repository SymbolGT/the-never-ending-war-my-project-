using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200082E")]
public struct OnAchievementsUnlockedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700087C")]
	[field: Token(Token = "0x40016DD")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6002209")]
		[Address(RVA = "0x1BCADB8", Offset = "0x1BC6DB8", Length = "0x8")]
		get;
		[Token(Token = "0x600220A")]
		[Address(RVA = "0x1BCADC0", Offset = "0x1BC6DC0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700087D")]
	[field: Token(Token = "0x40016DE")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId UserId
	{
		[Token(Token = "0x600220B")]
		[Address(RVA = "0x1BCADC8", Offset = "0x1BC6DC8", Length = "0x8")]
		get;
		[Token(Token = "0x600220C")]
		[Address(RVA = "0x1BCADD0", Offset = "0x1BC6DD0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700087E")]
	[field: Token(Token = "0x40016DF")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String[] AchievementIds
	{
		[Token(Token = "0x600220D")]
		[Address(RVA = "0x1BCADD8", Offset = "0x1BC6DD8", Length = "0x8")]
		get;
		[Token(Token = "0x600220E")]
		[Address(RVA = "0x1BCADE0", Offset = "0x1BC6DE0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600220F")]
	[Address(RVA = "0x1BCADE8", Offset = "0x1BC6DE8", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6002210")]
	[Address(RVA = "0x1BCADF0", Offset = "0x1BC6DF0", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
