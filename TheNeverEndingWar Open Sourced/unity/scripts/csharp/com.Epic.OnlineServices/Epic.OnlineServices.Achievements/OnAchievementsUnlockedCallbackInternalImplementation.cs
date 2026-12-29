using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200082D")]
internal static class OnAchievementsUnlockedCallbackInternalImplementation
{
	[Token(Token = "0x40016DC")]
	private static OnAchievementsUnlockedCallbackInternal s_Delegate;

	[Token(Token = "0x1700087B")]
	public static OnAchievementsUnlockedCallbackInternal Delegate
	{
		[Token(Token = "0x6002207")]
		[Address(RVA = "0x1BC876C", Offset = "0x1BC476C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnAchievementsUnlockedCallbackInternal))]
	[Token(Token = "0x6002208")]
	[Address(RVA = "0x1BCAD04", Offset = "0x1BC6D04", Length = "0xB4")]
	public static void EntryPoint(ref OnAchievementsUnlockedCallbackInfoInternal data)
	{
	}
}
