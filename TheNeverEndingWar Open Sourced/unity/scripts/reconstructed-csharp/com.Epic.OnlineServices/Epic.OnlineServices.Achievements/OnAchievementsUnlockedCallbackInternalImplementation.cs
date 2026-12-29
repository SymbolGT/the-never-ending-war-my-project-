using System;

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
			// not recovered: Unmanaged memory load: [3CE08C0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnAchievementsUnlockedCallbackInternal result = (OnAchievementsUnlockedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE08D0]
				object obj5 = 0;
				object obj6 = default;
				OnAchievementsUnlockedCallbackInternal onAchievementsUnlockedCallbackInternal = new OnAchievementsUnlockedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE08C8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onAchievementsUnlockedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnAchievementsUnlockedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnAchievementsUnlockedCallbackInternal))]
	[Token(Token = "0x6002208")]
	[Address(RVA = "0x1BCAD04", Offset = "0x1BC6D04", Length = "0xB4")]
	public static void EntryPoint(ref OnAchievementsUnlockedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0A38]
		object obj = 0;
		if (Helper.TryGetCallback<OnAchievementsUnlockedCallbackInfoInternal, System.__Canon, OnAchievementsUnlockedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
