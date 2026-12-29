using System;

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
			// not recovered: Unmanaged memory load: [3CDEBB8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryLeaderboardRanksCompleteCallbackInternal result = (OnQueryLeaderboardRanksCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDEBC8]
				object obj5 = 0;
				object obj6 = default;
				OnQueryLeaderboardRanksCompleteCallbackInternal onQueryLeaderboardRanksCompleteCallbackInternal = new OnQueryLeaderboardRanksCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDEBC0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryLeaderboardRanksCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryLeaderboardRanksCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryLeaderboardRanksCompleteCallbackInternal))]
	[Token(Token = "0x60015A4")]
	[Address(RVA = "0x1B97500", Offset = "0x1B93500", Length = "0xB4")]
	public static void EntryPoint(ref OnQueryLeaderboardRanksCompleteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDEC20]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnQueryLeaderboardRanksCompleteCallbackInfoInternal, System.__Canon, OnQueryLeaderboardRanksCompleteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
