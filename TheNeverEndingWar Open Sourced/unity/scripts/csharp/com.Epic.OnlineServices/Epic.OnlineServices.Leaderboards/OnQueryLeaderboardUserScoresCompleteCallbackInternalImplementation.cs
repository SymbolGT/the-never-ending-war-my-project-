using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x200050B")]
internal static class OnQueryLeaderboardUserScoresCompleteCallbackInternalImplementation
{
	[Token(Token = "0x4000DD6")]
	private static OnQueryLeaderboardUserScoresCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000500")]
	public static OnQueryLeaderboardUserScoresCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x60015B7")]
		[Address(RVA = "0x1B96C80", Offset = "0x1B92C80", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryLeaderboardUserScoresCompleteCallbackInternal))]
	[Token(Token = "0x60015B8")]
	[Address(RVA = "0x1B979F4", Offset = "0x1B939F4", Length = "0xAC")]
	public static void EntryPoint(ref OnQueryLeaderboardUserScoresCompleteCallbackInfoInternal data)
	{
	}
}
