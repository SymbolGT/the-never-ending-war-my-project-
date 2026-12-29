using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000845")]
internal struct PlayerAchievementInternal : IGettable<PlayerAchievement>
{
	[Token(Token = "0x400170C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400170D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AchievementId;

	[Token(Token = "0x400170E")]
	[FieldOffset(Offset = "0x10")]
	private double m_Progress;

	[Token(Token = "0x400170F")]
	[FieldOffset(Offset = "0x18")]
	private long m_UnlockTime;

	[Token(Token = "0x4001710")]
	[FieldOffset(Offset = "0x20")]
	private int m_StatInfoCount;

	[Token(Token = "0x4001711")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_StatInfo;

	[Token(Token = "0x4001712")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x4001713")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_Description;

	[Token(Token = "0x4001714")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_IconURL;

	[Token(Token = "0x4001715")]
	[FieldOffset(Offset = "0x48")]
	private IntPtr m_FlavorText;

	[Token(Token = "0x6002277")]
	[Address(RVA = "0x1BCC3E4", Offset = "0x1BC83E4", Length = "0x194")]
	public void Get(out PlayerAchievement other)
	{
		other = default;
	}
}
