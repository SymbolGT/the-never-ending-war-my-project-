using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000850")]
public struct UnlockedAchievement
{
	[Token(Token = "0x170008AA")]
	[field: Token(Token = "0x4001735")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String AchievementId
	{
		[Token(Token = "0x6002298")]
		[Address(RVA = "0x1BCC898", Offset = "0x1BC8898", Length = "0x8")]
		get;
		[Token(Token = "0x6002299")]
		[Address(RVA = "0x1BCC8A0", Offset = "0x1BC88A0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008AB")]
	[field: Token(Token = "0x4001736")]
	[field: FieldOffset(Offset = "0x8")]
	public DateTimeOffset? UnlockTime
	{
		[Token(Token = "0x600229A")]
		[Address(RVA = "0x1BCC8A8", Offset = "0x1BC88A8", Length = "0x14")]
		get;
		[Token(Token = "0x600229B")]
		[Address(RVA = "0x1BCC8BC", Offset = "0x1BC88BC", Length = "0x14")]
		set;
	}
}
