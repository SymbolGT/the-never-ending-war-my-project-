using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000832")]
internal static class OnAchievementsUnlockedCallbackV2InternalImplementation
{
	[Token(Token = "0x40016E4")]
	private static OnAchievementsUnlockedCallbackV2Internal s_Delegate;

	[Token(Token = "0x17000880")]
	public static OnAchievementsUnlockedCallbackV2Internal Delegate
	{
		[Token(Token = "0x600221B")]
		[Address(RVA = "0x1BC89B4", Offset = "0x1BC49B4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnAchievementsUnlockedCallbackV2Internal))]
	[Token(Token = "0x600221C")]
	[Address(RVA = "0x1BCB214", Offset = "0x1BC7214", Length = "0xB4")]
	public static void EntryPoint(ref OnAchievementsUnlockedCallbackV2InfoInternal data)
	{
	}
}
