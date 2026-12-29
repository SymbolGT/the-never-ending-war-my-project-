using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000262")]
internal static class OnUnregisterPlatformUserCallbackInternalImplementation
{
	[Token(Token = "0x4000704")]
	private static OnUnregisterPlatformUserCallbackInternal s_Delegate;

	[Token(Token = "0x17000236")]
	public static OnUnregisterPlatformUserCallbackInternal Delegate
	{
		[Token(Token = "0x6000B7D")]
		[Address(RVA = "0x1B69E38", Offset = "0x1B65E38", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD110]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUnregisterPlatformUserCallbackInternal result = (OnUnregisterPlatformUserCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD120]
				object obj5 = 0;
				object obj6 = default;
				OnUnregisterPlatformUserCallbackInternal onUnregisterPlatformUserCallbackInternal = new OnUnregisterPlatformUserCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD118]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUnregisterPlatformUserCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUnregisterPlatformUserCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUnregisterPlatformUserCallbackInternal))]
	[Token(Token = "0x6000B7E")]
	[Address(RVA = "0x1B69D84", Offset = "0x1B65D84", Length = "0xB4")]
	public static void EntryPoint(ref OnUnregisterPlatformUserCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD108]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnUnregisterPlatformUserCallbackInfoInternal, System.__Canon, OnUnregisterPlatformUserCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
