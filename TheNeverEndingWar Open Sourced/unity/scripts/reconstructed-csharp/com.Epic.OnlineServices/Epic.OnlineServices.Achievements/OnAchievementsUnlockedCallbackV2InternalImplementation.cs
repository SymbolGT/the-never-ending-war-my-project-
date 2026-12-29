using System;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000832")]
internal static class OnAchievementsUnlockedCallbackV2InternalImplementation
{
	[Token(Token = "0x40016E4")]
	private static OnAchievementsUnlockedCallbackV2Internal s_Delegate;

	[Token(Token = "0x17000880")]
	public static OnAchievementsUnlockedCallbackV2Internal Delegate
	{
		[Token(Token = "0x600221B")]
		[Address(RVA = "0x1BC89B4", Offset = "0x1BC49B4", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE08E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnAchievementsUnlockedCallbackV2Internal result = (OnAchievementsUnlockedCallbackV2Internal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE08F0]
				object obj5 = 0;
				object obj6 = default;
				OnAchievementsUnlockedCallbackV2Internal onAchievementsUnlockedCallbackV2Internal = new OnAchievementsUnlockedCallbackV2Internal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE08E8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onAchievementsUnlockedCallbackV2Internal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnAchievementsUnlockedCallbackV2Internal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnAchievementsUnlockedCallbackV2Internal))]
	[Token(Token = "0x600221C")]
	[Address(RVA = "0x1BCB214", Offset = "0x1BC7214", Length = "0xB4")]
	public static void EntryPoint(ref OnAchievementsUnlockedCallbackV2InfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0A60]
		object obj = 0;
		if (Helper.TryGetCallback<OnAchievementsUnlockedCallbackV2InfoInternal, System.__Canon, OnAchievementsUnlockedCallbackV2Info>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
