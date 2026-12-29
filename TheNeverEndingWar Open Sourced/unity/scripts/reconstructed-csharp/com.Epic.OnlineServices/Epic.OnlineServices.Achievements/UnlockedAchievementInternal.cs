using System;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000851")]
internal struct UnlockedAchievementInternal : IGettable<UnlockedAchievement>
{
	[Token(Token = "0x4001737")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001738")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AchievementId;

	[Token(Token = "0x4001739")]
	[FieldOffset(Offset = "0x10")]
	private long m_UnlockTime;

	[Token(Token = "0x600229C")]
	[Address(RVA = "0x1BCC8D0", Offset = "0x1BC88D0", Length = "0xB8")]
	public void Get(out UnlockedAchievement other)
	{
		other.AchievementId__BackingField = null;
		_ = 0;
		Helper.Get(m_AchievementId, out Utf8String to);
		other.AchievementId__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_UnlockTime, out DateTimeOffset? to2);
		other.UnlockTime__BackingField = to2;
		_ = 0;
	}
}
