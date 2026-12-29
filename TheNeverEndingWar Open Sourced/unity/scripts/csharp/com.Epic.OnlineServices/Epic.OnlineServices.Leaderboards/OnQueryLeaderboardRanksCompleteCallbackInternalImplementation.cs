using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000506")]
internal static class OnQueryLeaderboardRanksCompleteCallbackInternalImplementation
{
	[Token(Token = "0x4000DCF")]
	private static OnQueryLeaderboardRanksCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170004FB")]
	public static OnQueryLeaderboardRanksCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x60015A3")]
		[Address(RVA = "0x1B96928", Offset = "0x1B92928", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryLeaderboardRanksCompleteCallbackInternal))]
	[Token(Token = "0x60015A4")]
	[Address(RVA = "0x1B97500", Offset = "0x1B93500", Length = "0xB4")]
	public static void EntryPoint(ref OnQueryLeaderboardRanksCompleteCallbackInfoInternal data)
	{
	}
}
