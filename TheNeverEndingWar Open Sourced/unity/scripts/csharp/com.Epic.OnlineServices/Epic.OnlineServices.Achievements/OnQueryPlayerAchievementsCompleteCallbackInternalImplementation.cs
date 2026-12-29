using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200083C")]
internal static class OnQueryPlayerAchievementsCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40016F2")]
	private static OnQueryPlayerAchievementsCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x1700088A")]
	public static OnQueryPlayerAchievementsCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6002243")]
		[Address(RVA = "0x1BC9CAC", Offset = "0x1BC5CAC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryPlayerAchievementsCompleteCallbackInternal))]
	[Token(Token = "0x6002244")]
	[Address(RVA = "0x1BCBC1C", Offset = "0x1BC7C1C", Length = "0xB0")]
	public static void EntryPoint(ref OnQueryPlayerAchievementsCompleteCallbackInfoInternal data)
	{
	}
}
