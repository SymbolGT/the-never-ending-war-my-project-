using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000501")]
internal static class OnQueryLeaderboardDefinitionsCompleteCallbackInternalImplementation
{
	[Token(Token = "0x4000DCA")]
	private static OnQueryLeaderboardDefinitionsCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170004F7")]
	public static OnQueryLeaderboardDefinitionsCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6001591")]
		[Address(RVA = "0x1B96664", Offset = "0x1B92664", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryLeaderboardDefinitionsCompleteCallbackInternal))]
	[Token(Token = "0x6001592")]
	[Address(RVA = "0x1B97054", Offset = "0x1B93054", Length = "0xAC")]
	public static void EntryPoint(ref OnQueryLeaderboardDefinitionsCompleteCallbackInfoInternal data)
	{
	}
}
