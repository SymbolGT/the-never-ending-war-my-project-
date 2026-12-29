using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200082F")]
internal struct OnAchievementsUnlockedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnAchievementsUnlockedCallbackInfo>
{
	[Token(Token = "0x40016E0")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40016E1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x40016E2")]
	[FieldOffset(Offset = "0x10")]
	private uint m_AchievementsCount;

	[Token(Token = "0x40016E3")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_AchievementIds;

	[Token(Token = "0x1700087F")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002211")]
		[Address(RVA = "0x1BCADF8", Offset = "0x1BC6DF8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6002212")]
	[Address(RVA = "0x1BCAE00", Offset = "0x1BC6E00", Length = "0xF4")]
	public void Get(out OnAchievementsUnlockedCallbackInfo other)
	{
		other = default;
	}
}
