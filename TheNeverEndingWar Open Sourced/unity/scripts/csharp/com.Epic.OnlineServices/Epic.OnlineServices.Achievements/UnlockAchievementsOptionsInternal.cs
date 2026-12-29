using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200084F")]
internal struct UnlockAchievementsOptionsInternal : ISettable<UnlockAchievementsOptions>, IDisposable
{
	[Token(Token = "0x4001731")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001732")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x4001733")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_AchievementIds;

	[Token(Token = "0x4001734")]
	[FieldOffset(Offset = "0x18")]
	private uint m_AchievementsCount;

	[Token(Token = "0x6002296")]
	[Address(RVA = "0x1BC9F54", Offset = "0x1BC5F54", Length = "0x94")]
	public void Set(ref UnlockAchievementsOptions other)
	{
	}

	[Token(Token = "0x6002297")]
	[Address(RVA = "0x1BCC834", Offset = "0x1BC8834", Length = "0x64")]
	public void Dispose()
	{
	}
}
