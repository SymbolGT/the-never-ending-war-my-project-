using System;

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
			// not recovered: Unmanaged memory load: [3CDEB98]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryLeaderboardDefinitionsCompleteCallbackInternal result = (OnQueryLeaderboardDefinitionsCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDEBA8]
				object obj5 = 0;
				object obj6 = default;
				OnQueryLeaderboardDefinitionsCompleteCallbackInternal onQueryLeaderboardDefinitionsCompleteCallbackInternal = new OnQueryLeaderboardDefinitionsCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDEBA0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryLeaderboardDefinitionsCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryLeaderboardDefinitionsCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryLeaderboardDefinitionsCompleteCallbackInternal))]
	[Token(Token = "0x6001592")]
	[Address(RVA = "0x1B97054", Offset = "0x1B93054", Length = "0xAC")]
	public static void EntryPoint(ref OnQueryLeaderboardDefinitionsCompleteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDEC08]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnQueryLeaderboardDefinitionsCompleteCallbackInfoInternal, System.__Canon, OnQueryLeaderboardDefinitionsCompleteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
