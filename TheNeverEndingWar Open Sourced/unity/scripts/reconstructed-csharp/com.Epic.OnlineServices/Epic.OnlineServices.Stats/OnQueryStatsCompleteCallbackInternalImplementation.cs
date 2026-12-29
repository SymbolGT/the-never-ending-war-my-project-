using System;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000F1")]
internal static class OnQueryStatsCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40003DC")]
	private static OnQueryStatsCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170000DF")]
	public static OnQueryStatsCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x600065A")]
		[Address(RVA = "0x1B53BA4", Offset = "0x1B4FBA4", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC3B8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryStatsCompleteCallbackInternal result = (OnQueryStatsCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC3C8]
				object obj5 = 0;
				object obj6 = default;
				OnQueryStatsCompleteCallbackInternal onQueryStatsCompleteCallbackInternal = new OnQueryStatsCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC3C0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryStatsCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryStatsCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryStatsCompleteCallbackInternal))]
	[Token(Token = "0x600065B")]
	[Address(RVA = "0x1B53AF4", Offset = "0x1B4FAF4", Length = "0xB0")]
	public static void EntryPoint(ref OnQueryStatsCompleteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC3B0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnQueryStatsCompleteCallbackInfoInternal, System.__Canon, OnQueryStatsCompleteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
