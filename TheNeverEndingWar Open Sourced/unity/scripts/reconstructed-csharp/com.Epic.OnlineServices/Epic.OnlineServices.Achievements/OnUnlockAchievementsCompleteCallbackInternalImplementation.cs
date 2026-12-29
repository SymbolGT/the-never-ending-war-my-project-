using System;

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
			// not recovered: Unmanaged memory load: [3CE0960]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUnlockAchievementsCompleteCallbackInternal result = (OnUnlockAchievementsCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0970]
				object obj5 = 0;
				object obj6 = default;
				OnUnlockAchievementsCompleteCallbackInternal onUnlockAchievementsCompleteCallbackInternal = new OnUnlockAchievementsCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0968]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUnlockAchievementsCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUnlockAchievementsCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUnlockAchievementsCompleteCallbackInternal))]
	[Token(Token = "0x600225A")]
	[Address(RVA = "0x1BCC150", Offset = "0x1BC8150", Length = "0xB0")]
	public static void EntryPoint(ref OnUnlockAchievementsCompleteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0AC8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnUnlockAchievementsCompleteCallbackInfoInternal, System.__Canon, OnUnlockAchievementsCompleteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
