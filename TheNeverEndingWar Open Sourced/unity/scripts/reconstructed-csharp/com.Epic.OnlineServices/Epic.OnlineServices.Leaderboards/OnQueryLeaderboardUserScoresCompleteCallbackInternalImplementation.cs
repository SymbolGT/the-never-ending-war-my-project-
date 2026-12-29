using System;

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
			// not recovered: Unmanaged memory load: [3CDEBE0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryLeaderboardUserScoresCompleteCallbackInternal result = (OnQueryLeaderboardUserScoresCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDEBF0]
				object obj5 = 0;
				object obj6 = default;
				OnQueryLeaderboardUserScoresCompleteCallbackInternal onQueryLeaderboardUserScoresCompleteCallbackInternal = new OnQueryLeaderboardUserScoresCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDEBE8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryLeaderboardUserScoresCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryLeaderboardUserScoresCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryLeaderboardUserScoresCompleteCallbackInternal))]
	[Token(Token = "0x60015B8")]
	[Address(RVA = "0x1B979F4", Offset = "0x1B939F4", Length = "0xAC")]
	public static void EntryPoint(ref OnQueryLeaderboardUserScoresCompleteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDEC48]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnQueryLeaderboardUserScoresCompleteCallbackInfoInternal, System.__Canon, OnQueryLeaderboardUserScoresCompleteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
