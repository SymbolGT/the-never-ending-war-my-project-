using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000834")]
internal struct OnAchievementsUnlockedCallbackV2InfoInternal : ICallbackInfoInternal, IGettable<OnAchievementsUnlockedCallbackV2Info>
{
	[Token(Token = "0x40016E9")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40016EA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x40016EB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_AchievementId;

	[Token(Token = "0x40016EC")]
	[FieldOffset(Offset = "0x18")]
	private long m_UnlockTime;

	[Token(Token = "0x17000885")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002227")]
		[Address(RVA = "0x1BCB330", Offset = "0x1BC7330", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6002228")]
	[Address(RVA = "0x1BCB338", Offset = "0x1BC7338", Length = "0x118")]
	public void Get(out OnAchievementsUnlockedCallbackV2Info other)
	{
		other = default;
	}
}
