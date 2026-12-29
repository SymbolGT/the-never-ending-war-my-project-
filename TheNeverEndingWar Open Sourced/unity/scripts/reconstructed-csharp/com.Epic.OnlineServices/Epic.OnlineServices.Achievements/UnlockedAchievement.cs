using System;
using System.Runtime.CompilerServices;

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
		[CompilerGenerated]
		[Token(Token = "0x6002299")]
		[Address(RVA = "0x1BCC8A0", Offset = "0x1BC88A0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008AB")]
	[field: Token(Token = "0x4001736")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe DateTimeOffset? UnlockTime
	{
		[CompilerGenerated]
		[Token(Token = "0x600229A")]
		[Address(RVA = "0x1BCC8A8", Offset = "0x1BC88A8", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Achievements.UnlockedAchievement)+18]
			_ = 0;
			return (DateTimeOffset?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x600229B")]
		[Address(RVA = "0x1BCC8BC", Offset = "0x1BC88BC", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<System.DateTimeOffset>)+10]
			_ = 0;
			field = value;
		}
	}
}
