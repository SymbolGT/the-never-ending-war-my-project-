using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000841")]
internal static class OnUnlockAchievementsCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40016FB")]
	private static OnUnlockAchievementsCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000890")]
	public static OnUnlockAchievementsCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6002259")]
		[Address(RVA = "0x1BC9FE8", Offset = "0x1BC5FE8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUnlockAchievementsCompleteCallbackInternal))]
	[Token(Token = "0x600225A")]
	[Address(RVA = "0x1BCC150", Offset = "0x1BC8150", Length = "0xB0")]
	public static void EntryPoint(ref OnUnlockAchievementsCompleteCallbackInfoInternal data)
	{
	}
}
