using System;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200032C")]
internal static class OnPresenceChangedCallbackInternalImplementation
{
	[Token(Token = "0x4000935")]
	private static OnPresenceChangedCallbackInternal s_Delegate;

	[Token(Token = "0x17000326")]
	public static OnPresenceChangedCallbackInternal Delegate
	{
		[Token(Token = "0x6000EBE")]
		[Address(RVA = "0x1B78120", Offset = "0x1B74120", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD980]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnPresenceChangedCallbackInternal result = (OnPresenceChangedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD990]
				object obj5 = 0;
				object obj6 = default;
				OnPresenceChangedCallbackInternal onPresenceChangedCallbackInternal = new OnPresenceChangedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD988]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onPresenceChangedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnPresenceChangedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnPresenceChangedCallbackInternal))]
	[Token(Token = "0x6000EBF")]
	[Address(RVA = "0x1B7806C", Offset = "0x1B7406C", Length = "0xB4")]
	public static void EntryPoint(ref PresenceChangedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD978]
		object obj = 0;
		if (Helper.TryGetCallback<PresenceChangedCallbackInfoInternal, System.__Canon, PresenceChangedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
