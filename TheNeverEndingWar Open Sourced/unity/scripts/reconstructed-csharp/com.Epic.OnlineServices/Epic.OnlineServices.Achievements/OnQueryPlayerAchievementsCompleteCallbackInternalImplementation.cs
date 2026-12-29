using System;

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
			// not recovered: Unmanaged memory load: [3CE0940]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryPlayerAchievementsCompleteCallbackInternal result = (OnQueryPlayerAchievementsCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0950]
				object obj5 = 0;
				object obj6 = default;
				OnQueryPlayerAchievementsCompleteCallbackInternal onQueryPlayerAchievementsCompleteCallbackInternal = new OnQueryPlayerAchievementsCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0948]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryPlayerAchievementsCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryPlayerAchievementsCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryPlayerAchievementsCompleteCallbackInternal))]
	[Token(Token = "0x6002244")]
	[Address(RVA = "0x1BCBC1C", Offset = "0x1BC7C1C", Length = "0xB0")]
	public static void EntryPoint(ref OnQueryPlayerAchievementsCompleteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0AA0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnQueryPlayerAchievementsCompleteCallbackInfoInternal, System.__Canon, OnQueryPlayerAchievementsCompleteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
