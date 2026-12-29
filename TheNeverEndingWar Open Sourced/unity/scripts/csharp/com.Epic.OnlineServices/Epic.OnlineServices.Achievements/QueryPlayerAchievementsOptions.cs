using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200084A")]
public struct QueryPlayerAchievementsOptions
{
	[Token(Token = "0x170008A4")]
	[field: Token(Token = "0x4001725")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6002287")]
		[Address(RVA = "0x1BCC6E0", Offset = "0x1BC86E0", Length = "0x8")]
		get;
		[Token(Token = "0x6002288")]
		[Address(RVA = "0x1BCC6E8", Offset = "0x1BC86E8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008A5")]
	[field: Token(Token = "0x4001726")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6002289")]
		[Address(RVA = "0x1BCC6F0", Offset = "0x1BC86F0", Length = "0x8")]
		get;
		[Token(Token = "0x600228A")]
		[Address(RVA = "0x1BCC6F8", Offset = "0x1BC86F8", Length = "0x8")]
		set;
	}
}
